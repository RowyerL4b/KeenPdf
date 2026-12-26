using System.Text;
using System.Text.Json.Nodes;
using KeenPdf;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using KeenPdf.Layout;
using KeenPdf.Templates;

namespace KeenPdf.Tests;

[TestClass]
public sealed class PdfEngineTests
{
    [TestMethod]
    public void Document_ShouldGenerateValidPdfStructure_WithUnicodeAndStyles()
    {
        using var doc = new PdfDocument();
        var page = doc.AddPage();

        page.SetFillColor(234, 88, 12);
        page.DrawRect(0, 0, page.Width, 60, fill: true);
        page.SetFillColor(255, 255, 255);
        page.DrawText("Hello, Grüße, Bonjour, Γειά σου — NativeAOT PDF! ÄÖÜß Éàçü", 40, 20, 18, FontStyle.Bold | FontStyle.Underline);

        using var ms = new MemoryStream();
        doc.Save(ms);
        byte[] pdfBytes = ms.ToArray();

        Assert.IsGreaterThan(1000, pdfBytes.Length, "PDF output should contain embedded font and page data.");

        string asciiContent = Encoding.ASCII.GetString(pdfBytes);
        Assert.StartsWith("%PDF-1.4", asciiContent);
        Assert.Contains("xref", asciiContent);
        Assert.Contains("ToUnicode", asciiContent);
        Assert.EndsWith("%%EOF\n", asciiContent);
    }

    [TestMethod]
    public void RichText_ShouldSwitchFontsAndBackgroundsInline()
    {
        using var doc = new PdfDocument();
        var page = doc.AddPage();

        float endX = page.DrawRichText(new[]
        {
            new TextRun("Regular ", "Arial", 12f, FontStyle.Regular, (20, 20, 20)),
            new TextRun("Bold Highlight", "Georgia", 14f, FontStyle.Bold, (255, 255, 255), (234, 88, 12)),
            new TextRun(" Code", "Consolas", 11f, FontStyle.Italic, (100, 100, 100))
        }, 40, 100);

        Assert.IsGreaterThan(150f, endX, "Rendered rich text should advance X coordinate.");

        using var ms = new MemoryStream();
        doc.Save(ms);
        Assert.IsGreaterThan(2000, ms.Length);
    }

    [TestMethod]
    public void TemplateRenderer_ShouldRenderJsonWithTableAndHexColors()
    {
        string json = """
        {
          "defaultFont": "Arial",
          "compression": "Fastest",
          "pages": [
            {
              "width": 595,
              "height": 842,
              "elements": [
                { "type": "rect", "x": 0, "y": 0, "w": 595, "h": 50, "fill": true, "color": "#EA580C" },
                { "type": "text", "x": 40, "y": 15, "text": "Automated Test", "size": 18, "style": "Bold", "color": "#FFFFFF" },
                {
                  "type": "table",
                  "x": 40,
                  "y": 80,
                  "widths": [
                    300,
                    215
                  ],
                  "rows": [
                    ["Key", "Value"],
                    ["Engine", "KeenPdf"]
                  ]
                }
              ]
            }
          ]
        }
        """;

        byte[] pdfBytes = PdfTemplateRenderer.RenderFromJson(json);
        string header = Encoding.ASCII.GetString(pdfBytes, 0, 8);

        Assert.AreEqual("%PDF-1.4", header);
        Assert.IsGreaterThan(1000, pdfBytes.Length);
    }

    [TestMethod]
    public void McpServerCore_ShouldListToolsAndRenderBase64()
    {
        var listResult = McpServerCore.Dispatch("tools/list", null, allowDiskWrite: false);
        var tools = listResult["tools"] as JsonArray;
        Assert.IsNotNull(tools);
        Assert.HasCount(3, tools);

        var callParams = new JsonObject
        {
            ["name"] = "render_pdf",
            ["arguments"] = new JsonObject
            {
                ["templateJson"] = """{"pages":[{"elements":[{"type":"text","x":10,"y":10,"text":"MCP OK"}]}]}"""
            }
        };

        var callResult = McpServerCore.Dispatch("tools/call", callParams, allowDiskWrite: false);
        Assert.IsFalse(callResult["isError"]?.GetValue<bool>() ?? true);

        string? text = callResult["content"]?[0]?["text"]?.GetValue<string>();
        Assert.IsNotNull(text);
        Assert.Contains("Base64:", text);
    }

    [TestMethod]
    public void ClearFontCache_ShouldNotBreakSubsequentRenders()
    {
        PdfDocument.ClearFontCache();
        byte[] pdf1 = PdfTemplateRenderer.RenderFromJson("""{"pages":[{"elements":[{"type":"text","x":20,"y":20,"text":"Cache Test 1"}]}]}""");

        PdfDocument.ClearFontCache("Arial");
        byte[] pdf2 = PdfTemplateRenderer.RenderFromJson("""{"pages":[{"elements":[{"type":"text","x":20,"y":20,"text":"Cache Test 2"}]}]}""");

        Assert.IsGreaterThan(500, pdf1.Length);
        Assert.IsGreaterThan(500, pdf2.Length);
    }
}

