# KeenPdf

A lightweight, **zero-dependency** PDF 1.4 generation engine for **C# & .NET 11**, engineered from scratch for **NativeAOT** (`PublishAot=true`) and trim-safety.

No `SkiaSharp`, no `iText`, no `QuestPDF`, no headless browser — just pure .NET BCL, compile-time `[LibraryImport]` OS font bindings, and direct binary PDF construction.

## Ecosystem & Repository Structure

```text
├── src/
│   ├── KeenPdf/           # Core PDF engine & declarative JSON template renderer (0 NuGet dependencies)
│   ├── KeenPdf.Cli/       # Standalone NativeAOT command-line tool (keenpdf-cli)
│   ├── KeenPdf.Server/    # HTTP API, interactive Web Playground & cloud Streamable HTTP MCP (/mcp)
│   └── KeenPdf.Mcp/       # Local stdio Model Context Protocol server for AI agents (keenpdf-mcp)
├── tests/
│   └── KeenPdf.Tests/     # Automated MSTest suite
└── examples/              # Single-file .NET 11 showcase scripts & MCP client config
```

## Key Features

- **100% NativeAOT & Trim-Compatible** — Zero reflection, zero runtime code generation (`System.Text.Json` Source Generators + `[LibraryImport]`).
- **Full Unicode & Cyrillic Support** — Embeds native TrueType fonts (`Type0` + `CIDFontType2` + `Identity-H` + `ToUnicode` CMap) for proper text selection, copy/paste, and search.
- **Cross-Platform System Fonts** — Uses `gdi32.dll` on Windows and `libfontconfig` / `libfreetype` on Linux with thread-safe in-memory caching (`PdfDocument.ClearFontCache()`).
- **Rich Typography & Layout** — `Regular`, `Bold`, `Italic`, `Underline`, per-word/inline `DrawRichText` (mixed fonts, sizes, colors, and highlights), word-wrapped paragraphs with auto-pagination, auto-sized tables, vector primitives, and direct JPEG (`DCTDecode`) embedding.
- **Declarative JSON Templates & MCP** — Render PDFs from JSON via C# API, CLI, HTTP REST endpoint, interactive browser studio (with Light/Dark theme), or AI agents over MCP (`stdio` and cloud `HTTP`).

---

## 1. Library Quick Start (C#)

```csharp
using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using KeenPdf.Layout;

using var doc = new PdfDocument(defaultFontFamily: "Arial");
var page = doc.AddPage();

// Top accent bar & clean header
page.SetFillColor(234, 88, 12);
page.DrawRect(0, 0, page.Width, 4, fill: true);

page.SetFillColor(15, 23, 42);
page.DrawText("Invoice #2026-01", 48, 36, fontSize: 22, style: FontStyle.Bold);

// Inline mixed fonts & highlights
page.DrawRichText(new[]
{
    new TextRun("Status: ", "Arial", 11.5f, FontStyle.Regular, (71, 85, 105)),
    new TextRun(" PAID ", "Consolas", 10.5f, FontStyle.Bold, (21, 128, 61), (220, 252, 231))
}, 48, 72);

// Auto-sized table
var table = new PdfTableBuilder { CellPadding = 9f, FontSize = 10f };
table.DrawTable(page, 48, 108, new float[] { 359, 140 }, new[]
{
    new[] { "Item", "Price" },
    new[] { "NativeAOT PDF License", "\$0.00 (AGPLv3)" }
});

doc.Save("invoice.pdf");
```

---

## 2. CLI Tool (`keenpdf-cli`)

Render JSON templates directly from the terminal or CI pipelines:

```bash
# Render template.json -> output.pdf
dotnet run --project src/KeenPdf.Cli -- -i template.json -o output.pdf

# Pipe JSON from stdin
cat template.json | dotnet run --project src/KeenPdf.Cli -- -i - -o output.pdf

# Print embedded JSON template schema & examples
dotnet run --project src/KeenPdf.Cli -- --guide
```

---

## 3. Web Studio & HTTP API (`KeenPdf.Server`)

Starts a lightweight Minimal API server with an embedded single-page playground (JSON editor, preset templates, live PDF preview, and schema guide):

```bash
# Start on default port (5000 from appsettings.json)
dotnet run --project src/KeenPdf.Server

# Override port and API key via CLI arguments
dotnet run --project src/KeenPdf.Server -- --Port=8080 --ApiKey=my-secret

# Run via Docker
docker build -f src/KeenPdf.Server/Dockerfile -t keenpdf-server .
docker run --rm -p 5000:5000 keenpdf-server
```

- **Interactive Playground:** `http://localhost:5000/`
- **Template Guide:** `http://localhost:5000/guide`
- **Render API:** `POST /api/render` (protected by `X-Api-Key` header when `AuthRequired` is enabled in `appsettings.json`)
- **Cloud MCP Endpoint:** `POST /mcp` (Streamable HTTP JSON-RPC 2.0)

---

## 4. MCP Integration for AI Agents (`keenpdf-mcp`)

Connect **Claude Desktop**, **Cursor**, or **VS Code** to generate PDFs on demand using either the local `stdio` binary or a cloud HTTP server (see `examples/mcp-config.example.json`):

```json
{
  "mcpServers": {
    "KeenPdf-local": {
      "command": "path/to/keenpdf-mcp.exe",
      "args": []
    },
    "KeenPdf-cloud": {
      "type": "http",
      "url": "http://localhost:5000/mcp",
      "headers": {
        "X-Api-Key": "KeenPdf-demo-secret-key-2026"
      }
    }
  }
}
```

Exposed MCP tools:
- `get_template_guide` — Returns the JSON template specification and examples.
- `render_pdf` — Renders a JSON template to disk (local `stdio`) or returns Base64 PDF bytes (cloud `HTTP`).
- `clear_font_cache` — Evicts cached system fonts from memory.

---

## 5. Single-File Examples (`examples/`)

Run any standalone .NET 11 script directly from the repository root:

```bash
dotnet run examples/01_Showcase.cs        # Multi-page engine showcase & vector primitives
dotnet run examples/02_Invoice.cs         # Modern commercial invoice layout
dotnet run examples/03_Analytics.cs       # Static runtime telemetry report & bar chart
dotnet run examples/04_LongLoremIpsum.cs  # Multi-page auto-flow & word wrapping
dotnet run examples/06_MinimalApiServer.cs # Live HTTP + MCP server sample
dotnet run examples/07_HotReloadGuide.cs  # Zero-dependency SSE hot-reload pattern
dotnet run examples/08_CliCheatSheet.cs   # Printable 2-page CLI & build cheat sheet
```

---

## Building NativeAOT Binaries & Running Tests

```bash
# Run automated unit tests
dotnet test KeenPdf.slnx

# Publish standalone native executables (Windows x64 example)
dotnet publish src/KeenPdf.Cli -r win-x64 -o ./publish/cli
dotnet publish src/KeenPdf.Server -r win-x64 -o ./publish/server
dotnet publish src/KeenPdf.Mcp -r win-x64 -o ./publish/mcp
```

## License

**KeenPdf** is dual-licensed under **GNU AGPLv3** and a **Commercial License**:

- **Open Source (GNU AGPLv3):** Free for open-source projects and personal evaluation under the terms of the [GNU Affero General Public License v3.0](LICENSE). Network/SaaS use or distribution requires releasing your full application source code under AGPLv3.
- **Commercial License:** Required for proprietary software, commercial SaaS, or closed-source internal deployments without copyleft obligations.

Copyright (c) 2026 **Rowyer L4b**.
