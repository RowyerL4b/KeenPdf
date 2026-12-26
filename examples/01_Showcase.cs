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

// ==================== PAGE 1 ====================
var page1 = doc.AddPage();

// Top accent bar
page1.SetFillColor(234, 88, 12); // #EA580C
page1.DrawRect(0, 0, page1.Width, 4, fill: true);

// Header title
page1.SetFillColor(234, 88, 12);
page1.DrawText("KEENPDF  •  .NET 11 NATIVEAOT", 52, 44, fontSize: 9, style: FontStyle.Bold);

page1.SetFillColor(15, 23, 42); // #0F172A
page1.DrawText("Native PDF Engine", 52, 66, fontSize: 28, style: FontStyle.Bold);

page1.SetFillColor(100, 116, 139); // #64748B
page1.DrawText("Zero dependencies, sub-millisecond cold start & system glyph metrics.", 52, 102, fontSize: 11.5f);

// Asymmetric double-wave vector art
var waveLines = new (float X1, float Y1, float X2, float Y2, float Width, byte R, byte G, byte B)[]
{
    (525.5f, 98.0f, 543f, 32.0f, 0.65f, 255, 237, 213),
    (512.6f, 98.9f, 543f, 41.1f, 0.70f, 254, 215, 170),
    (499.6f, 99.7f, 543f, 50.3f, 0.75f, 253, 186, 116),
    (486.7f, 100.6f, 543f, 59.4f, 0.80f, 251, 146, 60),
    (473.8f, 101.4f, 543f, 68.6f, 0.85f, 249, 115, 22),
    (460.9f, 102.3f, 543f, 77.7f, 0.85f, 249, 115, 22),
    (447.9f, 103.1f, 543f, 86.9f, 0.90f, 234, 88, 12),
    (435.0f, 104.0f, 543f, 96.0f, 0.90f, 234, 88, 12),

    (435.0f, 104.0f, 543f, 109.0f, 0.90f, 234, 88, 12),
    (450.0f, 104.8f, 543f, 114.5f, 0.85f, 249, 115, 22),
    (465.0f, 105.6f, 543f, 120.0f, 0.80f, 251, 146, 60),
    (480.0f, 106.4f, 543f, 125.5f, 0.75f, 253, 186, 116),
    (495.0f, 107.2f, 543f, 131.0f, 0.70f, 254, 215, 170),
    (510.0f, 108.0f, 543f, 136.5f, 0.65f, 255, 237, 213)
};

foreach (var line in waveLines)
{
    page1.SetStrokeColor(line.R, line.G, line.B);
    page1.DrawLine(line.X1, line.Y1, line.X2, line.Y2, line.Width);
}

// 3 open KPI blocks
page1.SetStrokeColor(234, 88, 12);
page1.DrawLine(52, 152, 198, 152, 2f);
page1.SetFillColor(15, 23, 42);
page1.DrawText("100% AOT", 52, 164, 17, FontStyle.Bold);
page1.SetFillColor(100, 116, 139);
page1.DrawText("Zero reflection, trim-safe", 52, 187, 9.5f);

page1.SetStrokeColor(2, 132, 199); // #0284C7
page1.DrawLine(224, 152, 370, 152, 2f);
page1.SetFillColor(15, 23, 42);
page1.DrawText("0 NuGets", 224, 164, 17, FontStyle.Bold);
page1.SetFillColor(100, 116, 139);
page1.DrawText("Pure BCL + [LibraryImport]", 224, 187, 9.5f);

page1.SetStrokeColor(22, 163, 74); // #16A34A
page1.DrawLine(396, 152, 543, 152, 2f);
page1.SetFillColor(15, 23, 42);
page1.DrawText("Full Unicode", 396, 164, 17, FontStyle.Bold);
page1.SetFillColor(100, 116, 139);
page1.DrawText("CIDFontType2 + ToUnicode", 396, 187, 9.5f);

// Two-column section with subtle borderless background panels
page1.SetFillColor(248, 250, 252); // #F8FAFC
page1.DrawRect(52, 222, 238, 158, fill: true);

page1.SetFillColor(100, 116, 139);
page1.DrawText("TYPOGRAPHY & GLYPH METRICS", 68, 238, 8.5f, FontStyle.Bold);

page1.SetFillColor(51, 65, 85); // #334155
page1.DrawText("Regular (11pt) — GDI32 & FreeType.", 68, 258, 10.5f, FontStyle.Regular);

page1.SetFillColor(15, 23, 42);
page1.DrawText("Bold (11pt) — Headings & labels.", 68, 279, 10.5f, FontStyle.Bold);

page1.SetFillColor(100, 116, 139);
page1.DrawText("Italic (11pt) — Notes & captions.", 68, 300, 10.5f, FontStyle.Italic);

page1.SetFillColor(234, 88, 12);
page1.DrawText("Bold + Italic + Underline (11pt)", 68, 321, 11f, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline);

page1.DrawRichText(new[]
{
    new TextRun("Inline: ", "Arial", 10f, FontStyle.Bold, (15, 23, 42)),
    new TextRun("Consolas", "Consolas", 9.5f, FontStyle.Regular, (194, 65, 12), (255, 247, 237)),
    new TextRun("  ", "Arial", 10f, FontStyle.Regular, (15, 23, 42)),
    new TextRun("Badge", "Arial", 9f, FontStyle.Bold, (21, 128, 61), (220, 252, 231))
}, 68, 344);

