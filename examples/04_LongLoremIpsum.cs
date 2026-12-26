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
var pages = new List<PdfPageCanvas>();

PdfPageCanvas CreatePage()
{
    var p = doc.AddPage();
    pages.Add(p);
    return p;
}

var page = CreatePage();

// Top accent bar & aligned header (left/right margin = 48pt)
page.SetFillColor(234, 88, 12); // #EA580C
page.DrawRect(0, 0, page.Width, 4, fill: true);

page.SetFillColor(234, 88, 12);
page.DrawText("EDITORIAL LAYOUT  •  AUTO-FLOW", 48, 38, 9f, FontStyle.Bold);

page.SetFillColor(15, 23, 42); // #0F172A
page.DrawText("Long-Form Typography & Word Wrap", 48, 58, 22f, FontStyle.Bold);

page.SetFillColor(100, 116, 139); // #64748B
page.DrawText("Automatic glyph-measured line breaking & dynamic vertical flow", 48, 88, 11f);

page.SetStrokeColor(226, 232, 240); // #E2E8F0
page.DrawLine(48, 110, 547, 110, 1f);

const float bottomLimitY = 776f;
const float nextPageStartY = 48f;
float y = 132f;

// 1. Standard editorial paragraph (Georgia 11.5pt)
page.SetFillColor(148, 163, 184); // #94A3B8
page.DrawText("1. STANDARD EDITORIAL PARAGRAPH (GEORGIA, 11.5PT)", 48, y, 9f, FontStyle.Bold);
y += 18f;

string lorem1 =
    "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
    "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. " +
    "Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. " +
    "Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.\n\n" +
    "Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, " +
    "eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem " +
    "quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. " +
    "Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi " +
    "tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem.\n\n" +
    "Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur? " +
    "Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum " +
    "fugiat quo voluptas nulla pariatur? At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum " +
    "deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident, similique sunt in culpa " +
    "qui officia deserunt mollit anim id est laborum and dolorum fuga.\n\n" +
    "Et harum quidem rerum facilis est et expedita distinctio. Nam libero tempore, cum soluta nobis est eligendi optio cumque nihil " +
    "impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est, omnis dolor repellendus. Temporibus autem " +
    "quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet ut et voluptates repudiandae sint et molestiae non recusandae. " +
    "Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias consequatur aut perferendis doloribus asperiores repellat.";

(page, y) = page.DrawParagraphFlow(
    lorem1,
    x: 48,
    y: y,
    maxWidth: 499,
    fontSize: 11.5f,
    style: FontStyle.Regular,
    lineHeightMultiplier: 1.45f,
    fontFamily: "Georgia",
    bottomLimitY: bottomLimitY,
    nextPageStartY: nextPageStartY,
    onPageBreak: CreatePage,
    color: (51, 65, 85));

// 2. Larger lead paragraph (Arial 12.5pt)
y += 18f;
if (y + 36f > bottomLimitY) { page = CreatePage(); y = nextPageStartY; }

page.SetFillColor(234, 88, 12);
page.DrawText("2. LARGER LEAD PARAGRAPH (ARIAL, 12.5PT, LINEHEIGHT 1.45)", 48, y, 9f, FontStyle.Bold);
y += 18f;

string lorem2 =
    "Curabitur pretium tincidunt lacus. Nulla gravida orci a odio. Nullam varius, turpis et commodo pharetra, est eros bibendum elit, " +
    "nec luctus magna felis sollicitudin mauris. Integer in mauris eu nibh euismod gravida. Duis ac tellus et risus vulputate vehicula. " +
    "Donec lobortis risus a elit. Etiam tempor. Ut ullamcorper, ligula eu tempor congue, eros est euismod turpis, id tincidunt sapien risus a quam.\n\n" +
    "Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat. Cras mollis scelerisque nunc. " +
    "Nullam arcu. Aliquam consequat. Curabitur augue lorem, dapibus quis, laoreet et, pretium ac, nisi. Aenean magna nisl, mollis quis, " +
    "molestie eu, feugiat in, orci. In hac habitasse platea dictumst. Fusce convallis, mauris imperdiet gravida bibendum, nisl turpis suscipit " +
    "mauris, sed placerat ipsum urna sed risus. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos hymenaeos.\n\n" +
    "Nam dui mi, tincidunt quis, accumsan porttitor, facilisis luctus, metus. Phasellus ultrices nulla quis nibh. Quisque a lectus. " +
    "Donec consectetuer ligula vulputate sem tristique cursus. Nam nulla quam, gravida non, commodo a, sodales sit amet, nisi. Pellentesque " +
    "fermentum dolor. Aliquam quam lectus, facilisis auctor, ultrices ut, elementum vulputate, nunc. Sed adipiscing ornare risus. Morbi est est, " +
    "blandit sit amet, sagittis vel, euismod vel, velit. Pellentesque egestas sem. Suspendisse commodo ullamcorper magna.\n\n" +
    "Nulla sed leo. Integer in mauris eu nibh euismod gravida. Duis ac tellus et risus vulputate vehicula. Donec lobortis risus a elit. " +
    "Etiam tempor. Ut ullamcorper, ligula eu tempor congue, eros est euismod turpis, id tincidunt sapien risus a quam. Maecenas fermentum " +
    "consequat mi. Donec fermentum. Pellentesque malesuada nulla a mi. Duis sapien sem, aliquet nec, commodo eget, consequat quis, neque. " +
    "Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat. Cras mollis scelerisque nunc. Nullam arcu. Aliquam consequat.";

