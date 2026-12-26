// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Globalization;
using System.Reflection;
using System.Runtime;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KeenPdf;
using KeenPdf.Fonts;
using KeenPdf.Layout;
using KeenPdf.Templates;

var builder = WebApplication.CreateSlimBuilder(args);

bool hasExplicitUrlsArg = args.Any(a => a.StartsWith("--urls", StringComparison.OrdinalIgnoreCase));
if (!hasExplicitUrlsArg)
{
    string host = builder.Configuration["Host"] ?? "127.0.0.1";
    int port = int.TryParse(builder.Configuration["Port"], out int parsedPort) ? parsedPort : 5000;
    builder.WebHost.UseUrls($"http://{host}:{port}");
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://rowyerl4b.github.io")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("X-Pdf-Render-Ms", "X-Pdf-Pages");
    });
});

var app = builder.Build();

app.UseCors();

string configuredApiKey = builder.Configuration["ApiKey"] ?? string.Empty;
bool authRequired = bool.TryParse(builder.Configuration["AuthRequired"], out bool parsedAuth) && parsedAuth;

if (authRequired && string.IsNullOrWhiteSpace(configuredApiKey))
{
    throw new InvalidOperationException("Configuration error: 'AuthRequired' is true, but 'ApiKey' is empty.");
}

int maxRequestBodyKb = int.TryParse(builder.Configuration["Limits:MaxRequestBodyKb"], out int kb) ? kb : 64;
int maxPages = int.TryParse(builder.Configuration["Limits:MaxPages"], out int mp) ? mp : 3;
bool appendLimitPage = !bool.TryParse(builder.Configuration["Limits:AppendLimitPage"], out bool alp) || alp;
string upgradeUrl = builder.Configuration["Limits:UpgradeUrl"] ?? string.Empty;

int idleTrimSeconds = int.TryParse(builder.Configuration["IdleTrimSeconds"], out int parsedIdle) ? parsedIdle : 60;
if (idleTrimSeconds > 0)
{
    ConfigureIdleMemoryTrimmer(app, TimeSpan.FromSeconds(idleTrimSeconds));
}

//Console.WriteLine(maxRequestBodyKb);
//Console.WriteLine(maxPages);
//Console.WriteLine(appendLimitPage);
//Console.WriteLine(upgradeUrl);

