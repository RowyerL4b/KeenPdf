#!/usr/bin/env dotnet
#:project ../src/KeenPdf/KeenPdf.csproj
#:include ./ExampleHelpers.cs
#:property PublishAot=true

using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using KeenPdf.Layout;
using Examples;

using var doc = new PdfDocument();

// ==================== PAGE 1: ARCHITECTURE & SSE ENDPOINT ====================
var page1 = doc.AddPage();

// Top accent bar & header
page1.SetFillColor(234, 88, 12); // #EA580C
page1.DrawRect(0, 0, page1.Width, 4, fill: true);

page1.SetFillColor(234, 88, 12);
page1.DrawText("ARCHITECTURE PATTERN  •  .NET 11 NATIVEAOT", 48, 36, 9f, FontStyle.Bold);

page1.SetFillColor(15, 23, 42); // #0F172A
page1.DrawText("Zero-Dependency Hot-Reload", 48, 54, 23f, FontStyle.Bold);

page1.SetFillColor(100, 116, 139); // #64748B
page1.DrawText("FileSystemWatcher + Server-Sent Events (SSE) for C# & NativeAOT", 48, 84, 11f);

page1.SetStrokeColor(226, 232, 240); // #E2E8F0
page1.DrawLine(48, 106, 547, 106, 1f);

float y = 122f;
page1.SetFillColor(71, 85, 105); // #475569
y = page1.DrawParagraph(
    "Implement instant browser auto-reload in pure .NET BCL without SignalR or WebSockets. In Development mode, static files are read directly from disk while EmbeddedResource acts as a single-file NativeAOT fallback.",
    48, y, maxWidth: 499, fontSize: 10.5f, lineHeightMultiplier: 1.4f);

y += 12f;
page1.SetFillColor(148, 163, 184); // #94A3B8
page1.DrawText("HOW IT WORKS (3-STEP FLOW)", 48, y, 9f, FontStyle.Bold);

var table = new PdfTableBuilder { CellPadding = 7.5f, FontSize = 9.5f };
y = table.DrawTable(page1, 48, y + 18, new float[] { 50, 165, 284 }, new[]
{
    new[] { "Step", "Component", "Responsibility" },
    new[] { "1", "FileSystemWatcher", "Monitors wwwroot/ for file write, create, or rename events" },
    new[] { "2", "SSE Endpoint", "Holds open GET /dev/hot-reload and flushes 'data: reload\\n\\n'" },
    new[] { "3", "Browser EventSource", "Listens on localhost and calls location.reload() on message" }
});

y += 18f;
page1.SetFillColor(148, 163, 184);
page1.DrawText("1. MINIMAL API SSE ENDPOINT (PROGRAM.CS)", 48, y, 9f, FontStyle.Bold);

y += 16f;
float serverBoxHeight = 220f;
page1.SetFillColor(15, 23, 42); // #0F172A
page1.DrawRect(48, y, 499, serverBoxHeight, fill: true);
page1.SetFillColor(234, 88, 12); // #EA580C
page1.DrawRect(48, y, 3, serverBoxHeight, fill: true);

string[] serverLines = new[]
{
    "if (app.Environment.IsDevelopment()) {",
    "    app.MapGet(\"/dev/hot-reload\", async (HttpContext ctx, CancellationToken ct) => {",
    "        ctx.Response.Headers.ContentType = \"text/event-stream\";",
    "        ctx.Response.Headers.CacheControl = \"no-cache\";",
    "        string webRoot = ResolveDevWebRoot();",
    "        if (!Directory.Exists(webRoot)) return;",
    "        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);",
    "        using var watcher = new FileSystemWatcher(webRoot) {",
    "            IncludeSubdirectories = true, EnableRaisingEvents = true",
    "        };",
    "        watcher.Changed += (_, _) => tcs.TrySetResult();",
    "        watcher.Created += (_, _) => tcs.TrySetResult();",
    "        watcher.Renamed += (_, _) => tcs.TrySetResult();",
    "        using var reg = ct.Register(() => tcs.TrySetCanceled());",
    "        try {",
    "            await tcs.Task;",
    "            await ctx.Response.WriteAsync(\"data: reload\\n\\n\", ct);",
    "            await ctx.Response.Body.FlushAsync(ct);",
    "        } catch (OperationCanceledException) { }",
    "    });",
    "}"
};

float codeY = y + 10f;
page1.SetFillColor(226, 232, 240); // #E2E8F0
foreach (string line in serverLines)
{
    page1.DrawText(line, 60, codeY, fontSize: 8.3f, style: FontStyle.Regular, fontFamily: "Consolas");
    codeY += 9.9f;
}

y += serverBoxHeight + 16f;
page1.SetFillColor(148, 163, 184);
page1.DrawText("2. CLIENT SCRIPT SNIPPET (INDEX.HTML)", 48, y, 9f, FontStyle.Bold);

y += 16f;
float clientBoxHeight = 52f;
page1.SetFillColor(15, 23, 42);
page1.DrawRect(48, y, 499, clientBoxHeight, fill: true);
page1.SetFillColor(2, 132, 199); // #0284C7
page1.DrawRect(48, y, 3, clientBoxHeight, fill: true);

string[] clientLines = new[]
{
    "if (location.hostname === 'localhost' || location.hostname === '127.0.0.1') {",
    "    new EventSource('/dev/hot-reload').onmessage = () => location.reload();",
    "}"
};

codeY = y + 10f;
page1.SetFillColor(248, 250, 252); // #F8FAFC
foreach (string line in clientLines)
{
    page1.DrawText(line, 60, codeY, fontSize: 8.5f, style: FontStyle.Regular, fontFamily: "Consolas");
    codeY += 12f;
}

