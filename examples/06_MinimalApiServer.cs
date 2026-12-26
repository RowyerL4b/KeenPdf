#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:project ../src/KeenPdf/KeenPdf.csproj
#:property PublishAot=true

using System.Diagnostics;
using System.Text.Json.Nodes;
using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;

var builder = WebApplication.CreateSlimBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Text(
    "Open http://localhost:5000/report?name=Alex&cache=true to generate a NativeAOT analytics PDF!",
    "text/plain"));

app.MapGet("/.well-known/appspecific/com.chrome.devtools.json", () =>
{
    var bytes = System.Text.Encoding.UTF8.GetBytes("{}");
    return Results.File(bytes, "application/json", "com.chrome.devtools.json");
});

// Zero-dependency MCP endpoint
app.MapPost("/mcp", async (HttpRequest request) =>
{
    var body = await JsonNode.ParseAsync(request.Body);
    var method = body?["method"]?.GetValue<string>();
    var id = body?["id"]?.DeepClone();

    if (id == null) return Results.Accepted();

    // AOT-safe JSON response helper
    static IResult JsonResponse(JsonObject obj) =>
        Results.Content(obj.ToJsonString(), "application/json");

    // 1. Handshake
    if (method == "initialize")
    {
        return JsonResponse(new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id,
            ["result"] = new JsonObject
            {
                ["protocolVersion"] = "2024-11-05",
                ["capabilities"] = new JsonObject { ["tools"] = new JsonObject() },
                ["serverInfo"] = new JsonObject { ["name"] = "NativePdfService", ["version"] = "1.0" }
            }
        });
    }

    // 2. Tool discovery
    if (method == "tools/list")
    {
        var tool = new JsonObject
        {
            ["name"] = "generate_pdf_report",
            ["description"] = "Generates a NativeAOT PDF analytics report for a given user name.",
            ["inputSchema"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject
                {
                    ["name"] = new JsonObject { ["type"] = "string", ["description"] = "Recipient name, e.g. Alex" },
                    ["cache"] = new JsonObject { ["type"] = "boolean", ["description"] = "Enable system font cache (true/false)" }
                },
                ["required"] = new JsonArray(JsonValue.Create("name"))
            }
        };

        return JsonResponse(new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id,
            ["result"] = new JsonObject
            {
                ["tools"] = new JsonArray(tool)
            }
        });
    }

    // 3. Tool invocation
    if (method == "tools/call")
    {
        var toolName = body?["params"]?["name"]?.GetValue<string>();
        if (toolName == "generate_pdf_report")
        {
            var args = body?["params"]?["arguments"];
            var name = args?["name"]?.GetValue<string>() ?? "Guest";
            var cache = args?["cache"]?.GetValue<bool>() ?? true;

            var contentItem = new JsonObject
            {
                ["type"] = "text",
                ["text"] = $"Report for {name} (cache={cache}) is ready! URL: http://localhost:5000/report?name={name}&cache={cache}"
            };

            return JsonResponse(new JsonObject
            {
                ["jsonrpc"] = "2.0",
                ["id"] = id,
                ["result"] = new JsonObject
                {
                    ["content"] = new JsonArray(contentItem)
                }
            });
        }
    }

    return Results.BadRequest();
});

