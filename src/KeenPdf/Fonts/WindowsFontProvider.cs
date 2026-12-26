// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace KeenPdf.Fonts;

/// <summary>Loads native TrueType fonts and glyph metrics on Windows using GDI32 (<c>gdi32.dll</c>).</summary>
[SupportedOSPlatform("windows")]
public sealed partial class WindowsFontProvider : ISystemFontProvider
{
    [StructLayout(LayoutKind.Sequential)]
    private struct AbcWidth
    {
        public int A;
        public uint B;
        public int C;
    }

    [LibraryImport("gdi32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint CreateFontW(
        int nHeight, int nWidth, int esc, int ori, int weight,
        uint italic, uint underline, uint strike, uint charSet,
        uint outPrec, uint clipPrec, uint quality, uint pitchAndFam, string faceName);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateCompatibleDC(nint hdc);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteDC(nint hdc);

    [LibraryImport("gdi32.dll")]
    private static partial nint SelectObject(nint hdc, nint hgdiobj);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(nint hObject);

    [LibraryImport("gdi32.dll")]
    private static partial uint GetFontData(nint hdc, uint dwTable, uint dwOffset, [Out] byte[]? lpvBuffer, uint cbData);

    [LibraryImport("gdi32.dll")]
    private static unsafe partial uint GetGlyphIndicesW(nint hdc, char* lpstr, int c, ushort* pgi, uint fl);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCharABCWidthsW(nint hdc, uint uFirstChar, uint uLastChar, [Out] AbcWidth[] lpabc);

    [LibraryImport("gdi32.dll")]
    private static partial uint GetOutlineTextMetricsW(nint hdc, uint cbData, nint lpPotm);

    public FontData LoadDefaultFont(bool bold = false, bool italic = false)
        => LoadSystemFont("Arial", bold, italic);

    public unsafe FontData LoadSystemFont(string fontFamilyName, bool bold = false, bool italic = false)
    {
        nint hdc = CreateCompatibleDC(0);
        if (hdc == 0)
            throw new InvalidOperationException("Failed to create GDI device context.");

        const int emSize = 2048;
        int weight = bold ? 700 : 400;
        uint italicFlag = italic ? 1u : 0u;
        nint hFont = CreateFontW(-emSize, 0, 0, 0, weight, italicFlag, 0, 0, 1, 0, 0, 0, 0, fontFamilyName);
        if (hFont == 0)
        {
            DeleteDC(hdc);
            throw new InvalidOperationException($"Failed to load system font '{fontFamilyName}'.");
        }

        nint oldFont = SelectObject(hdc, hFont);
        try
        {
            // 1. Read raw .ttf file bytes from Windows GDI memory
            uint fontDataSize = GetFontData(hdc, 0, 0, null, 0);
            if (fontDataSize == 0 || fontDataSize == uint.MaxValue)
                throw new InvalidOperationException($"Font '{fontFamilyName}' is not a valid TrueType font.");

            byte[] ttfBytes = new byte[fontDataSize];
            GetFontData(hdc, 0, 0, ttfBytes, fontDataSize);

            // 2. Read font metrics (Ascent / Descent)
            /*int ascent = 1854;
            int descent = -434;
            uint otmSize = GetOutlineTextMetricsW(hdc, 0, 0);
            if (otmSize > 0)
            {
                byte* otmBuffer = stackalloc byte[(int)otmSize];
                if (GetOutlineTextMetricsW(hdc, otmSize, (nint)otmBuffer) > 0)
                {
                    ascent = *(int*)(otmBuffer + 64);
                    descent = *(int*)(otmBuffer + 68);
                }
            }*/

// 2. Font metrics (standard defaults for emSize = 2048)
            int ascent = 1854;
            int descent = -434;

            // 3. Retrieve glyph indices directly via UTF-16 pointer (char*)
            string charset = SystemFontProviderFactory.BaseCharset;
            ushort[] glyphIndices = new ushort[charset.Length];

            fixed (char* pChars = charset)
            fixed (ushort* pGlyphs = glyphIndices)
            {
                GetGlyphIndicesW(hdc, pChars, charset.Length, pGlyphs, 0x0001);
            }

            var glyphIds = new Dictionary<char, ushort>(charset.Length);
            var advanceWidths = new Dictionary<ushort, int>(charset.Length);
            var abcBuffer = new AbcWidth[1];

            for (int i = 0; i < charset.Length; i++)
            {
                char ch = charset[i];
                ushort glyphId = glyphIndices[i];
                glyphIds[ch] = glyphId;

                if (!advanceWidths.ContainsKey(glyphId) && GetCharABCWidthsW(hdc, ch, ch, abcBuffer))
                {
                    int totalWidth = abcBuffer[0].A + (int)abcBuffer[0].B + abcBuffer[0].C;
                    advanceWidths[glyphId] = totalWidth;
                }
            }

            advanceWidths.TryAdd(0, emSize / 2);

            return new FontData(fontFamilyName, ttfBytes, glyphIds, advanceWidths, emSize, ascent, descent);
        }
        finally
        {
            SelectObject(hdc, oldFont);
            DeleteObject(hFont);
            DeleteDC(hdc);
        }
    }
}
