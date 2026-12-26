// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using KeenPdf.Elements;
using KeenPdf.Fonts;
using KeenPdf.Layout;

namespace KeenPdf.Templates;

/// <summary>
/// Renders declarative JSON templates into PDF documents with hybrid flow and absolute positioning.
/// </summary>
public static class PdfTemplateRenderer
{
    private const float DefaultMarginX = 40f;
    private const float DefaultStartY = 40f;

    /// <summary>
    /// Deserializes a JSON template, renders it into a PDF document, and returns the binary output alongside page count and timing metrics.
    /// </summary>
    public static PdfRenderResult RenderWithMetrics(string json, PdfRenderOptions? options = null)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var template = JsonSerializer.Deserialize(json, PdfTemplateJsonContext.Default.PdfTemplate)
            ?? throw new InvalidDataException("Invalid or empty PDF JSON template.");

        using var ms = new MemoryStream();
        var (pageCount, limitReached) = RenderCore(template, ms, options);
        sw.Stop();

        return new PdfRenderResult(ms.ToArray(), pageCount, limitReached, sw.Elapsed.TotalMilliseconds);
    }

    /// <summary>
    /// Deserializes a JSON template and returns the generated PDF document as a byte array.
    /// </summary>
    public static byte[] RenderFromJson(string json) => RenderWithMetrics(json).PdfBytes;

    /// <summary>
    /// Renders a strongly-typed <see cref="PdfTemplate"/> instance directly into the specified output stream.
    /// </summary>
    public static void Render(PdfTemplate template, Stream outputStream) =>
        RenderCore(template, outputStream, options: null);

    private static (int PageCount, bool LimitReached) RenderCore(
        PdfTemplate template,
        Stream outputStream,
        PdfRenderOptions? options)
    {
        var compression = ParseCompression(template.Compression);
        using var doc = new PdfDocument(template.DefaultFont, template.UseCache)
        {
            MaxPages = options?.MaxPages,
            OnPageLimitPage = options?.OnPageLimitPage
        };

        if (template.Pages.Count == 0)
            doc.AddPage();

        var createdPages = new List<PdfPageCanvas>();

        foreach (var pageTpl in template.Pages)
        {
            var canvas = doc.AddPage(pageTpl.Width, pageTpl.Height);
            if (!doc.PageLimitReached)
                createdPages.Add(canvas);

            float cursorY = template.MarginTop;
            float bottomLimit = template.AutoPageBreak
                ? pageTpl.Height - template.MarginBottom
                : float.MaxValue;

            PdfPageCanvas CreateContinuationPage()
            {
                var next = doc.AddPage(pageTpl.Width, pageTpl.Height);
                if (!doc.PageLimitReached)
                    createdPages.Add(next);
                return next;
            }

            foreach (var element in pageTpl.Elements)
            {
                (canvas, cursorY) = RenderElement(
                    canvas,
                    element,
                    cursorY,
                    bottomLimit,
                    template.MarginTop,
                    template.AutoPageBreak ? CreateContinuationPage : null);
            }
        }

        // Draw repeating footer across content pages (excluding the stub promo page if appended)
        if (template.Footer is { } footer && createdPages.Count > 0)
        {
            int totalPages = doc.PageCount;
            for (int i = 0; i < createdPages.Count; i++)
            {
                var page = createdPages[i];
                float footerBandHeight = 38f;
                float footerTopY = page.Height - footerBandHeight;

                if (TryParseColor(footer.BackgroundColor) is var (bgR, bgG, bgB))
                {
                    page.SetFillColor(bgR, bgG, bgB);
                    page.DrawRect(0, footerTopY, page.Width, footerBandHeight, fill: true);
                }

                ApplyColor(page, footer.Color, isFill: true);
                ApplyColor(page, footer.Color, isFill: false);

                string resolvedText = footer.Text
                    .Replace("{page}", (i + 1).ToString(CultureInfo.InvariantCulture))
                    .Replace("{pages}", totalPages.ToString(CultureInfo.InvariantCulture));

                page.DrawText(resolvedText, DefaultMarginX, footerTopY + 13f, footer.Size, ParseStyle(footer.Style), footer.Font);
            }
        }

        doc.Save(outputStream, compression);
        return (doc.PageCount, doc.PageLimitReached);
    }

    private static (PdfPageCanvas Canvas, float NextCursorY) RenderElement(
        PdfPageCanvas canvas,
        PdfElementTemplate element,
        float cursorY,
        float bottomLimit,
        float topMargin,
        Func<PdfPageCanvas>? onPageBreak)
    {
        PdfPageCanvas activeCanvas = canvas;
        float x = element.X ?? DefaultMarginX;
        float y = (element.Y ?? cursorY) + element.MarginTop;

        // Auto page-break applies when element flows naturally (Y is omitted) and is not marked Absolute
        bool canAutoBreak = !element.Absolute && !element.Y.HasValue && onPageBreak != null;

        if (canAutoBreak && element is not ParagraphElementTemplate and not TableElementTemplate)
        {
            float estimatedHeight = element switch
            {
                RectElementTemplate r => r.H,
                JpegElementTemplate j => j.H,
                TextElementTemplate t => t.Size * 1.35f,
                RichTextElementTemplate rt => (rt.Runs.Count > 0 ? rt.Runs.Max(r => r.Size) : 12f) * 1.35f,
                _ => 0f
            };

            if (y + estimatedHeight > bottomLimit)
            {
                activeCanvas = onPageBreak!();
                y = topMargin + element.MarginTop;
            }
        }


        float bottomY = y;

        switch (element)
        {
            case RectElementTemplate rect:
                ApplyColor(activeCanvas, rect.Color, rect.Fill);
                activeCanvas.DrawRect(x, y, rect.W, rect.H, rect.Fill, rect.LineWidth);
                bottomY = y + rect.H;
                break;

            case LineElementTemplate line:
                float lx1 = line.X1 ?? x;
                float ly1 = (line.Y1 ?? (element.Y ?? cursorY)) + element.MarginTop;
                float ly2 = line.Y2 ?? ly1;
                ApplyColor(activeCanvas, line.Color, isFill: false);
                activeCanvas.DrawLine(lx1, ly1, line.X2, ly2, line.LineWidth);
                bottomY = Math.Max(ly1, ly2) + line.LineWidth;
                break;

            case TextElementTemplate text:
                ApplyColor(activeCanvas, text.Color, isFill: true);
                ApplyColor(activeCanvas, text.Color, isFill: false);
                activeCanvas.DrawText(text.Text, x, y, text.Size, ParseStyle(text.Style), text.Font);
                bottomY = y + text.Size * 1.35f;
                break;

            case RichTextElementTemplate rich:
                var runs = new List<TextRun>(rich.Runs.Count);
                float maxRunSize = 12f;
                foreach (var r in rich.Runs)
                {
                    if (r.Size > maxRunSize) maxRunSize = r.Size;
                    runs.Add(new TextRun(
                        r.Text,
                        r.Font,
                        r.Size,
                        ParseStyle(r.Style),
                        TryParseColor(r.Color),
                        TryParseColor(r.BackgroundColor)));
                }
                activeCanvas.DrawRichText(runs, x, y);
                bottomY = y + maxRunSize * 1.35f;
                break;

            case ParagraphElementTemplate para:
                (activeCanvas, bottomY) = activeCanvas.DrawParagraphFlow(
                    para.Text,
                    x,
                    y,
                    para.MaxWidth,
                    para.Size,
                    ParseStyle(para.Style),
                    para.LineHeight,
                    para.Font,
                    bottomLimit,
                    topMargin,
                    element.Absolute ? null : onPageBreak,
                    TryParseColor(para.Color));
                break;

            case TableElementTemplate tbl:
                var builder = new PdfTableBuilder
                {
                    FontFamily = tbl.Font,
                    FontSize = tbl.FontSize,
                    CellPadding = tbl.CellPadding,
                    HasHeaderRow = tbl.HasHeader
                };
                (activeCanvas, bottomY) = builder.DrawTableFlow(
                    activeCanvas,
                    x,
                    y,
                    tbl.Widths,
                    tbl.Rows,
                    bottomLimit,
                    topMargin,
                    element.Absolute ? null : onPageBreak);
                break;

            case JpegElementTemplate img:
                byte[] jpegBytes;
                if (!string.IsNullOrWhiteSpace(img.Base64))
                    jpegBytes = Convert.FromBase64String(img.Base64);
                else if (!string.IsNullOrWhiteSpace(img.Path) && File.Exists(img.Path))
                    jpegBytes = File.ReadAllBytes(img.Path);
                else
                    throw new InvalidDataException("JPEG element requires valid 'base64' data or an existing file 'path'.");

                activeCanvas.DrawJpeg(jpegBytes, x, y, img.W, img.H);
                bottomY = y + img.H;
                break;
        }

        float nextCursor = element.Absolute ? cursorY : bottomY + element.MarginBottom;
        return (activeCanvas, nextCursor);
    }

    /// <summary>
    /// Returns the embedded Markdown specification and examples for constructing KeenPdf JSON templates.
    /// </summary>
    public static string GetTemplateGuide()
    {
        var asm = typeof(PdfTemplateRenderer).Assembly;
        string? resName = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("TEMPLATE_GUIDE.md", StringComparison.OrdinalIgnoreCase));

        if (resName is null)
            return "Template guide resource not found.";

        using var stream = asm.GetManifestResourceStream(resName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static float RenderElement(PdfPageCanvas canvas, PdfElementTemplate element, float cursorY)
    {
        float x = element.X ?? DefaultMarginX;
        float y = (element.Y ?? cursorY) + element.MarginTop;
        float bottomY = y;

        switch (element)
        {
            case RectElementTemplate rect:
                ApplyColor(canvas, rect.Color, rect.Fill);
                canvas.DrawRect(x, y, rect.W, rect.H, rect.Fill, rect.LineWidth);
                bottomY = y + rect.H;
                break;

            case LineElementTemplate line:
                float lx1 = line.X1 ?? x;
                float ly1 = (line.Y1 ?? (element.Y ?? cursorY)) + element.MarginTop;
                float ly2 = line.Y2 ?? ly1;
                ApplyColor(canvas, line.Color, isFill: false);
                canvas.DrawLine(lx1, ly1, line.X2, ly2, line.LineWidth);
                bottomY = Math.Max(ly1, ly2) + line.LineWidth;
                break;

            case TextElementTemplate text:
                ApplyColor(canvas, text.Color, isFill: true);
                ApplyColor(canvas, text.Color, isFill: false);
                canvas.DrawText(text.Text, x, y, text.Size, ParseStyle(text.Style), text.Font);
                bottomY = y + text.Size * 1.35f;
                break;

            case RichTextElementTemplate rich:
                var runs = new List<TextRun>(rich.Runs.Count);
                float maxRunSize = 12f;
                foreach (var r in rich.Runs)
                {
                    if (r.Size > maxRunSize) maxRunSize = r.Size;
                    runs.Add(new TextRun(
                        r.Text,
                        r.Font,
                        r.Size,
                        ParseStyle(r.Style),
                        TryParseColor(r.Color),
                        TryParseColor(r.BackgroundColor)));
                }
                canvas.DrawRichText(runs, x, y);
                bottomY = y + maxRunSize * 1.35f;
                break;

            case ParagraphElementTemplate para:
                ApplyColor(canvas, para.Color, isFill: true);
                ApplyColor(canvas, para.Color, isFill: false);
                bottomY = canvas.DrawParagraph(para.Text, x, y, para.MaxWidth, para.Size, ParseStyle(para.Style), para.LineHeight, para.Font);
                break;

            case TableElementTemplate tbl:
                var builder = new PdfTableBuilder
                {
                    FontFamily = tbl.Font,
                    FontSize = tbl.FontSize,
                    CellPadding = tbl.CellPadding,
                    HasHeaderRow = tbl.HasHeader
                };
                bottomY = builder.DrawTable(canvas, x, y, tbl.Widths, tbl.Rows);
                break;

            case JpegElementTemplate img:
                byte[] jpegBytes;
                if (!string.IsNullOrWhiteSpace(img.Base64))
                    jpegBytes = Convert.FromBase64String(img.Base64);
                else if (!string.IsNullOrWhiteSpace(img.Path) && File.Exists(img.Path))
                    jpegBytes = File.ReadAllBytes(img.Path);
                else
                    throw new InvalidDataException("JPEG element requires valid 'base64' data or an existing file 'path'.");

                canvas.DrawJpeg(jpegBytes, x, y, img.W, img.H);
                bottomY = y + img.H;
                break;
        }

        return element.Absolute ? cursorY : bottomY + element.MarginBottom;
    }

    private static void ApplyColor(PdfPageCanvas canvas, string? colorSpec, bool isFill)
    {
        if (TryParseColor(colorSpec) is var (r, g, b))
        {
            if (isFill) canvas.SetFillColor(r, g, b);
            else canvas.SetStrokeColor(r, g, b);
        }
    }

    private static (byte R, byte G, byte B)? TryParseColor(string? colorSpec)
    {
        if (string.IsNullOrWhiteSpace(colorSpec))
            return null;

        ReadOnlySpan<char> span = colorSpec.AsSpan().Trim();
        //if (span.Length > 0 && span[0] == '#') // for .net 8
        if (span.StartsWith('#'))
        {
            span = span.Slice(1);
            if (span.Length == 6 &&
                byte.TryParse(span.Slice(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r) &&
                byte.TryParse(span.Slice(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g) &&
                byte.TryParse(span.Slice(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
            {
                return (r, g, b);
            }
        }
        else if (span.Contains(','))
        {
            string[] parts = colorSpec.Split(',');
            if (parts.Length == 3 &&
                byte.TryParse(parts[0].Trim(), out byte r) &&
                byte.TryParse(parts[1].Trim(), out byte g) &&
                byte.TryParse(parts[2].Trim(), out byte b))
            {
                return (r, g, b);
            }
        }

        return null;
    }

    private static FontStyle ParseStyle(string? styleSpec)
    {
        if (string.IsNullOrWhiteSpace(styleSpec))
            return FontStyle.Regular;

        FontStyle result = FontStyle.Regular;
        foreach (string part in styleSpec.Split(new[] { ',', '|', '+' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (Enum.TryParse<FontStyle>(part.Trim(), ignoreCase: true, out var flag))
                result |= flag;
        }
        return result;
    }

    private static CompressionLevel ParseCompression(string? compSpec) =>
        Enum.TryParse<CompressionLevel>(compSpec?.Trim(), ignoreCase: true, out var level)
            ? level
            : CompressionLevel.Fastest;
}

/// <summary>
/// Configures optional rendering constraints such as maximum page count and limit-reached callbacks.
/// </summary>
public sealed record PdfRenderOptions(
    int? MaxPages = null,
    Action<PdfPageCanvas>? OnPageLimitPage = null);

/// <summary>
/// Encapsulates the generated PDF byte array together with page count, limit status, and render duration.
/// </summary>
public sealed record PdfRenderResult(
    byte[] PdfBytes,
    int PageCount,
    bool PageLimitReached,
    double ElapsedMs);