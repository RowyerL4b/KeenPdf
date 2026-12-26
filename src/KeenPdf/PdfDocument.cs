// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Collections.Concurrent;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using KeenPdf.Core;
using KeenPdf.Fonts;
using KeenPdf.Layout;

namespace KeenPdf;

/// <summary>
/// Represents a PDF 1.4 document with zero external dependencies and full NativeAOT support.
/// </summary>
public sealed class PdfDocument : IDisposable
{
    private static readonly ConcurrentDictionary<(string Family, FontStyle Style), FontData> FontCache = new();

    private readonly List<PdfPageCanvas> _pages = new();
    private readonly Dictionary<(string Family, FontStyle Style), (string ResourceName, FontData Font)> _registeredFonts = new();
    private readonly ISystemFontProvider _fontProvider;
    private readonly string? _defaultFontFamily;
    private readonly bool _useFontCache;

    /// <summary>Optional maximum number of content pages allowed in the document.</summary>
    public int? MaxPages { get; set; }

    /// <summary>True if at least one AddPage call exceeded MaxPages.</summary>
    public bool PageLimitReached { get; private set; }

    /// <summary>Total number of pages currently in the final document.</summary>
    public int PageCount => _pages.Count;

    /// <summary>
    /// Optional callback invoked once when MaxPages is exceeded to populate a final notice page.
    /// If null, no extra page is appended when the limit is reached.
    /// </summary>
    public Action<PdfPageCanvas>? OnPageLimitPage { get; set; }

    /// <summary>
    /// Initializes a new PDF document with an optional default system font family.
    /// </summary>
    public PdfDocument(string? defaultFontFamily = null, bool useFontCache = true)
    {
        _fontProvider = SystemFontProviderFactory.Create();
        _defaultFontFamily = string.IsNullOrWhiteSpace(defaultFontFamily) ? null : defaultFontFamily.Trim();
        _useFontCache = useFontCache;

        // Pre-register the default regular font as /F1
        ResolveFont(null, FontStyle.Regular);
    }

    /// <summary>
    /// Clears cached system font metrics and raw TrueType buffers.
    /// </summary>
    public static void ClearFontCache(string? fontFamilyName = null)
    {
        if (string.IsNullOrWhiteSpace(fontFamilyName))
        {
            FontCache.Clear();
            return;
        }

        string target = fontFamilyName.Trim();
        foreach (var key in FontCache.Keys)
        {
            if (key.Family.Equals(target, StringComparison.OrdinalIgnoreCase))
                FontCache.TryRemove(key, out _);
        }
    }

    internal (string ResourceName, FontData Font) ResolveFont(string? fontFamily, FontStyle style)
    {
        FontStyle baseStyle = style & (FontStyle.Bold | FontStyle.Italic);
        string effectiveFamily = string.IsNullOrWhiteSpace(fontFamily)
            ? (_defaultFontFamily ?? "__DEFAULT__")
            : fontFamily.Trim();

        var key = (effectiveFamily, baseStyle);
        if (_registeredFonts.TryGetValue(key, out var existing))
            return existing;

        bool isBold = baseStyle.HasFlag(FontStyle.Bold);
        bool isItalic = baseStyle.HasFlag(FontStyle.Italic);

        FontData fontData;
        if (_useFontCache && FontCache.TryGetValue(key, out var cached))
        {
            fontData = cached;
        }
        else
        {
            fontData = effectiveFamily == "__DEFAULT__"
                ? _fontProvider.LoadDefaultFont(isBold, isItalic)
                : _fontProvider.LoadSystemFont(effectiveFamily, isBold, isItalic);

            if (_useFontCache)
                FontCache[key] = fontData;
        }

        string resourceName = $"F{_registeredFonts.Count + 1}";
        var entry = (resourceName, fontData);
        _registeredFonts[key] = entry;
        return entry;
    }

