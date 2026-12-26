#!/usr/bin/env dotnet
#:project ../src/KeenPdf/KeenPdf.csproj
#:include ./ExampleHelpers.cs
#:property PublishAot=true

using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using KeenPdf.Layout;
using Examples;

using var doc = new PdfDocument(defaultFontFamily: "Arial");

// ==================== PAGE 1: BUILD, SERVER, CLI & MCP ====================
var page1 = doc.AddPage();

page1.SetFillColor(234, 88, 12); // #EA580C
page1.DrawRect(0, 0, page1.Width, 4, fill: true);

page1.SetFillColor(234, 88, 12);
page1.DrawText("CLI & BUILD REFERENCE  •  .NET 11 NATIVEAOT", 48, 36, 9f, FontStyle.Bold);

page1.SetFillColor(15, 23, 42); // #0F172A
page1.DrawText("KeenPdf Developer Cheat Sheet", 48, 54, 23f, FontStyle.Bold);

page1.SetFillColor(100, 116, 139); // #64748B
page1.DrawText("Build, Run, Test, CLI, MCP & NativeAOT Publish Commands", 48, 84, 11f);

page1.SetStrokeColor(226, 232, 240); // #E2E8F0
page1.DrawLine(48, 106, 547, 106, 1f);

float y = 124f;

y = DrawCommandSection(page1, y, "1. SOLUTION BUILD & AUTOMATED TESTS", (234, 88, 12), new[]
{
    ("Build entire monorepo", "dotnet build KeenPdf.slnx"),
    ("Run all MSTest unit tests", "dotnet test KeenPdf.slnx"),
    ("Run tests in Release mode", "dotnet test KeenPdf.slnx --configuration Release")
});

y = DrawCommandSection(page1, y + 20f, "2. WEB STUDIO, HTTP API & CLOUD MCP SERVER", (2, 132, 199), new[]
{
    ("Start Studio & API (default port 5000)", "dotnet run --project src/KeenPdf.Server"),
    ("Override Port & API Key via CLI args", "dotnet run --project src/KeenPdf.Server -- --Port=8080 --AuthRequired=true --ApiKey=my-secret"),
    ("Render via curl (JSON -> PDF)", "curl -X POST http://localhost:5000/api/render -H \"X-Api-Key: KeenPdf-demo-secret-key-2026\" --data-binary @template.json -o out.pdf")
});

y = DrawCommandSection(page1, y + 20f, "3. COMMAND-LINE TOOL (CLI) & LOCAL MCP SERVER", (22, 163, 74), new[]
{
    ("CLI: Show help / JSON schema guide", "dotnet run --project src/KeenPdf.Cli -- --guide"),
    ("CLI: Render JSON template to PDF", "dotnet run --project src/KeenPdf.Cli -- -i template.json -o output.pdf"),
    ("CLI: Render from stdin pipe", "cat template.json | dotnet run --project src/KeenPdf.Cli -- -i - -o output.pdf"),
    ("MCP: Smoke-test stdio tools/list", "echo {\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/list\"} | dotnet run --project src/KeenPdf.Mcp")
});

DrawFooter(page1, "Page 1 of 2");

// ==================== PAGE 2: EXAMPLES & NATIVEAOT PUBLISH ====================
var page2 = doc.AddPage();

page2.SetFillColor(234, 88, 12);
page2.DrawRect(0, 0, page2.Width, 4, fill: true);

page2.SetFillColor(234, 88, 12);
page2.DrawText("CLI & BUILD REFERENCE  •  .NET 11 NATIVEAOT", 48, 36, 9f, FontStyle.Bold);

page2.SetFillColor(15, 23, 42);
page2.DrawText("Examples & Standalone Publishing", 48, 54, 22f, FontStyle.Bold);

page2.SetStrokeColor(226, 232, 240);
page2.DrawLine(48, 86, 547, 86, 1f);

float y2 = 106f;

