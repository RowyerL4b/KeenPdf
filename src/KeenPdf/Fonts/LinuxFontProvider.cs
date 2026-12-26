// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace KeenPdf.Fonts;

/// <summary>Loads native TrueType fonts and glyph metrics on Linux using Fontconfig and FreeType.</summary>
[SupportedOSPlatform("linux")]
public sealed partial class LinuxFontProvider : ISystemFontProvider
{
    [LibraryImport("libfontconfig.so.1", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint FcNameParse(string name);

    [LibraryImport("libfontconfig.so.1")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool FcConfigSubstitute(nint config, nint pattern, int kind);

    [LibraryImport("libfontconfig.so.1")]
    private static partial void FcDefaultSubstitute(nint pattern);

    [LibraryImport("libfontconfig.so.1")]
    private static partial nint FcFontMatch(nint config, nint pattern, out int result);

    [LibraryImport("libfontconfig.so.1", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int FcPatternGetString(nint pattern, string objectName, int index, out nint value);

    [LibraryImport("libfontconfig.so.1")]
    private static partial void FcPatternDestroy(nint pattern);

    [LibraryImport("libfreetype.so.6")]
    private static partial int FT_Init_FreeType(out nint library);

    [LibraryImport("libfreetype.so.6")]
    private static partial int FT_Done_FreeType(nint library);

    [LibraryImport("libfreetype.so.6", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int FT_New_Face(nint library, string filePathName, nint faceIndex, out nint face);

    [LibraryImport("libfreetype.so.6")]
    private static partial int FT_Done_Face(nint face);

    [LibraryImport("libfreetype.so.6")]
    private static partial uint FT_Get_Char_Index(nint face, uint charCode);

    [LibraryImport("libfreetype.so.6")]
    private static partial int FT_Load_Glyph(nint face, uint glyphIndex, int loadFlags);

    public FontData LoadDefaultFont(bool bold = false, bool italic = false)
        => LoadSystemFont("Liberation Sans", bold, italic);

    public unsafe FontData LoadSystemFont(string fontFamilyName, bool bold = false, bool italic = false)
    {
        string query = fontFamilyName + (bold ? ":bold" : "") + (italic ? ":italic" : "");
        nint pattern = FcNameParse(query);
        FcConfigSubstitute(0, pattern, 0);
        FcDefaultSubstitute(pattern);

        nint matched = FcFontMatch(0, pattern, out _);
        FcPatternDestroy(pattern);

        if (matched == 0 || FcPatternGetString(matched, "file", 0, out nint filePtr) != 0)
        {
            if (matched != 0) FcPatternDestroy(matched);
            throw new FileNotFoundException($"Font '{fontFamilyName}' was not found via fontconfig.");
        }

        string fontPath = Marshal.PtrToStringUTF8(filePtr)
            ?? throw new InvalidOperationException("Failed to read font file path from fontconfig.");
        FcPatternDestroy(matched);

        byte[] ttfBytes = File.ReadAllBytes(fontPath);

        if (FT_Init_FreeType(out nint ftLib) != 0)
            throw new InvalidOperationException("Failed to initialize FreeType library.");

        try
        {
            if (FT_New_Face(ftLib, fontPath, 0, out nint face) != 0)
                throw new InvalidOperationException($"FreeType failed to open '{fontPath}'.");

            try
            {
                // FT_FaceRec field offsets on x64 Linux: units_per_EM (+136), ascender (+138), descender (+140), glyph (+152)
                ushort unitsPerEm = *(ushort*)((byte*)face + 136);
                short ascent = *(short*)((byte*)face + 138);
                short descent = *(short*)((byte*)face + 140);

                string charset = SystemFontProviderFactory.BaseCharset;
                var glyphIds = new Dictionary<char, ushort>(charset.Length);
                var advanceWidths = new Dictionary<ushort, int>(charset.Length);

                // FT_LOAD_NO_SCALE (1 << 0 = 1) returns advance width directly in font units (unitsPerEm)
                const int ftLoadNoScale = 1;

                foreach (char ch in charset)
                {
                    ushort glyphId = (ushort)FT_Get_Char_Index(face, ch);
                    glyphIds[ch] = glyphId;

                    if (!advanceWidths.ContainsKey(glyphId) && FT_Load_Glyph(face, glyphId, ftLoadNoScale) == 0)
                    {
                        nint glyphSlot = *(nint*)((byte*)face + 152);
                        // In FT_GlyphSlotRec on x64, linearHoriAdvance (long) is located at offset +80
                        long advance = *(long*)((byte*)glyphSlot + 80);
                        advanceWidths[glyphId] = (int)advance;
                    }
                }

                advanceWidths.TryAdd(0, unitsPerEm / 2);
                return new FontData(fontFamilyName, ttfBytes, glyphIds, advanceWidths, unitsPerEm, ascent, descent);
            }
            finally
            {
                FT_Done_Face(face);
            }
        }
        finally
        {
            FT_Done_FreeType(ftLib);
        }
    }
}