app.Use(async (context, next) =>
{
    if (authRequired &&
        (context.Request.Path.StartsWithSegments("/api/render") ||
         context.Request.Path.StartsWithSegments("/api/cache") ||
         context.Request.Path.StartsWithSegments("/mcp")))
    {
        if (!IsApiKeyValid(context.Request, configuredApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: invalid or missing X-Api-Key.");
            return;
        }
    }

    await next();
});

app.MapGet("/", () => Results.Text(ReadEmbeddedText("wwwroot.index.html"), "text/html; charset=utf-8"));
app.MapGet("/presets.js", () => Results.Text(ReadEmbeddedText("wwwroot.presets.js"), "application/javascript; charset=utf-8"));
app.MapGet("/guide", () => Results.Text(ReadEmbeddedText("wwwroot.guide.html"), "text/html; charset=utf-8"));
app.MapGet("/guide.html", () => Results.Text(ReadEmbeddedText("wwwroot.guide.html"), "text/html; charset=utf-8"));
app.MapGet("/schema.js", () => Results.Text(ReadEmbeddedText("wwwroot.schema.js"), "application/javascript; charset=utf-8"));
app.MapGet("/json-viewer.js", () => Results.Text(ReadEmbeddedText("wwwroot.json-viewer.js"), "application/javascript; charset=utf-8"));

app.MapGet("/api/config", () => Results.Text(
    authRequired ? "{\"authRequired\":true}" : "{\"authRequired\":false}",
    "application/json; charset=utf-8"));

app.MapPost("/api/render", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body, Encoding.UTF8);
    string json = await reader.ReadToEndAsync();

    if (string.IsNullOrWhiteSpace(json))
        return Results.Text("Request body cannot be empty.", "text/plain; charset=utf-8", statusCode: 400);

    bool isTrustedCaller = !string.IsNullOrWhiteSpace(configuredApiKey) &&
                           IsApiKeyValid(context.Request, configuredApiKey);

    // Check payload size limit for public demo callers
    if (!isTrustedCaller && maxRequestBodyKb > 0 && Encoding.UTF8.GetByteCount(json) > maxRequestBodyKb * 1024)
    {
        if (appendLimitPage)
        {
            using var doc = new PdfDocument("Arial");
            var stub = doc.AddPage();
            DrawDemoLimitPage(stub, $"Payload exceeds {maxRequestBodyKb} KB demo limit", upgradeUrl);
            using var ms = new MemoryStream();
            doc.Save(ms);
            context.Response.Headers["X-Pdf-Pages"] = "1";
            context.Response.Headers["X-Pdf-Limit-Reached"] = "true";
            return Results.File(ms.ToArray(), "application/pdf");
        }

        string msg = string.IsNullOrWhiteSpace(upgradeUrl)
            ? $"Demo limit exceeded: max JSON payload size is {maxRequestBodyKb} KB."
            : $"Demo limit exceeded: max JSON payload size is {maxRequestBodyKb} KB. Register at: {upgradeUrl}";
        return Results.Text(msg, "text/plain; charset=utf-8", statusCode: 413);
    }

    try
    {
        var renderOptions = isTrustedCaller || maxPages <= 0
            ? null
            : new PdfRenderOptions(
                MaxPages: maxPages,
                OnPageLimitPage: appendLimitPage
                    ? page => DrawDemoLimitPage(page, $"Preview capped at {maxPages} pages", upgradeUrl)
                    : null);

        PdfRenderResult result = PdfTemplateRenderer.RenderWithMetrics(json, renderOptions);

//Console.WriteLine(maxPages.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine(result.PageCount.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine(result.PageLimitReached ? "true" : "false");

        context.Response.Headers["X-Pdf-Pages"] = result.PageCount.ToString(CultureInfo.InvariantCulture);
        context.Response.Headers["X-Pdf-Limit-Reached"] = result.PageLimitReached ? "true" : "false";
        context.Response.Headers["X-Pdf-Render-Ms"] = result.ElapsedMs.ToString("F2", CultureInfo.InvariantCulture);

        return Results.File(result.PdfBytes, "application/pdf");
    }
    catch (JsonException jex)
    {
        return Results.Text($"JSON syntax error: {jex.Message}", "text/plain; charset=utf-8", statusCode: 400);
    }
    catch (Exception ex)
    {
        return Results.Text($"Render error: {ex.Message}", "text/plain; charset=utf-8", statusCode: 400);
    }
});

app.MapPost("/api/cache/clear", (string? font) =>
{
    PdfDocument.ClearFontCache(font);
    return Results.Ok(string.IsNullOrWhiteSpace(font)
        ? "All cached fonts cleared."
        : $"Cache cleared for font '{font}'.");
});

app.MapPost("/mcp", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    string body = await reader.ReadToEndAsync();

    if (System.Text.Json.Nodes.JsonNode.Parse(body) is not System.Text.Json.Nodes.JsonObject req)
        return Results.BadRequest("Invalid JSON-RPC payload.");

    string? method = req["method"]?.GetValue<string>();
    var idNode = req["id"]?.DeepClone();

    if (idNode is null)
        return Results.Accepted();

    try
    {
        var result = McpServerCore.Dispatch(method, req["params"] as System.Text.Json.Nodes.JsonObject, allowDiskWrite: false);
        var response = new System.Text.Json.Nodes.JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = idNode,
            ["result"] = result
        };
        return Results.Text(response.ToJsonString(), "application/json; charset=utf-8");
    }
    catch (Exception ex)
    {
        var err = new System.Text.Json.Nodes.JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = idNode,
            ["error"] = new System.Text.Json.Nodes.JsonObject
            {
                ["code"] = -32603,
                ["message"] = ex.Message
            }
        };
        return Results.Text(err.ToJsonString(), "application/json; charset=utf-8");
    }
});

