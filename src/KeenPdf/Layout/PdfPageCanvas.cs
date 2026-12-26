// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Globalization;
using System.Text;
using KeenPdf.Core;
using KeenPdf.Elements;
using KeenPdf.Fonts;

namespace KeenPdf.Layout;

/// <summary>
/// Represents a styled inline text segment within a rich text line.
/// </summary>
public readonly record struct TextRun(
    string Text,
    string? FontFamily = null,
    float FontSize = 12f,
    FontStyle Style = FontStyle.Regular,
    (byte R, byte G, byte B)? Color = null,
    (byte R, byte G, byte B)? BackgroundColor = null);

/// <summary>
/// Provides a top-down 2D drawing surface for a single PDF page.
/// </summary>
public sealed class PdfPageCanvas
{
    private readonly StringBuilder _contentStream = new();
    private readonly PdfDocument _document;
    private readonly List<(string ResourceName, JpegInfo Image)> _images = new();

    /// <summary>Page width in PDF points (1 pt = 1/72 inch).</summary>
    public float Width { get; }

    /// <summary>Page height in PDF points (1 pt = 1/72 inch).</summary>
    public float Height { get; }

    internal PdfPageCanvas(float width, float height, PdfDocument document)
    {
        Width = width;
        Height = height;
        _document = document;
    }

    internal string BuildContentStream() => _contentStream.ToString();
    internal IReadOnlyList<(string ResourceName, JpegInfo Image)> Images => _images;

    internal float MeasureText(string text, float fontSize, FontStyle style = FontStyle.Regular, string? fontFamily = null)
        => _document.ResolveFont(fontFamily, style).Font.MeasureTextWidth(text, fontSize);

    /// <summary>Sets the RGB fill color for text and filled shapes.</summary>
    public void SetFillColor(byte r, byte g, byte b)
    {
        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{r / 255f:F3} {g / 255f:F3} {b / 255f:F3} rg"));
    }

    /// <summary>Sets the RGB stroke color for lines and shape outlines.</summary>
    public void SetStrokeColor(byte r, byte g, byte b)
    {
        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{r / 255f:F3} {g / 255f:F3} {b / 255f:F3} RG"));
    }

