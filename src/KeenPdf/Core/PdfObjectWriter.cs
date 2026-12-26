// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace KeenPdf.Core;

internal sealed class PdfObjectWriter
{
    private readonly Stream _stream;
    private readonly CompressionLevel _compressionLevel;
    private readonly List<long> _offsets = new() { 0 };
    private long _position;

    public PdfObjectWriter(Stream outputStream, CompressionLevel compressionLevel = CompressionLevel.Fastest)
    {
        _stream = outputStream;
        _compressionLevel = compressionLevel;
        WriteAscii("%PDF-1.4\n");
        WriteBytes(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A });
    }

    public int ReserveObjectId()
    {
        int id = _offsets.Count;
        _offsets.Add(-1);
        return id;
    }

    public int WriteObject(string content, int? reservedId = null)
    {
        int id = reservedId ?? ReserveObjectId();
        _offsets[id] = _position;

        WriteAscii($"{id} 0 obj\n");
        WriteAscii(content);
        if (!content.EndsWith('\n'))
            WriteAscii("\n");
        WriteAscii("endobj\n");

        return id;
    }

    public int WriteStreamObject(string dictionaryEntries, ReadOnlySpan<byte> data, bool compress = true, int? reservedId = null)
    {
        const string L = "<" + "<";
        const string R = ">" + ">";

        int id = reservedId ?? ReserveObjectId();
        _offsets[id] = _position;

        byte[] payload;
        string filterEntry;

        if (compress)
        {
            using var ms = new MemoryStream();
            using (var zlib = new ZLibStream(ms, _compressionLevel, leaveOpen: true))
            {
                zlib.Write(data);
            }
            payload = ms.ToArray();
            filterEntry = "/Filter /FlateDecode ";
        }
        else
        {
            payload = data.ToArray();
            filterEntry = string.Empty;
        }

        WriteAscii($"{id} 0 obj\n");
        WriteAscii($"{L} {dictionaryEntries} {filterEntry}/Length {payload.Length} {R}\n");
        WriteAscii("stream\n");
        WriteBytes(payload);
        WriteAscii("\nendstream\nendobj\n");

        return id;
    }

    public void WriteXrefAndTrailer(int rootObjectId)
    {
        const string L = "<" + "<";
        const string R = ">" + ">";

        long xrefStartOffset = _position;
        int totalObjects = _offsets.Count;

        WriteAscii($"xref\n0 {totalObjects}\n");
        WriteAscii("0000000000 65535 f \n");

        for (int i = 1; i < totalObjects; i++)
        {
            long offset = _offsets[i];
            if (offset < 0)
                throw new InvalidOperationException($"PDF object #{i} was reserved but never written.");

            string entry = string.Create(CultureInfo.InvariantCulture, $"{offset:D10} 00000 n \n");
            WriteAscii(entry);
        }

        WriteAscii("trailer\n");
        WriteAscii($"{L} /Size {totalObjects} /Root {rootObjectId} 0 R {R}\n");
        WriteAscii("startxref\n");
        WriteAscii($"{xrefStartOffset}\n");
        WriteAscii("%%EOF\n");
    }

    private void WriteAscii(string text) => WriteBytes(Encoding.ASCII.GetBytes(text));

    private void WriteBytes(ReadOnlySpan<byte> bytes)
    {
        _stream.Write(bytes);
        _position += bytes.Length;
    }
}