app.MapGet("/report", (string? name, bool? cache, System.IO.Compression.CompressionLevel? compression) =>
{
    var sw = Stopwatch.StartNew();
    string userName = string.IsNullOrWhiteSpace(name) ? "Alex" : name;
    bool useCache = cache ?? true;
    var compLevel = compression ?? System.IO.Compression.CompressionLevel.Fastest;

    using var doc = new PdfDocument(useFontCache: useCache);
    var page = doc.AddPage();

    // Top accent bar
    page.SetFillColor(234, 88, 12); // #EA580C
    page.DrawRect(0, 0, page.Width, 4, fill: true);

    // Header & cache status badge
    page.SetFillColor(234, 88, 12);
    page.DrawText("TELEMETRY REPORT  •  .NET 11 NATIVEAOT", 52, 42, 9f, FontStyle.Bold);

    page.SetFillColor(15, 23, 42); // #0F172A
    page.DrawText("Live Runtime Analytics", 52, 64, 24f, FontStyle.Bold);

    page.SetFillColor(100, 116, 139); // #64748B
    page.DrawText($"Prepared on-the-fly for: {userName}  •  Cluster: eu-central-1", 52, 96, 11f);

    if (useCache)
    {
        page.SetFillColor(220, 252, 231); // #DCFCE7
        page.DrawRect(451, 44, 92, 22, fill: true);
        page.SetFillColor(21, 128, 61); // #15803D
        page.DrawText("CACHE: ON", 465, 50, 9.5f, FontStyle.Bold);
    }
    else
    {
        page.SetFillColor(254, 226, 226); // #FEE2E2
        page.DrawRect(447, 44, 96, 22, fill: true);
        page.SetFillColor(185, 28, 28); // #B91C1C
        page.DrawText("CACHE: OFF", 461, 50, 9.5f, FontStyle.Bold);
    }

    // 3 KPI cards with subtle background panels
    float cardY = 128f, cardW = 153f, cardH = 72f;

    // KPI 1
    page.SetFillColor(248, 250, 252); // #F8FAFC
    page.DrawRect(52, cardY, cardW, cardH, fill: true);
    page.SetStrokeColor(234, 88, 12);
    page.DrawLine(52, cardY, 52 + cardW, cardY, 2f);
    page.SetFillColor(100, 116, 139);
    page.DrawText("MEMORY FOOTPRINT", 66, cardY + 14, 8f, FontStyle.Bold);
    page.SetFillColor(15, 23, 42);
    page.DrawText($"{GC.GetTotalMemory(false) / 1024.0 / 1024.0:F1} MB", 66, cardY + 34, 17f, FontStyle.Bold);

    // KPI 2
    page.SetFillColor(248, 250, 252);
    page.DrawRect(221, cardY, cardW, cardH, fill: true);
    page.SetStrokeColor(2, 132, 199); // #0284C7
    page.DrawLine(221, cardY, 221 + cardW, cardY, 2f);
    page.SetFillColor(100, 116, 139);
    page.DrawText("FONT CACHE MODE", 235, cardY + 14, 8f, FontStyle.Bold);
    page.SetFillColor(15, 23, 42);
    page.DrawText(useCache ? "Enabled" : "Disabled", 235, cardY + 34, 17f, FontStyle.Bold);

    // KPI 3
    page.SetFillColor(248, 250, 252);
    page.DrawRect(390, cardY, cardW, cardH, fill: true);
    page.SetStrokeColor(22, 163, 74); // #16A34A
    page.DrawLine(390, cardY, 390 + cardW, cardY, 2f);
    page.SetFillColor(100, 116, 139);
    page.DrawText("TARGET RUNTIME", 404, cardY + 14, 8f, FontStyle.Bold);
    page.SetFillColor(15, 23, 42);
    page.DrawText(".NET 11 AOT", 404, cardY + 34, 17f, FontStyle.Bold);

    // Throughput bar chart section
    page.SetFillColor(148, 163, 184); // #94A3B8
    page.DrawText("REAL-TIME THROUGHPUT (REQUESTS / SEC)", 52, 232, 9f, FontStyle.Bold);

    float chartTop = 250f;
    float chartHeight = 146f;
    float chartBottom = 362f;

    page.SetFillColor(248, 250, 252);
    page.DrawRect(52, chartTop, 491, chartHeight, fill: true);

    // Horizontal grid lines
    page.SetStrokeColor(226, 232, 240); // #E2E8F0
    page.DrawLine(72, 274, 523, 274, 0.6f);
    page.DrawLine(72, 318, 523, 318, 0.6f);

    page.SetStrokeColor(203, 213, 225); // #CBD5E1
    page.DrawLine(72, chartBottom, 523, chartBottom, 1.2f);

    int[] values = new[] { 42, 68, 55, 84, 96, 73, 91, 88 };
    string[] labels = new[] { "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00" };
    float barW = 34f;
    float gap = 22f;

    for (int i = 0; i < values.Length; i++)
    {
        float barH = (values[i] / 100f) * 92f;
        float barX = 80f + i * (barW + gap);
        float barY = chartBottom - barH;

        if (values[i] >= 90)
            page.SetFillColor(234, 88, 12); // #EA580C
        else if (values[i] >= 70)
            page.SetFillColor(251, 146, 60); // #FB923C
        else if (values[i] >= 50)
            page.SetFillColor(148, 163, 184); // #94A3B8
        else
            page.SetFillColor(203, 213, 225); // #CBD5E1

        page.DrawRect(barX, barY, barW, barH, fill: true);

        if (values[i] >= 90)
        {
            page.SetFillColor(15, 23, 42);
            page.DrawText(labels[i], barX + 4, chartBottom + 10, 8.5f, FontStyle.Bold);
        }
        else
        {
            page.SetFillColor(100, 116, 139);
            page.DrawText(labels[i], barX + 4, chartBottom + 10, 8.5f);
        }
    }

    // Telemetry table
    page.SetFillColor(148, 163, 184);
    page.DrawText("EXECUTION TELEMETRY", 52, 430, 9f, FontStyle.Bold);

    var table = new PdfTableBuilder { CellPadding = 9.5f, FontSize = 10f };
    table.DrawTable(page, 52, 448, new float[] { 165, 241, 85 }, new[]
    {
        new[] { "Parameter", "Details", "Status" },
        new[] { "Generated At (UTC)", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"), "Verified" },
        new[] { "Host OS Architecture", System.Runtime.InteropServices.RuntimeInformation.OSDescription, "Native" },
        new[] { "Font Caching", useCache ? "Static ConcurrentDictionary Hit" : "Cold GDI32 / FreeType Load", useCache ? "Fast" : "Cold" },
        new[] { "Total Build Time", $"{sw.Elapsed.TotalMilliseconds:F2} ms", "Measured" }
    });

    // Footer
    page.SetStrokeColor(226, 232, 240);
    page.DrawLine(52, 786, 543, 786, 0.8f);
    page.SetFillColor(148, 163, 184);
    page.DrawText("Powered by KeenPdf  •  Zero External Dependencies  •  Pure .NET 11", 52, 798, 9f);
    page.SetFillColor(100, 116, 139);
    page.DrawText("Page 1 of 1", 495, 798, 9f, FontStyle.Bold);

    var ms = new MemoryStream();
    doc.Save(ms, compLevel);
    ms.Position = 0;

    return Results.File(ms, "application/pdf", $"report-{userName.ToLowerInvariant()}.pdf");
});

app.Run();
