#!/usr/bin/env dotnet
#:project ../src/KeenPdf/KeenPdf.csproj
#:include ./ExampleHelpers.cs
#:property PublishAot=true

using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using Examples;

using var doc = new PdfDocument();
var page = doc.AddPage();

// Top accent bar
page.SetFillColor(234, 88, 12); // #EA580C
page.DrawRect(0, 0, page.Width, 4, fill: true);

// Brand mark & sender details
page.SetFillColor(15, 23, 42); // #0F172A
page.DrawRect(52, 38, 40, 40, fill: true);
page.SetFillColor(255, 255, 255);
page.DrawText("KP", 61, 49, 15, FontStyle.Bold);

page.SetFillColor(15, 23, 42);
page.DrawText("KeenPdf Cloud Systems", 104, 40, 15, FontStyle.Bold);
page.SetFillColor(100, 116, 139); // #64748B
page.DrawText("742 Evergreen Terrace  •  billing@keenpdf.dev", 104, 61, 9.5f);

// Invoice title & status badge
page.SetFillColor(234, 88, 12);
page.DrawText("INVOICE", 388, 38, 10, FontStyle.Bold);

page.SetFillColor(15, 23, 42);
page.DrawText("#INV-2026-089", 388, 53, 15, FontStyle.Bold);

page.SetFillColor(100, 116, 139);
page.DrawText("Issued: Dec 25, 2026", 388, 74, 9.5f);

page.SetFillColor(220, 252, 231); // #DCFCE7
page.DrawRect(489, 94, 54, 20, fill: true);
page.SetFillColor(21, 128, 61); // #15803D
page.DrawText("PAID", 503, 99, 9.5f, FontStyle.Bold);

// Billing & payment info panel
page.SetFillColor(248, 250, 252); // #F8FAFC
page.DrawRect(52, 132, 491, 86, fill: true);

page.SetFillColor(148, 163, 184); // #94A3B8
page.DrawText("BILLED TO", 68, 146, 8.5f, FontStyle.Bold);

page.SetFillColor(15, 23, 42);
page.DrawText("Acme Enterprise Solutions Ltd.", 68, 162, 11.5f, FontStyle.Bold);

page.SetFillColor(71, 85, 105); // #475569
page.DrawParagraph(
    "Attn: Accounts Payable\n100 Innovation Drive, Suite 400",
    68, 180, maxWidth: 220, fontSize: 9.5f, lineHeightMultiplier: 1.4f);

page.SetStrokeColor(226, 232, 240); // #E2E8F0
page.DrawLine(318, 146, 318, 204, 0.8f);

page.SetFillColor(148, 163, 184);
page.DrawText("PAYMENT SUMMARY", 336, 146, 8.5f, FontStyle.Bold);

page.SetFillColor(71, 85, 105);
page.DrawText("Method: Wire Transfer (ACH)", 336, 164, 9.5f);
page.DrawText("Terms: Paid in Full", 336, 180, 9.5f);
page.DrawText("Currency: USD ($)", 336, 196, 9.5f);

// Line items table
var table = new PdfTableBuilder { CellPadding = 10f, FontSize = 10f };
float afterTableY = table.DrawTable(page, 52, 248, new float[] { 251, 56, 92, 92 }, new[]
{
    new[] { "Service / Description", "Qty", "Unit Price", "Total" },
    new[] { "NativeAOT PDF Engine Enterprise License", "1", "$499.00", "$499.00" },
    new[] { "High-Throughput Worker Node Setup", "3", "$150.00", "$450.00" },
    new[] { "Custom Font Subsetting & Unicode CMap", "1", "$120.00", "$120.00" },
    new[] { "24/7 Priority SLA Support (Annual)", "1", "$250.00", "$250.00" }
});

// Notes on the left & totals panel on the right
float summaryY = afterTableY + 24;

page.SetFillColor(148, 163, 184);
page.DrawText("NOTES", 52, summaryY + 8, 8.5f, FontStyle.Bold);

page.SetFillColor(100, 116, 139);
page.DrawParagraph(
    "Commercial enterprise license — unlimited deployment, zero runtime royalties.",
    52, summaryY + 24, maxWidth: 230, fontSize: 9.5f, lineHeightMultiplier: 1.45f);

page.SetFillColor(248, 250, 252);
page.DrawRect(318, summaryY, 225, 98, fill: true);

page.SetFillColor(100, 116, 139);
page.DrawText("Subtotal", 334, summaryY + 16, 10f);
page.SetFillColor(51, 65, 85); // #334155
page.DrawText("$1,319.00", 474, summaryY + 16, 10f);

page.SetFillColor(100, 116, 139);
page.DrawText("Tax (0%)", 334, summaryY + 36, 10f);
page.SetFillColor(51, 65, 85);
page.DrawText("$0.00", 494, summaryY + 36, 10f);

page.SetStrokeColor(226, 232, 240);
page.DrawLine(334, summaryY + 56, 527, summaryY + 56, 0.8f);

page.SetFillColor(15, 23, 42);
page.DrawText("Total Paid", 334, summaryY + 68, 11.5f, FontStyle.Bold);
page.SetFillColor(234, 88, 12);
page.DrawText("$1,319.00", 463, summaryY + 68, 12.5f, FontStyle.Bold);

// Footer
page.SetStrokeColor(226, 232, 240);
page.DrawLine(52, 786, 543, 786, 0.8f);
page.SetFillColor(148, 163, 184);
page.DrawText("Thank you for your business  •  Generated natively in C# (.NET 11)", 52, 798, 9f);
page.SetFillColor(100, 116, 139);
page.DrawText("Page 1 of 1", 495, 798, 9f, FontStyle.Bold);

string outPath = ExampleHelpers.ResolveOutputPath(args, "02_invoice.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");
