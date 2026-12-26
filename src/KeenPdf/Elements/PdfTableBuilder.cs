// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using KeenPdf.Fonts;
using KeenPdf.Layout;

namespace KeenPdf.Elements;

/// <summary>
/// Renders bordered, auto-sized tables onto a <see cref="PdfPageCanvas"/>.
/// </summary>
public sealed class PdfTableBuilder
{
    /// <summary>Inner padding around cell text in PDF points.</summary>
    public float CellPadding { get; init; } = 6f;

    /// <summary>Font size for table cells in PDF points.</summary>
    public float FontSize { get; init; } = 10f;

    /// <summary>Optional font family override for table cells.</summary>
    public string? FontFamily { get; init; }

    /// <summary>Treats the first row as a shaded bold header when true.</summary>
    public bool HasHeaderRow { get; init; } = true;

        /// <summary>
    /// Draws the table with automatic page-break support across rows.
    /// </summary>
    public (PdfPageCanvas Canvas, float NextY) DrawTableFlow(
        PdfPageCanvas canvas,
        float x,
        float y,
        float[] columnWidths,
        IReadOnlyList<string[]> rows,
        float bottomLimitY = float.MaxValue,
        float nextPageStartY = 40f,
        Func<PdfPageCanvas>? onPageBreak = null)
    {
        PdfPageCanvas activeCanvas = canvas;
        if (rows.Count == 0 || columnWidths.Length == 0)
            return (activeCanvas, y);

        float currentY = y;
        float totalWidth = columnWidths.Sum();
        float lineHeight = FontSize * 1.3f;

        float RenderSingleRow(string[] row, bool isHeader)
        {
            FontStyle cellStyle = isHeader ? FontStyle.Bold : FontStyle.Regular;

            int maxLines = 1;
            for (int col = 0; col < columnWidths.Length; col++)
            {
                string cellText = col < row.Length ? row[col] : string.Empty;
                float availableWidth = Math.Max(10f, columnWidths[col] - CellPadding * 2);
                float textWidth = activeCanvas.MeasureText(cellText, FontSize, cellStyle, FontFamily);
                int estimatedLines = Math.Max(1, (int)Math.Ceiling(textWidth / availableWidth));
                if (estimatedLines > maxLines)
                    maxLines = estimatedLines;
            }

            float rowHeight = maxLines * lineHeight + CellPadding * 2;

            if (onPageBreak != null && currentY + rowHeight > bottomLimitY)
            {
                activeCanvas = onPageBreak();
                currentY = nextPageStartY;

                // Repeat header row at top of the new page
                if (HasHeaderRow && !isHeader && rows.Count > 0)
                {
                    RenderSingleRow(rows[0], isHeader: true);
                }
            }

            if (isHeader)
            {
                activeCanvas.SetFillColor(235, 238, 242);
                activeCanvas.DrawRect(x, currentY, totalWidth, rowHeight, fill: true);
            }

            activeCanvas.SetStrokeColor(180, 185, 190);
            activeCanvas.DrawRect(x, currentY, totalWidth, rowHeight, fill: false, lineWidth: 0.75f);

            float cellX = x;
            activeCanvas.SetFillColor(20, 20, 20);

            for (int col = 0; col < columnWidths.Length; col++)
            {
                float colWidth = columnWidths[col];
                if (col > 0)
                    activeCanvas.DrawLine(cellX, currentY, cellX, currentY + rowHeight, lineWidth: 0.75f);

                string cellText = col < row.Length ? row[col] : string.Empty;
                if (!string.IsNullOrEmpty(cellText))
                {
                    activeCanvas.DrawParagraph(
                        cellText,
                        cellX + CellPadding,
                        currentY + CellPadding,
                        colWidth - CellPadding * 2,
                        FontSize,
                        cellStyle,
                        fontFamily: FontFamily);
                }

                cellX += colWidth;
            }

            currentY += rowHeight;
            return currentY;
        }

        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            bool isHeader = HasHeaderRow && rowIndex == 0;
            RenderSingleRow(rows[rowIndex], isHeader);
        }

        return (activeCanvas, currentY);
    }

    /// <summary>
    /// Draws the table at (x, y) on the current page and returns the Y coordinate of its bottom edge.
    /// </summary>
    public float DrawTable(PdfPageCanvas canvas, float x, float y, float[] columnWidths, IReadOnlyList<string[]> rows)
        => DrawTableFlow(canvas, x, y, columnWidths, rows).NextY;

}
