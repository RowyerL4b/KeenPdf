// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Buffers.Binary;
using System.Globalization;
using System.Text;
using KeenPdf.Fonts;

namespace KeenPdf.Core;

internal sealed class PdfUnicodeFontEmbedder(PdfObjectWriter writer)
{
    public int EmbedFont(FontData font)
    {
        const string L = "<" + "<";
        const string R = ">" + ">";

        int fontFileStreamId = writer.WriteStreamObject(
            $"/Length1 {font.RawTtfBytes.Length}",
            font.RawTtfBytes,
            compress: true);

        double scale = 1000.0 / font.UnitsPerEm;
        int pdfAscent = (int)Math.Round(font.Ascent * scale);
        int pdfDescent = (int)Math.Round(font.Descent * scale);
        int defaultWidth = (int)Math.Round(font.AdvanceWidths.GetValueOrDefault((ushort)0, font.UnitsPerEm / 2) * scale);

        string cleanName = font.FontName.Replace(" ", string.Empty);
        string subsetFontName = $"KeenPdf+{cleanName}";

        string descriptorDict = string.Create(CultureInfo.InvariantCulture,
            $"{L} /Type /FontDescriptor /FontName /{subsetFontName} /Flags 4 " +
            $"/FontBBox [-500 {pdfDescent} 1500 {pdfAscent}] /ItalicAngle 0 " +
            $"/Ascent {pdfAscent} /Descent {pdfDescent} /CapHeight {pdfAscent} " +
            $"/StemV 80 /FontFile2 {fontFileStreamId} 0 R {R}");
        int descriptorId = writer.WriteObject(descriptorDict);

        var widthsBuilder = new StringBuilder("[ ");
        foreach (var (glyphId, rawWidth) in font.AdvanceWidths.OrderBy(kv => kv.Key))
        {
            int scaledWidth = (int)Math.Round(rawWidth * scale);
            widthsBuilder.Append(CultureInfo.InvariantCulture, $"{glyphId} [{scaledWidth}] ");
        }
        widthsBuilder.Append(']');

        ushort maxGlyphId = font.GlyphIds.Count > 0 ? font.GlyphIds.Values.Max() : (ushort)0;
        int totalGids = maxGlyphId + 1;
        byte[] cidToGidBytes = new byte[totalGids * 2];
        for (int gid = 0; gid != totalGids; gid++)
        {
            BinaryPrimitives.WriteUInt16BigEndian(cidToGidBytes.AsSpan(gid * 2, 2), (ushort)gid);
        }
        int cidToGidMapId = writer.WriteStreamObject(string.Empty, cidToGidBytes, compress: true);

        string cidFontDict =
            $"{L} /Type /Font /Subtype /CIDFontType2 /BaseFont /{subsetFontName} " +
            $"/CIDSystemInfo {L} /Registry (Adobe) /Ordering (Identity) /Supplement 0 {R} " +
            $"/FontDescriptor {descriptorId} 0 R /DW {defaultWidth} /W {widthsBuilder} " +
            $"/CIDToGIDMap {cidToGidMapId} 0 R {R}";
        int cidFontId = writer.WriteObject(cidFontDict);

        string cmapContent = BuildToUnicodeCMap(font.GlyphIds);
        byte[] cmapBytes = Encoding.ASCII.GetBytes(cmapContent);
        int toUnicodeId = writer.WriteStreamObject(string.Empty, cmapBytes, compress: true);

        string type0Dict =
            $"{L} /Type /Font /Subtype /Type0 /BaseFont /{subsetFontName} " +
            $"/Encoding /Identity-H /DescendantFonts [{cidFontId} 0 R] " +
            $"/ToUnicode {toUnicodeId} 0 R {R}";

        return writer.WriteObject(type0Dict);
    }

    public static string EncodeTextAsHex(string text, FontData font)
    {
        if (string.IsNullOrEmpty(text))
            return "<" + ">";

        var sb = new StringBuilder(text.Length * 4 + 2);
        sb.Append('<');

        foreach (char ch in text)
        {
            ushort glyphId = font.GlyphIds.GetValueOrDefault(ch, (ushort)0);
            sb.Append(glyphId.ToString("X4", CultureInfo.InvariantCulture));
        }

        sb.Append('>');
        return sb.ToString();
    }

    private static string BuildToUnicodeCMap(Dictionary<char, ushort> glyphIds)
    {
        var uniqueMappings = glyphIds
            .Where(kv => kv.Key != '\0' && kv.Value != 0)
            .GroupBy(kv => kv.Value)
            .Select(g => (GlyphId: g.Key, Unicode: (ushort)g.First().Key))
            .OrderBy(x => x.GlyphId)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("/CIDInit /ProcSet findresource begin");
        sb.AppendLine("12 dict begin");
        sb.AppendLine("begincmap");
        sb.AppendLine("/CIDSystemInfo <" + "< /Registry (Adobe) /Ordering (UCS) /Supplement 0 >" + "> def");
        sb.AppendLine("/CMapName /Adobe-Identity-UCS def");
        sb.AppendLine("/CMapType 2 def");
        sb.AppendLine("1 begincodespacerange");
        sb.AppendLine("<" + "0000> <" + "FFFF>");
        sb.AppendLine("endcodespacerange");

        const int chunkSize = 100;
        for (int i = 0; i < uniqueMappings.Count; i += chunkSize)
        {
            int count = Math.Min(chunkSize, uniqueMappings.Count - i);
            sb.AppendLine(CultureInfo.InvariantCulture, $"{count} beginbfchar");

            for (int j = 0; j < count; j++)
            {
                var (glyphId, unicode) = uniqueMappings[i + j];
                sb.AppendLine(CultureInfo.InvariantCulture, $"<{glyphId:X4}> <{unicode:X4}>");
            }

            sb.AppendLine("endbfchar");
        }

        sb.AppendLine("endcmap");
        sb.AppendLine("CMapName currentdict /CMap defineresource pop");
        sb.AppendLine("end");
        sb.AppendLine("end");

        return sb.ToString();
    }
}