    /// <summary>
    /// Adds a new page to the document (defaults to A4: 595 x 842 pt).
    /// </summary>
    public PdfPageCanvas AddPage(float width = 595f, float height = 842f)
    {
        if (MaxPages is > 0 && _pages.Count >= MaxPages.Value)
        {
            if (!PageLimitReached)
            {
                PageLimitReached = true;
                if (OnPageLimitPage != null)
                {
                    var stubPage = new PdfPageCanvas(width, height, this);
                    _pages.Add(stubPage);
                    OnPageLimitPage(stubPage);
                }
            }

            // Return a detached sink canvas so remaining layout operations complete safely without adding pages
            return new PdfPageCanvas(width, height, this);
        }

        var page = new PdfPageCanvas(width, height, this);
        _pages.Add(page);
        return page;
    }

    /// <summary>
    /// Saves the generated PDF document to a file on disk.
    /// </summary>
    public void Save(string filePath, CompressionLevel compressionLevel = CompressionLevel.Fastest)
    {
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        Save(fs, compressionLevel);
    }

    /// <summary>
    /// Writes the generated PDF document into the specified output stream.
    /// </summary>
    public void Save(Stream stream, CompressionLevel compressionLevel = CompressionLevel.Fastest)
    {
        if (_pages.Count == 0)
            AddPage();

        const string L = "<" + "<";
        const string R = ">" + ">";

        var writer = new PdfObjectWriter(stream, compressionLevel);
        var fontEmbedder = new PdfUnicodeFontEmbedder(writer);

        var fontResourceEntries = new StringBuilder();
        foreach (var (_, (resName, fontData)) in _registeredFonts)
        {
            int fontObjId = fontEmbedder.EmbedFont(fontData);
            fontResourceEntries.Append(CultureInfo.InvariantCulture, $"/{resName} {fontObjId} 0 R ");
        }

        int pagesRootId = writer.ReserveObjectId();
        var pageObjectIds = new List<int>(_pages.Count);

        foreach (var page in _pages)
        {
            var xObjectEntries = new StringBuilder();
            if (page.Images.Count > 0)
            {
                xObjectEntries.Append($"/XObject {L} ");
                foreach (var (resourceName, img) in page.Images)
                {
                    string colorSpace = img.ColorComponents switch
                    {
                        1 => "/DeviceGray",
                        4 => "/DeviceCMYK",
                        _ => "/DeviceRGB"
                    };

                    string imgDict =
                        $"/Type /XObject /Subtype /Image /Width {img.Width} /Height {img.Height} " +
                        $"/ColorSpace {colorSpace} /BitsPerComponent 8 /Filter /DCTDecode";

                    int imgId = writer.WriteStreamObject(imgDict, img.RawBytes, compress: false);
                    xObjectEntries.Append(CultureInfo.InvariantCulture, $"/{resourceName} {imgId} 0 R ");
                }
                xObjectEntries.Append($"{R} ");
            }

            byte[] contentBytes = Encoding.ASCII.GetBytes(page.BuildContentStream());
            int contentStreamId = writer.WriteStreamObject(string.Empty, contentBytes, compress: true);

            string pageDict = string.Create(CultureInfo.InvariantCulture,
                $"{L} /Type /Page /Parent {pagesRootId} 0 R " +
                $"/MediaBox [0 0 {page.Width:F2} {page.Height:F2}] " +
                $"/Resources {L} /Font {L} {fontResourceEntries}{R} {xObjectEntries}{R} " +
                $"/Contents {contentStreamId} 0 R {R}");

            int pageId = writer.WriteObject(pageDict);
            pageObjectIds.Add(pageId);
        }

        string kidsArray = "[" + string.Join(" ", pageObjectIds.Select(id => $"{id} 0 R")) + "]";
        writer.WriteObject($"{L} /Type /Pages /Kids {kidsArray} /Count {pageObjectIds.Count} {R}", pagesRootId);

        int catalogId = writer.WriteObject($"{L} /Type /Catalog /Pages {pagesRootId} 0 R {R}");
        writer.WriteXrefAndTrailer(catalogId);
    }

    /// <summary>
    /// Releases page buffers held by this document instance.
    /// </summary>
    public void Dispose() => _pages.Clear();
}