y2 = DrawCommandSection(page2, y2, "4. SINGLE-FILE EXAMPLES (EXAMPLES/*.CS)", (234, 88, 12), new[]
{
    ("01. Multi-page Showcase", "dotnet run examples/01_Showcase.cs"),
    ("02. Modern Commercial Invoice", "dotnet run examples/02_Invoice.cs"),
    ("03. Static Runtime Analytics", "dotnet run examples/03_Analytics.cs"),
    ("04. Long Lorem Ipsum & Word Wrap", "dotnet run examples/04_LongLoremIpsum.cs"),
    ("06. Minimal API Live Server", "dotnet run examples/06_MinimalApiServer.cs"),
    ("07. Hot-Reload SSE Pattern Guide", "dotnet run examples/07_HotReloadGuide.cs"),
    ("08. Regenerate this Cheat Sheet", "dotnet run examples/08_CliCheatSheet.cs --out commands_cheatsheet.pdf")
});

y2 = DrawCommandSection(page2, y2 + 22f, "5. PUBLISH STANDALONE NATIVEAOT BINARIES & NUGET", (100, 116, 139), new[]
{
    ("Pack multi-target NuGet (.NET 10 / 11)", "dotnet pack src/KeenPdf -c Release -o ./publish/nuget"),
    ("Publish CLI (Windows x64)", "dotnet publish src/KeenPdf.Cli -r win-x64 -o ./publish/cli"),
    ("Publish Web Server (Windows x64)", "dotnet publish src/KeenPdf.Server -r win-x64 -o ./publish/server"),
    ("Publish MCP Server (Windows x64)", "dotnet publish src/KeenPdf.Mcp -r win-x64 -o ./publish/mcp"),
    ("Publish CLI (Linux x64)", "dotnet publish src/KeenPdf.Cli -r linux-x64 -o ./publish/cli-linux")
});

DrawFooter(page2, "Page 2 of 2");

string outPath = ExampleHelpers.ResolveOutputPath(args, "08_commands_cheatsheet.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");

static float DrawCommandSection(
    PdfPageCanvas page,
    float startY,
    string title,
    (byte R, byte G, byte B) accentColor,
    (string Label, string Cmd)[] items)
{
    page.SetFillColor(100, 116, 139); // #64748B
    page.DrawText(title, 48, startY, 9.5f, FontStyle.Bold);

    float y = startY + 18f;
    float rowHeight = 32f;
    float boxHeight = items.Length * rowHeight + 14f;

    page.SetFillColor(15, 23, 42); // #0F172A
    page.DrawRect(48, y, 499, boxHeight, fill: true);

    page.SetFillColor(accentColor.R, accentColor.G, accentColor.B);
    page.DrawRect(48, y, 3.5f, boxHeight, fill: true);

    float rowY = y + 10f;
    foreach (var (label, cmd) in items)
    {
        page.SetFillColor(148, 163, 184); // #94A3B8
        page.DrawText($"# {label}", 62, rowY, 9f, FontStyle.Regular, "Arial");

        page.DrawRichText(new[]
        {
            new TextRun("$ ", "Consolas", 9.5f, FontStyle.Bold, (251, 146, 60)),
            new TextRun(cmd, "Consolas", 9.5f, FontStyle.Regular, (248, 250, 252))
        }, 62, rowY + 12.5f);

        rowY += rowHeight;
    }

    return y + boxHeight;
}

static void DrawFooter(PdfPageCanvas page, string pageLabel)
{
    page.SetStrokeColor(226, 232, 240); // #E2E8F0
    page.DrawLine(48, 786, 547, 786, 0.8f);

    page.DrawRichText(new[]
    {
        new TextRun("KeenPdf", "Arial", 9f, FontStyle.Bold, (234, 88, 12)),
        new TextRun("  •  Run all commands from the repository root directory  •  AGPLv3 / Commercial License", "Arial", 9f, FontStyle.Regular, (148, 163, 184))
    }, 48, 798);

    page.SetFillColor(100, 116, 139);
    page.DrawText(pageLabel, 498, 798, 9f, FontStyle.Bold);
}