page1.SetFillColor(248, 250, 252);
page1.DrawRect(306, 222, 237, 158, fill: true);

page1.SetFillColor(100, 116, 139);
page1.DrawText("DESIGN PHILOSOPHY", 322, 238, 8.5f, FontStyle.Bold);

page1.SetFillColor(71, 85, 105); // #475569
page1.DrawParagraph(
    "Built directly on raw PDF 1.4 object streams without heavy C++ wrappers. Ideal for serverless workers, containers, and high-throughput billing pipelines.",
    322, 258, maxWidth: 205, fontSize: 10.5f, lineHeightMultiplier: 1.5f);

// Architecture table
page1.SetFillColor(148, 163, 184); // #94A3B8
page1.DrawText("ARCHITECTURE & SUBSYSTEMS", 52, 414, 9f, FontStyle.Bold);

var table = new PdfTableBuilder { CellPadding = 10f, FontSize = 10f };
table.DrawTable(page1, 52, 434, new float[] { 135, 276, 80 }, new[]
{
    new[] { "Subsystem", "Implementation Details", "Status" },
    new[] { "PDF Core", "Raw PDF 1.4 object graph + exact byte xref table", "Ready" },
    new[] { "Compression", "Built-in System.IO.Compression.ZLibStream", "Ready" },
    new[] { "Font Engine", "Windows GDI32 & Linux Fontconfig / FreeType", "Ready" },
    new[] { "Unicode CMap", "Identity-H + ToUnicode (copy/paste & search)", "Ready" },
    new[] { "Raster Images", "Direct JPEG DCTDecode without re-encoding", "Ready" }
});

// Page 1 footer
page1.SetStrokeColor(226, 232, 240); // #E2E8F0
page1.DrawLine(52, 786, 543, 786, 0.8f);
page1.SetFillColor(148, 163, 184);
page1.DrawText("KeenPdf Studio  •  NativeAOT PDF Engine", 52, 798, 9f);
page1.SetFillColor(100, 116, 139);
page1.DrawText("Page 1 of 2", 495, 798, 9f, FontStyle.Bold);

// ==================== PAGE 2 ====================
var page2 = doc.AddPage();

page2.SetFillColor(234, 88, 12);
page2.DrawRect(0, 0, page2.Width, 4, fill: true);

page2.SetFillColor(234, 88, 12);
page2.DrawText("BENCHMARKS & VECTOR PRIMITIVES", 52, 44, 9f, FontStyle.Bold);

page2.SetFillColor(15, 23, 42);
page2.DrawText("Multi-Page & Cold Start Latency", 52, 66, 22, FontStyle.Bold);

page2.SetFillColor(71, 85, 105);
page2.DrawParagraph(
    "This page demonstrates multi-page assembly, glyph-measured automatic word wrapping, and crisp vector graphics compiled into a single standalone NativeAOT binary.",
    52, 102, maxWidth: 491, fontSize: 11f, lineHeightMultiplier: 1.5f);

// Benchmark bar chart
page2.SetFillColor(148, 163, 184);
page2.DrawText("COLD STARTUP TIME (MS) — LOWER IS BETTER", 52, 175, 9f, FontStyle.Bold);

page2.SetStrokeColor(241, 245, 249); // #F1F5F9
page2.DrawLine(52, 215, 543, 215, 0.6f);
page2.DrawLine(52, 275, 543, 275, 0.6f);

page2.SetStrokeColor(203, 213, 225); // #CBD5E1
page2.DrawLine(52, 335, 543, 335, 1.2f);

// Bar 1: KeenPdf
page2.SetFillColor(234, 88, 12);
page2.DrawText("12 ms", 108, 306, 11f, FontStyle.Bold);
page2.DrawRect(84, 323, 84, 12, fill: true);
page2.SetFillColor(15, 23, 42);
page2.DrawText("KeenPdf AOT", 88, 348, 10f, FontStyle.Bold);

// Bar 2: Standard JIT
page2.SetFillColor(100, 116, 139);
page2.DrawText("85 ms", 278, 266, 11f, FontStyle.Bold);
page2.SetFillColor(148, 163, 184);
page2.DrawRect(255, 283, 84, 52, fill: true);
page2.SetFillColor(100, 116, 139);
page2.DrawText("Standard JIT", 260, 348, 10f);

// Bar 3: Heavy Skia / HTML
page2.SetFillColor(100, 116, 139);
page2.DrawText("240 ms", 446, 198, 11f, FontStyle.Bold);
page2.SetFillColor(203, 213, 225);
page2.DrawRect(426, 215, 84, 120, fill: true);
page2.SetFillColor(100, 116, 139);
page2.DrawText("Skia / HTML PDF", 424, 348, 10f);

// Page 2 footer
page2.SetStrokeColor(226, 232, 240);
page2.DrawLine(52, 786, 543, 786, 0.8f);
page2.SetFillColor(148, 163, 184);
page2.DrawText("KeenPdf Studio  •  NativeAOT PDF Engine", 52, 798, 9f);
page2.SetFillColor(100, 116, 139);
page2.DrawText("Page 2 of 2", 495, 798, 9f, FontStyle.Bold);

string outPath = ExampleHelpers.ResolveOutputPath(args, "01_showcase.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");