DrawFooter(page1, "Page 1 of 2");

// ==================== PAGE 2: DISK FALLBACK & EMBEDDED HELPERS ====================
var page2 = doc.AddPage();

page2.SetFillColor(234, 88, 12);
page2.DrawRect(0, 0, page2.Width, 4, fill: true);

page2.SetFillColor(234, 88, 12);
page2.DrawText("ASSET RESOLUTION  •  DEV & AOT", 48, 36, 9f, FontStyle.Bold);

page2.SetFillColor(15, 23, 42);
page2.DrawText("Disk Lookup & EmbeddedResource Fallback", 48, 54, 21f, FontStyle.Bold);

page2.SetStrokeColor(226, 232, 240);
page2.DrawLine(48, 86, 547, 86, 1f);

page2.SetFillColor(71, 85, 105);
float p2Y = page2.DrawParagraph(
    "These two helper methods resolve wwwroot/ from disk during local development (so edits apply immediately on Ctrl+S) and seamlessly fall back to assembly EmbeddedResource streams in published NativeAOT binaries.",
    48, 102, maxWidth: 499, fontSize: 10.5f, lineHeightMultiplier: 1.45f);

p2Y += 12f;
page2.SetFillColor(148, 163, 184);
page2.DrawText("3. ASSET LOADER HELPERS (PROGRAM.CS)", 48, p2Y, 9f, FontStyle.Bold);

p2Y += 16f;
float helperBoxHeight = 312f;
page2.SetFillColor(15, 23, 42);
page2.DrawRect(48, p2Y, 499, helperBoxHeight, fill: true);
page2.SetFillColor(234, 88, 12);
page2.DrawRect(48, p2Y, 3, helperBoxHeight, fill: true);

string[] helperLines = new[]
{
    "static string ResolveDevWebRoot()",
    "{",
    "    string local = Path.Combine(Directory.GetCurrentDirectory(), \"wwwroot\");",
    "    if (Directory.Exists(local)) return local;",
    "",
    "    return Path.Combine(",
    "        Directory.GetCurrentDirectory(), \"src\", \"KeenPdf.Server\", \"wwwroot\");",
    "}",
    "",
    "static string ReadWebAsset(string fileName, IWebHostEnvironment env)",
    "{",
    "    if (env.IsDevelopment())",
    "    {",
    "        string diskPath = Path.Combine(ResolveDevWebRoot(), fileName);",
    "        if (File.Exists(diskPath))",
    "            return File.ReadAllText(diskPath);",
    "    }",
    "",
    "    string suffix = $\"wwwroot.{fileName}\";",
    "    var asm = Assembly.GetExecutingAssembly();",
    "    string? resName = asm.GetManifestResourceNames()",
    "        .FirstOrDefault(n => n.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));",
    "",
    "    if (resName is null)",
    "        throw new FileNotFoundException($\"Web asset '{fileName}' not found.\");",
    "",
    "    using var stream = asm.GetManifestResourceStream(resName)!;",
    "    using var reader = new StreamReader(stream);",
    "    return reader.ReadToEnd();",
    "}"
};

codeY = p2Y + 12f;
page2.SetFillColor(226, 232, 240);
foreach (string line in helperLines)
{
    if (!string.IsNullOrEmpty(line))
        page2.DrawText(line, 60, codeY, fontSize: 8.4f, style: FontStyle.Regular, fontFamily: "Consolas");
    codeY += 9.7f;
}

p2Y += helperBoxHeight + 18f;
page2.SetFillColor(148, 163, 184);
page2.DrawText("4. ROUTE REGISTRATION (PROGRAM.CS)", 48, p2Y, 9f, FontStyle.Bold);

p2Y += 16f;
float routeBoxHeight = 64f;
page2.SetFillColor(15, 23, 42);
page2.DrawRect(48, p2Y, 499, routeBoxHeight, fill: true);
page2.SetFillColor(22, 163, 74); // #16A34A
page2.DrawRect(48, p2Y, 3, routeBoxHeight, fill: true);

string[] routeLines = new[]
{
    "app.MapGet(\"/\", () =>",
    "    Results.Text(ReadWebAsset(\"index.html\", app.Environment), \"text/html; charset=utf-8\"));",
    "app.MapGet(\"/presets.js\", () =>",
    "    Results.Text(ReadWebAsset(\"presets.js\", app.Environment), \"application/javascript\"));"
};

codeY = p2Y + 11f;
page2.SetFillColor(248, 250, 252);
foreach (string line in routeLines)
{
    page2.DrawText(line, 60, codeY, fontSize: 8.4f, style: FontStyle.Regular, fontFamily: "Consolas");
    codeY += 11.8f;
}

DrawFooter(page2, "Page 2 of 2");

string outPath = ExampleHelpers.ResolveOutputPath(args, "hot-reload-guide.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");

static void DrawFooter(PdfPageCanvas page, string pageLabel)
{
    page.SetStrokeColor(226, 232, 240); // #E2E8F0
    page.DrawLine(48, 786, 547, 786, 0.8f);

    page.DrawRichText(new[]
    {
        new TextRun("Generated with ", "Arial", 9f, FontStyle.Regular, (148, 163, 184)),
        new TextRun("KeenPdf", "Arial", 9f, FontStyle.Bold, (234, 88, 12)),
        new TextRun("  •  Zero NuGet Dependencies  •  NativeAOT Ready", "Arial", 9f, FontStyle.Regular, (148, 163, 184))
    }, 48, 798);

    page.SetFillColor(100, 116, 139);
    page.DrawText(pageLabel, 498, 798, 9f, FontStyle.Bold);
}

