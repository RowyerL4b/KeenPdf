// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Buffers.Binary;

namespace KeenPdf.Elements;

/// <summary>Holds parsed dimensions, color component count, and raw bytes of a JPEG image.</summary>
public readonly record struct JpegInfo(int Width, int Height, int ColorComponents, byte[] RawBytes);

internal static class PdfImageParser
{
    public static JpegInfo ParseJpeg(ReadOnlySpan<byte> jpegBytes)
    {
        if (jpegBytes.Length < 4 || jpegBytes[0] != 0xFF || jpegBytes[1] != 0xD8)
            throw new InvalidDataException("Input data is not a valid JPEG file.");

        int offset = 2;
        while (offset + 4 <= jpegBytes.Length)
        {
            if (jpegBytes[offset] != 0xFF)
                throw new InvalidDataException("Invalid JPEG marker structure.");

            // Skip 0xFF padding bytes
            while (offset < jpegBytes.Length && jpegBytes[offset] == 0xFF)
                offset++;

            if (offset >= jpegBytes.Length)
                break;

            byte marker = jpegBytes[offset++];

            // Standalone markers without length payload (SOI, EOI, RST0..RST7)
            if (marker is 0xD8 or 0xD9 or (>= 0xD0 and <= 0xD7))
                continue;

            if (offset + 2 > jpegBytes.Length)
                break;

            ushort segmentLength = BinaryPrimitives.ReadUInt16BigEndian(jpegBytes.Slice(offset, 2));
            if (segmentLength < 2 || offset + segmentLength > jpegBytes.Length)
                throw new InvalidDataException("Invalid JPEG segment length.");

            // Start of Frame (SOF0 = 0xC0 Baseline, SOF1 = 0xC1, SOF2 = 0xC2 Progressive)
            if (marker is 0xC0 or 0xC1 or 0xC2)
            {
                if (segmentLength < 8)
                    throw new InvalidDataException("Truncated JPEG Start of Frame (SOF) segment.");

                int height = BinaryPrimitives.ReadUInt16BigEndian(jpegBytes.Slice(offset + 3, 2));
                int width = BinaryPrimitives.ReadUInt16BigEndian(jpegBytes.Slice(offset + 5, 2));
                int components = jpegBytes[offset + 7];

                return new JpegInfo(width, height, components, jpegBytes.ToArray());
            }

            offset += segmentLength;
        }

        throw new InvalidDataException("JPEG Start of Frame (SOF) header not found.");
    }
}
