// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

namespace KeenPdf.Fonts;

/// <summary>
/// Specifies font weight, slant, and decoration flags.
/// </summary>
[Flags]
public enum FontStyle
{
    Regular = 0,
    Bold = 1,
    Italic = 2,
    Underline = 4
}

/// <summary>
/// Holds raw TrueType font bytes and glyph metrics for PDF embedding.
/// </summary>
public sealed record FontData(
    string FontName,
    byte[] RawTtfBytes,
    Dictionary<char, ushort> GlyphIds,
    Dictionary<ushort, int> AdvanceWidths,
    int UnitsPerEm,
    int Ascent,
    int Descent)
{
    /// <summary>Calculates the rendered width of a string in PDF points.</summary>
    public float MeasureTextWidth(string text, float fontSize)
    {
        if (string.IsNullOrEmpty(text)) return 0f;

        long totalUnits = 0;
        foreach (char ch in text)
        {
            if (GlyphIds.TryGetValue(ch, out ushort glyphId) &&
                AdvanceWidths.TryGetValue(glyphId, out int width))
            {
                totalUnits += width;
            }
            else if (AdvanceWidths.TryGetValue(0, out int missingWidth))
            {
                totalUnits += missingWidth;
            }
        }

        return (float)totalUnits / UnitsPerEm * fontSize;
    }
}

/// <summary>
/// Resolves and loads native TrueType fonts from the host operating system.
/// </summary>
public interface ISystemFontProvider
{
    FontData LoadDefaultFont(bool bold = false, bool italic = false);
    FontData LoadSystemFont(string fontFamilyName, bool bold = false, bool italic = false);
}

/// <summary>
/// Creates the platform-specific <see cref="ISystemFontProvider"/> instance.
/// </summary>
public static class SystemFontProviderFactory
{
    internal static readonly string BaseCharset = BuildBaseCharset();

    private static string BuildBaseCharset()
    {
        var sb = new System.Text.StringBuilder(512);

        // Printable ASCII (0x0020..0x007E)
        for (char c = '\u0020'; c <= '\u007E'; c++)
            sb.Append(c);

        // Latin-1 Supplement & Latin Extended-A (all Western, Central, Northern & Eastern European languages: 0x00A0..0x017F)
        for (char c = '\u00A0'; c <= '\u017F'; c++)
            sb.Append(c);

        // Cyrillic (Russian, Ukrainian, Belarusian, Bulgarian, Serbian, etc.)
        sb.Append("АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ");
        sb.Append("абвгдеёжзийклмнопрстуфхцчшщъыьэюя");
        sb.Append("ЄІЇҐєіїґЎўЂЈЉЊЋЏђјљњћџ");

        // Common punctuation, currencies, arrows & symbols
        sb.Append("№«»„“”’‘—–•·…₽$€£¥©®™°±×÷≠≤≥→←↑↓✓✔✗★");

        return sb.ToString();
    }

   /// <summary>Instantiates the native <see cref="ISystemFontProvider"/> for the current operating system.</summary>
    public static ISystemFontProvider Create()
    {
        if (OperatingSystem.IsWindows()) return new WindowsFontProvider();
        if (OperatingSystem.IsLinux()) return new LinuxFontProvider();
        throw new PlatformNotSupportedException("Only Windows and Linux are supported.");
    }
}

