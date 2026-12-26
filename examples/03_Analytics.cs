#!/usr/bin/env dotnet
#:project ../src/KeenPdf/KeenPdf.csproj
#:include ./ExampleHelpers.cs
#:property PublishAot=true

using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using Examples;

using var doc = new PdfDocument(defaultFontFamily: "Arial");
var page = doc.AddPage();

// Top accent bar
page.SetFillColor(234, 88, 12); // #EA580C
page.DrawRect(0, 0, page.Width, 4, fill: true);

// Header & status badge
page.SetFillColor(234, 88, 12);
page.DrawText("TELEMETRY REPORT  •  .NET 11 NATIVEAOT", 52, 42, 9f, FontStyle.Bold);

page.SetFillColor(15, 23, 42); // #0F172A
page.DrawText("Live Runtime Analytics", 52, 64, 24f, FontStyle.Bold);

page.SetFillColor(100, 116, 139); // #64748B
page.DrawText("Prepared on-the-fly for: Alex  •  Cluster: eu-central-1", 52, 96, 11f);

page.SetFillColor(220, 252, 231); // #DCFCE7
page.DrawRect(451, 44, 92, 22, fill: true);
page.SetFillColor(21, 128, 61); // #15803D
page.DrawText("CACHE: ON", 465, 50, 9.5f, FontStyle.Bold);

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
page.DrawText("14.2 MB", 66, cardY + 34, 17f, FontStyle.Bold);

// KPI 2
page.SetFillColor(248, 250, 252);
page.DrawRect(221, cardY, cardW, cardH, fill: true);
page.SetStrokeColor(2, 132, 199); // #0284C7
page.DrawLine(221, cardY, 221 + cardW, cardY, 2f);
page.SetFillColor(100, 116, 139);
page.DrawText("FONT CACHE MODE", 235, cardY + 14, 8f, FontStyle.Bold);
page.SetFillColor(15, 23, 42);
page.DrawText("Enabled", 235, cardY + 34, 17f, FontStyle.Bold);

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

float[] barHeights = new float[] { 38f, 61f, 50f, 76f, 88f, 66f, 84f, 79f };
string[] labels = new[] { "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00" };
float barW = 34f;
float gap = 22f;

for (int i = 0; i < barHeights.Length; i++)
{
    float barH = barHeights[i];
    float barX = 80f + i * (barW + gap);
    float barY = chartBottom - barH;

    if (barH >= 84f)
        page.SetFillColor(234, 88, 12); // #EA580C
    else if (barH >= 66f)
        page.SetFillColor(251, 146, 60); // #FB923C
    else if (barH >= 50f)
        page.SetFillColor(148, 163, 184); // #94A3B8
    else
        page.SetFillColor(203, 213, 225); // #CBD5E1

    page.DrawRect(barX, barY, barW, barH, fill: true);

    if (barH >= 84f)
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
    new[] { "Generated At (UTC)", "2026-12-25 10:49:00", "Verified" },
    new[] { "Host OS Architecture", "NativeAOT Runtime", "Native" },
    new[] { "Font Caching", "Static ConcurrentDictionary Hit", "Fast" },
    new[] { "PDF Stream Mode", "In-Memory ZLib FlateDecode + Identity-H", "Optimal" }
});

// Footer
page.SetStrokeColor(226, 232, 240);
page.DrawLine(52, 786, 543, 786, 0.8f);
page.SetFillColor(148, 163, 184);
page.DrawText("Powered by KeenPdf  •  Zero External Dependencies  •  Pure .NET 11", 52, 798, 9f);
page.SetFillColor(100, 116, 139);
page.DrawText("Page 1 of 1", 495, 798, 9f, FontStyle.Bold);

string outPath = ExampleHelpers.ResolveOutputPath(args, "03_analytics.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");