app.Run();

/*static string FormatLimitMessage(string reason, string upgradeUrl) =>
    string.IsNullOrWhiteSpace(upgradeUrl)
        ? $"Demo limit exceeded: {reason}."
        : $"Demo limit exceeded: {reason}. Register for higher limits and an API key at: {upgradeUrl}";*/

static bool IsApiKeyValid(HttpRequest request, string expectedKey)
{
    if (!request.Headers.TryGetValue("X-Api-Key", out var providedKey))
        return false;

    return CryptographicOperations.FixedTimeEquals(
        Encoding.UTF8.GetBytes(expectedKey),
        Encoding.UTF8.GetBytes(providedKey.ToString()));
}

static string ReadEmbeddedText(string suffix)
{
    var asm = Assembly.GetExecutingAssembly();
    string? resName = asm.GetManifestResourceNames()
        .FirstOrDefault(n => n.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

    if (resName is null)
        throw new FileNotFoundException($"Embedded resource '{suffix}' not found.");

    using var stream = asm.GetManifestResourceStream(resName)!;
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd();
}

static void ConfigureIdleMemoryTrimmer(WebApplication app, TimeSpan idleTimeout)
{
    long lastRequestTicks = Environment.TickCount64;

    app.Use(async (context, next) =>
    {
        Volatile.Write(ref lastRequestTicks, Environment.TickCount64);
        await next();
    });

    long idleTimeoutMs = (long)idleTimeout.TotalMilliseconds;
    TimeSpan checkInterval = TimeSpan.FromMilliseconds(Math.Clamp(idleTimeoutMs / 2, 5_000, 30_000));

    _ = Task.Run(async () =>
    {
        using var timer = new PeriodicTimer(checkInterval);
        bool trimmedSinceLastRequest = true;

        try
        {
            while (await timer.WaitForNextTickAsync(app.Lifetime.ApplicationStopping))
            {
                long idleMs = Environment.TickCount64 - Volatile.Read(ref lastRequestTicks);
                if (idleMs < idleTimeoutMs)
                {
                    trimmedSinceLastRequest = false;
                    continue;
                }

                if (!trimmedSinceLastRequest)
                {
                    GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                    trimmedSinceLastRequest = true;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful shutdown
        }
    });
}

static void DrawDemoLimitPage(PdfPageCanvas page, string headline, string upgradeUrl)
{
    page.SetFillColor(255, 247, 237);
    page.DrawRect(0, 0, page.Width, page.Height, fill: true);

    page.SetFillColor(234, 88, 12);
    page.DrawRect(0, 0, page.Width, 10, fill: true);

    page.SetFillColor(255, 255, 255);
    page.DrawRect(50, 180, page.Width - 100, 260, fill: true);
    page.SetStrokeColor(253, 186, 116);
    page.DrawRect(50, 180, page.Width - 100, 260, fill: false, lineWidth: 1.5f);

    page.SetFillColor(234, 88, 12);
    page.DrawText("DEMO SANDBOX LIMIT REACHED", 80, 215, 11, FontStyle.Bold);

    page.SetFillColor(67, 20, 7);
    page.DrawText(headline, 80, 240, 21, FontStyle.Bold, "Georgia");

    page.SetFillColor(120, 53, 15);
    page.DrawParagraph(
        "You are using the public KeenPdf demo sandbox. To generate unlimited pages, larger JSON payloads, and get your personal API / MCP key, create an account in the dashboard:",
        80, 282, page.Width - 160, 12, lineHeightMultiplier: 1.4f);

    if (!string.IsNullOrWhiteSpace(upgradeUrl))
    {
        page.SetFillColor(234, 88, 12);
        page.DrawRect(80, 360, page.Width - 160, 42, fill: true);
        page.SetFillColor(255, 255, 255);
        page.DrawText($"Register & Get API Key:  {upgradeUrl}", 96, 374, 12, FontStyle.Bold);
    }
}