// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Text.Json.Serialization;

namespace KeenPdf.Templates;

/// <summary>Root JSON template describing a multi-page PDF document.</summary>
public sealed class PdfTemplate
{
    public string? DefaultFont { get; set; }
    public string? Compression { get; set; }
    public bool UseCache { get; set; } = true;
    public bool AutoPageBreak { get; set; } = true;
    public float MarginTop { get; set; } = 40f;
    public float MarginBottom { get; set; } = 52f;
    public PdfFooterTemplate? Footer { get; set; }
    public List<PdfPageTemplate> Pages { get; set; } = new();
}

/// <summary>Optional repeating page footer supporting {page} and {pages} placeholders.</summary>
public sealed class PdfFooterTemplate
{
    public string Text { get; set; } = "Page {page} of {pages}";
    public string? Font { get; set; }
    public float Size { get; set; } = 9.5f;
    public string? Style { get; set; } = "Italic";
    public string? Color { get; set; } = "#74748B";
    public string? BackgroundColor { get; set; }
}

/// <summary>Describes a single page and its ordered drawing elements.</summary>
public sealed class PdfPageTemplate
{
    public float Width { get; set; } = 595f;
    public float Height { get; set; } = 842f;
    public List<PdfElementTemplate> Elements { get; set; } = new();
}

/// <summary>Base class for all drawable template elements supporting flow and absolute positioning.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RectElementTemplate), "rect")]
[JsonDerivedType(typeof(LineElementTemplate), "line")]
[JsonDerivedType(typeof(TextElementTemplate), "text")]
[JsonDerivedType(typeof(RichTextElementTemplate), "richText")]
[JsonDerivedType(typeof(ParagraphElementTemplate), "paragraph")]
[JsonDerivedType(typeof(TableElementTemplate), "table")]
[JsonDerivedType(typeof(JpegElementTemplate), "jpeg")]
public abstract class PdfElementTemplate
{
    /// <summary>Optional X coordinate (defaults to 40 pt left margin when omitted).</summary>
    public float? X { get; set; }

    /// <summary>Optional Y coordinate (auto-flows below the previous element when omitted).</summary>
    public float? Y { get; set; }

    /// <summary>Extra top spacing in points before the element.</summary>
    public float MarginTop { get; set; }

    /// <summary>Extra bottom spacing in points after the element.</summary>
    public float MarginBottom { get; set; }

    /// <summary>When true, draws at explicit (X, Y) without advancing the flow cursor.</summary>
    public bool Absolute { get; set; }
}

/// <summary>Draws a filled or stroked vector rectangle.</summary>
public sealed class RectElementTemplate : PdfElementTemplate
{
    public float W { get; set; }
    public float H { get; set; }
    public bool Fill { get; set; } = true;
    public float LineWidth { get; set; } = 1f;
    public string? Color { get; set; }
}

/// <summary>Draws a straight vector line segment between two points.</summary>
public sealed class LineElementTemplate : PdfElementTemplate
{
    public float? X1 { get; set; }
    public float? Y1 { get; set; }
    public float X2 { get; set; } = 555f;
    public float? Y2 { get; set; }
    public float LineWidth { get; set; } = 1f;
    public string? Color { get; set; }
}

/// <summary>Draws a single line of styled text.</summary>
public sealed class TextElementTemplate : PdfElementTemplate
{
    public string Text { get; set; } = string.Empty;
    public string? Font { get; set; }
    public float Size { get; set; } = 12f;
    public string? Style { get; set; }
    public string? Color { get; set; }
}

/// <summary>Represents an inline styled segment inside a <see cref="RichTextElementTemplate"/>.</summary>
public sealed class RichTextRunTemplate
{
    public string Text { get; set; } = string.Empty;
    public string? Font { get; set; }
    public float Size { get; set; } = 12f;
    public string? Style { get; set; }
    public string? Color { get; set; }
    public string? BackgroundColor { get; set; }
}

/// <summary>Draws inline text runs with mixed fonts, sizes, styles, and highlight backgrounds.</summary>
public sealed class RichTextElementTemplate : PdfElementTemplate
{
    public List<RichTextRunTemplate> Runs { get; set; } = new();
}

/// <summary>Draws word-wrapped multi-line text with automatic page-break support.</summary>
public sealed class ParagraphElementTemplate : PdfElementTemplate
{
    public float MaxWidth { get; set; } = 515f;
    public string Text { get; set; } = string.Empty;
    public string? Font { get; set; }
    public float Size { get; set; } = 12f;
    public string? Style { get; set; }
    public float LineHeight { get; set; } = 1.3f;
    public string? Color { get; set; }
}

/// <summary>Draws an auto-sized data table with optional repeating header row.</summary>
public sealed class TableElementTemplate : PdfElementTemplate
{
    public float[] Widths { get; set; } = Array.Empty<float>();
    public List<string[]> Rows { get; set; } = new();
    public string? Font { get; set; }
    public float FontSize { get; set; } = 10f;
    public float CellPadding { get; set; } = 6f;
    public bool HasHeader { get; set; } = true;
}

/// <summary>Embeds a raw JPEG image directly from Base64 data or a local file path.</summary>
public sealed class JpegElementTemplate : PdfElementTemplate
{
    public float W { get; set; }
    public float H { get; set; }
    public string? Base64 { get; set; }
    public string? Path { get; set; }
}

[JsonSourceGenerationOptions(
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = System.Text.Json.JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(PdfTemplate))]
internal partial class PdfTemplateJsonContext : JsonSerializerContext;
