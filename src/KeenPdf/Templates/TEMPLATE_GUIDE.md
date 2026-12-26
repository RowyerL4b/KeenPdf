# KeenPdf — JSON Template Guide

## 1. Document Root
- `defaultFont` (string, optional): System font family name (e.g., `"Arial"`, `"Georgia"`, `"Consolas"`).
- `compression` (string, optional): `"Fastest"` (default), `"Optimal"`, `"SmallestSize"`, or `"NoCompression"`.
- `useCache` (bool, optional): Cache loaded system fonts in memory (`true` by default).
- `pages` (array): List of page objects.
- `autoPageBreak` (bool, optional): Automatically splits overflowing paragraphs, tables, and blocks onto new pages (`true` by default).
- `marginTop` / `marginBottom` (float, optional): Top and bottom page margins in points (`40` and `52` by default).
- `footer` (object, optional): Repeating bottom banner drawn across every generated page with `{page}` and `{pages}` placeholders:
  ```json
  "footer": { "text": "Page {page} of {pages}", "size": 9, "color": "#64748B", "backgroundColor": "#F8FAFC" }
  ```

## 2. Hybrid Layout: Auto-Flow & Absolute Positioning
- `width` / `height` (float): Page dimensions in PDF points (`1 pt = 1/72 inch`). Standard A4 is `595` x `842`.
- **Origin `(0, 0)` is at the top-left corner** (`X` goes right, `Y` goes down).
- **Auto-Flow (Default)**: Omit `y` (and optionally `x`, which defaults to `40`) to automatically stack elements vertically below the previous element. Use `marginTop` and `marginBottom` to control vertical spacing — changing a font size will automatically push subsequent elements down without overlap.
- **Explicit & Absolute Positioning**: Specify `x` and `y` to place an element at exact coordinates. Set `"absolute": true` on background banners, cards, or footers so they do not advance the vertical flow cursor.

## 3. Colors & Font Styles
- **Color**: Hex string `"#EA580C"` or RGB comma-separated `"234,88,12"`.
- **Style**: `"Regular"`, `"Bold"`, `"Italic"`, `"Underline"`, or combined `"Bold, Italic, Underline"`.

## 4. Supported Elements (`"type"`)

### `rect` — Filled or outlined rectangle
```json
{ "type": "rect", "x": 0, "y": 0, "w": 595, "h": 4, "fill": true, "lineWidth": 1, "color": "#EA580C" }
```

### `line` — Straight vector line
```json
{ "type": "line", "x1": 48, "y1": 110, "x2": 547, "y2": 110, "lineWidth": 1, "color": "#E2E8F0" }
```

### `text` — Single-line text
```json
{ "type": "text", "x": 48, "y": 54, "text": "Hello PDF", "font": "Arial", "size": 22, "style": "Bold", "color": "#0F172A" }
```

### `richText` — Inline mixed fonts, sizes, colors, and highlights
```json
{
  "type": "richText",
  "x": 48,
  "y": 140,
  "runs": [
    { "text": "Total: ", "font": "Arial", "size": 12, "color": "#475569" },
    { "text": " $499.00 ", "font": "Consolas", "size": 11, "style": "Bold", "color": "#15803D", "backgroundColor": "#DCFCE7" }
  ]
}
```

### `paragraph` — Auto word-wrapped multi-line text
```json
{ "type": "paragraph", "x": 48, "y": 180, "maxWidth": 499, "text": "Long text wrapped automatically.", "font": "Arial", "size": 11, "lineHeight": 1.45, "color": "#334155" }
```

### `table` — Auto-sized table with optional bold header
```json
{
  "type": "table",
  "x": 48,
  "y": 240,
  "widths": [ 200, 160, 139 ],
  "font": "Arial",
  "fontSize": 10,
  "cellPadding": 9,
  "hasHeader": true,
  "rows": [
    ["Column 1", "Column 2", "Column 3"],
    ["Value A", "Value B", "Value C"]
  ]
}
```

### `jpeg` — Direct JPEG image embedding (`base64` or local file `path`)
```json
{ "type": "jpeg", "x": 48, "y": 400, "w": 120, "h": 80, "base64": "/9j/4AAQSkZJRg..." }
```

## 5. Complete Minimal Example

```json
{
  "defaultFont": "Arial",
  "compression": "Fastest",
  "pages": [
    {
      "width": 595,
      "height": 842,
      "elements": [
        { "type": "rect", "x": 0, "y": 0, "w": 595, "h": 4, "fill": true, "color": "#EA580C" },
        { "type": "text", "x": 48, "y": 36, "text": "RECEIPT #01", "size": 9, "style": "Bold", "color": "#EA580C" },
        { "type": "text", "x": 48, "y": 54, "text": "KeenPdf Quick Receipt", "size": 22, "style": "Bold", "color": "#0F172A" },
        { "type": "paragraph", "x": 48, "y": 90, "maxWidth": 499, "text": "Generated natively in C# (.NET 11) with zero external dependencies.", "size": 11, "color": "#475569" },
        {
          "type": "table",
          "x": 48,
          "y": 132,
          "widths": [ 359, 140 ],
          "cellPadding": 9,
          "rows": [
            ["Item", "Price"],
            ["NVMe SSD 1TB", "$89.00"],
            ["Total", "$89.00"]
          ]
        }
      ]
    }
  ]
}
```