    /// <summary>Draws a single line of text at the specified top-down coordinates.</summary>
    public void DrawText(string text, float x, float y, float fontSize = 12f, FontStyle style = FontStyle.Regular, string? fontFamily = null)
    {
        if (string.IsNullOrEmpty(text)) return;

        var (fontRes, font) = _document.ResolveFont(fontFamily, style);
        float pdfY = Height - y - fontSize;
        string hexText = PdfUnicodeFontEmbedder.EncodeTextAsHex(text, font);

        _contentStream.AppendLine("BT");
        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture, $"/{fontRes} {fontSize:F2} Tf"));
        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture, $"{x:F2} {pdfY:F2} Td"));
        _contentStream.AppendLine($"{hexText} Tj");
        _contentStream.AppendLine("ET");

        if (style.HasFlag(FontStyle.Underline))
        {
            float textWidth = font.MeasureTextWidth(text, fontSize);
            float underlineY = y + fontSize + (fontSize * 0.12f);
            float thickness = Math.Max(0.6f, fontSize * 0.06f);
            DrawLine(x, underlineY, x + textWidth, underlineY, thickness);
        }
    }

    /// <summary>
    /// Draws a sequence of inline text runs with mixed fonts, sizes, styles, and colors on a single baseline.
    /// Returns the final X coordinate after the last run.
    /// </summary>
        public float DrawRichText(IEnumerable<TextRun> runs, float x, float y)
    {
        float currentX = x;
        float maxFontSize = 0f;

        var runList = runs as IList<TextRun> ?? runs.ToList();
        foreach (var run in runList)
        {
            if (run.FontSize > maxFontSize)
                maxFontSize = run.FontSize;
        }

        foreach (var run in runList)
        {
            if (string.IsNullOrEmpty(run.Text)) continue;

            float baselineOffset = maxFontSize - run.FontSize;
            float runWidth = MeasureText(run.Text, run.FontSize, run.Style, run.FontFamily);

            if (run.BackgroundColor is var (bgR, bgG, bgB))
            {
                SetFillColor(bgR, bgG, bgB);
                DrawRect(currentX, y + baselineOffset - (run.FontSize * 0.12f), runWidth, run.FontSize * 1.25f, fill: true);
            }

            if (run.Color is var (r, g, b))
            {
                SetFillColor(r, g, b);
                SetStrokeColor(r, g, b);
            }

            DrawText(run.Text, currentX, y + baselineOffset, run.FontSize, run.Style, run.FontFamily);
            currentX += runWidth;
        }

        return currentX;
    }

        /// <summary>
    /// Draws word-wrapped text constrained to maxWidth, automatically breaking onto new pages when onPageBreak is provided.
    /// Returns the final canvas and the next Y coordinate.
    /// </summary>
    public (PdfPageCanvas Canvas, float NextY) DrawParagraphFlow(
        string text,
        float x,
        float y,
        float maxWidth,
        float fontSize = 12f,
        FontStyle style = FontStyle.Regular,
        float lineHeightMultiplier = 1.3f,
        string? fontFamily = null,
        float bottomLimitY = float.MaxValue,
        float nextPageStartY = 40f,
        Func<PdfPageCanvas>? onPageBreak = null,
        (byte R, byte G, byte B)? color = null)
    {
        PdfPageCanvas activeCanvas = this;
        if (string.IsNullOrEmpty(text))
            return (activeCanvas, y);

        var (_, font) = _document.ResolveFont(fontFamily, style);
        float currentY = y;
        float lineHeight = fontSize * lineHeightMultiplier;
        string[] paragraphs = text.Replace("\r\n", "\n").Split('\n');

        void ApplyActiveColor()
        {
            if (color is var (r, g, b))
            {
                activeCanvas.SetFillColor(r, g, b);
                activeCanvas.SetStrokeColor(r, g, b);
            }
        }

        void EnsureLineFits()
        {
            if (onPageBreak != null && currentY + lineHeight > bottomLimitY)
            {
                activeCanvas = onPageBreak();
                currentY = nextPageStartY;
                ApplyActiveColor();
            }
        }

        ApplyActiveColor();

        foreach (string paragraph in paragraphs)
        {
            if (string.IsNullOrWhiteSpace(paragraph))
            {
                currentY += lineHeight;
                continue;
            }

            string[] words = paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var currentLine = new StringBuilder();

            foreach (string word in words)
            {
                string candidate = currentLine.Length == 0 ? word : $"{currentLine} {word}";
                if (font.MeasureTextWidth(candidate, fontSize) <= maxWidth)
                {
                    currentLine.Clear();
                    currentLine.Append(candidate);
                }
                else
                {
                    if (currentLine.Length > 0)
                    {
                        EnsureLineFits();
                        activeCanvas.DrawText(currentLine.ToString(), x, currentY, fontSize, style, fontFamily);
                        currentY += lineHeight;
                    }
                    currentLine.Clear();
                    currentLine.Append(word);
                }
            }

            if (currentLine.Length > 0)
            {
                EnsureLineFits();
                activeCanvas.DrawText(currentLine.ToString(), x, currentY, fontSize, style, fontFamily);
                currentY += lineHeight;
            }
        }

        return (activeCanvas, currentY);
    }

    /// <summary>
    /// Draws word-wrapped text constrained to maxWidth on the current page and returns the next Y coordinate.
    /// </summary>
    public float DrawParagraph(
        string text,
        float x,
        float y,
        float maxWidth,
        float fontSize = 12f,
        FontStyle style = FontStyle.Regular,
        float lineHeightMultiplier = 1.3f,
        string? fontFamily = null)
        => DrawParagraphFlow(text, x, y, maxWidth, fontSize, style, lineHeightMultiplier, fontFamily).NextY;

    /// <summary>Draws a straight line between two points.</summary>
    public void DrawLine(float x1, float y1, float x2, float y2, float lineWidth = 1f)
    {
        float pdfY1 = Height - y1;
        float pdfY2 = Height - y2;

        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{lineWidth:F2} w {x1:F2} {pdfY1:F2} m {x2:F2} {pdfY2:F2} l S"));
    }

    /// <summary>Draws a filled or outlined rectangle.</summary>
    public void DrawRect(float x, float y, float width, float height, bool fill = false, float lineWidth = 1f)
    {
        float pdfY = Height - y - height;
        string op = fill ? "f" : "S";

        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{lineWidth:F2} w {x:F2} {pdfY:F2} {width:F2} {height:F2} re {op}"));
    }

    /// <summary>Embeds a raw JPEG image directly into the page without re-encoding.</summary>
    public void DrawJpeg(ReadOnlySpan<byte> jpegBytes, float x, float y, float width, float height)
    {
        var info = PdfImageParser.ParseJpeg(jpegBytes);
        string resourceName = $"Im{_images.Count + 1}";
        _images.Add((resourceName, info));

        float pdfY = Height - y - height;

        _contentStream.AppendLine("q");
        _contentStream.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{width:F2} 0 0 {height:F2} {x:F2} {pdfY:F2} cm"));
        _contentStream.AppendLine($"/{resourceName} Do");
        _contentStream.AppendLine("Q");
    }
}