(page, y) = page.DrawParagraphFlow(
    lorem2,
    x: 48,
    y: y,
    maxWidth: 499,
    fontSize: 12.5f,
    style: FontStyle.Regular,
    lineHeightMultiplier: 1.45f,
    fontFamily: "Arial",
    bottomLimitY: bottomLimitY,
    nextPageStartY: nextPageStartY,
    onPageBreak: CreatePage,
    color: (30, 41, 59));

// 3. Monospace log block (Consolas 10pt)
y += 18f;
if (y + 50f > bottomLimitY) { page = CreatePage(); y = nextPageStartY; }

page.SetFillColor(100, 116, 139);
page.DrawText("3. MONOSPACE LOG BLOCK (CONSOLAS, 10PT)", 48, y, 9f, FontStyle.Bold);
y += 18f;

string loremCode =
    "[INFO] Maecenas fermentum consequat mi. Donec fermentum. Pellentesque malesuada nulla a mi.\n" +
    "[WARN] Duis sapien sem, aliquet nec, commodo eget, consequat quis, neque. Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat.";

(page, y) = page.DrawParagraphFlow(
    loremCode,
    x: 48,
    y: y,
    maxWidth: 499,
    fontSize: 10f,
    style: FontStyle.Regular,
    lineHeightMultiplier: 1.45f,
    fontFamily: "Consolas",
    bottomLimitY: bottomLimitY,
    nextPageStartY: nextPageStartY,
    onPageBreak: CreatePage,
    color: (51, 65, 85));

// 4. Auto-wrapped table cells
y += 18f;
if (y + 130f > bottomLimitY) { page = CreatePage(); y = nextPageStartY; }

page.SetFillColor(148, 163, 184);
page.DrawText("4. AUTO-WRAPPED TABLE CELLS", 48, y, 9f, FontStyle.Bold);
y += 18f;

var table = new PdfTableBuilder { CellPadding = 9f, FontSize = 10f };
table.DrawTable(page, 48, y, new float[] { 135, 364 }, new[]
{
    new[] { "Section", "Auto-Wrapped Cell Content" },
    new[] { "Clause I", "Nam dui ligula, fringilla a, euismod sodales, sollicitudin vel, wisi. Morbi auctor lorem non justo. Nam lacus libero, pretium at, lobortis vitae, ultricies et, tellus." },
    new[] { "Clause II", "Donec aliquet, tortor sed accumsan bibendum, erat ligula aliquet magna, vitae ornare odio metus a mi. Morbi ac orci et nisl hendrerit mollis." }
});

// Repeating footer across all generated pages
for (int i = 0; i < pages.Count; i++)
{
    var p = pages[i];
    p.SetFillColor(248, 250, 252); // #F8FAFC
    p.DrawRect(0, 796, p.Width, 46, fill: true);

    p.SetStrokeColor(226, 232, 240); // #E2E8F0
    p.DrawLine(48, 796, 547, 796, 0.8f);

    p.SetFillColor(100, 116, 139); // #64748B
    p.DrawText($"KeenPdf Editorial  •  Auto-Pagination & Word Wrap  •  Page {i + 1} of {pages.Count}", 48, 812, 9f);
}

string outPath = ExampleHelpers.ResolveOutputPath(args, "04_lorem_ipsum.pdf");
doc.Save(outPath);
Console.WriteLine($"Saved: {Path.GetFullPath(outPath)}");
