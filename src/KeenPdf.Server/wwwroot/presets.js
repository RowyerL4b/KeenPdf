/*!
 * KeenPdf Studio — JSON Presets
 * Copyright (c) 2026 Rowyer L4b
 * Licensed under GNU AGPLv3 / Commercial License
 */

window.PDF_PRESETS = {
  showcase: {
    defaultFont: "Arial",
    compression: "Fastest",
    useCache: true,
    pages: [
      {
        width: 595,
        height: 842,
        elements: [
          // Top accent bar
          { type: "rect", x: 0, y: 0, w: 595, h: 4, fill: true, color: "#EA580C" },

          // Header title
          { type: "text", x: 52, y: 44, text: "KEENPDF  •  .NET 11 NATIVEAOT", size: 9, style: "Bold", color: "#EA580C" },
          { type: "text", x: 52, y: 66, text: "Native PDF Engine", size: 28, style: "Bold", color: "#0F172A" },
          { type: "text", x: 52, y: 102, text: "Zero dependencies, sub-millisecond cold start & system glyph metrics.", size: 11.5, color: "#64748B" },

          // Asymmetric double-wave vector art (cleared above KPIs at y <= 140)
          { type: "line", x1: 525.5, y1: 98.0, x2: 543, y2: 32.0, lineWidth: 0.65, color: "#FFEDD5" },
          { type: "line", x1: 512.6, y1: 98.9, x2: 543, y2: 41.1, lineWidth: 0.70, color: "#FED7AA" },
          { type: "line", x1: 499.6, y1: 99.7, x2: 543, y2: 50.3, lineWidth: 0.75, color: "#FDBA74" },
          { type: "line", x1: 486.7, y1: 100.6, x2: 543, y2: 59.4, lineWidth: 0.80, color: "#FB923C" },
          { type: "line", x1: 473.8, y1: 101.4, x2: 543, y2: 68.6, lineWidth: 0.85, color: "#F97316" },
          { type: "line", x1: 460.9, y1: 102.3, x2: 543, y2: 77.7, lineWidth: 0.85, color: "#F97316" },
          { type: "line", x1: 447.9, y1: 103.1, x2: 543, y2: 86.9, lineWidth: 0.90, color: "#EA580C" },
          { type: "line", x1: 435.0, y1: 104.0, x2: 543, y2: 96.0, lineWidth: 0.90, color: "#EA580C" },

          { type: "line", x1: 435.0, y1: 104.0, x2: 543, y2: 109.0, lineWidth: 0.90, color: "#EA580C" },
          { type: "line", x1: 450.0, y1: 104.8, x2: 543, y2: 114.5, lineWidth: 0.85, color: "#F97316" },
          { type: "line", x1: 465.0, y1: 105.6, x2: 543, y2: 120.0, lineWidth: 0.80, color: "#FB923C" },
          { type: "line", x1: 480.0, y1: 106.4, x2: 543, y2: 125.5, lineWidth: 0.75, color: "#FDBA74" },
          { type: "line", x1: 495.0, y1: 107.2, x2: 543, y2: 131.0, lineWidth: 0.70, color: "#FED7AA" },
          { type: "line", x1: 510.0, y1: 108.0, x2: 543, y2: 136.5, lineWidth: 0.65, color: "#FFEDD5" },

          // 3 open KPI blocks
          { type: "line", x1: 52, y1: 152, x2: 198, y2: 152, lineWidth: 2, color: "#EA580C" },
          { type: "text", x: 52, y: 164, text: "100% AOT", size: 17, style: "Bold", color: "#0F172A" },
          { type: "text", x: 52, y: 187, text: "Zero reflection, trim-safe", size: 9.5, color: "#64748B" },

          { type: "line", x1: 224, y1: 152, x2: 370, y2: 152, lineWidth: 2, color: "#0284C7" },
          { type: "text", x: 224, y: 164, text: "0 NuGets", size: 17, style: "Bold", color: "#0F172A" },
          { type: "text", x: 224, y: 187, text: "Pure BCL + [LibraryImport]", size: 9.5, color: "#64748B" },

          { type: "line", x1: 396, y1: 152, x2: 543, y2: 152, lineWidth: 2, color: "#16A34A" },
          { type: "text", x: 396, y: 164, text: "Full Unicode", size: 17, style: "Bold", color: "#0F172A" },
          { type: "text", x: 396, y: 187, text: "CIDFontType2 + ToUnicode", size: 9.5, color: "#64748B" },

          // Two-column section with subtle borderless background panels
          { type: "rect", x: 52, y: 222, w: 238, h: 158, fill: true, color: "#F8FAFC" },
          { type: "text", x: 68, y: 238, text: "TYPOGRAPHY & GLYPH METRICS", size: 8.5, style: "Bold", color: "#64748B" },
          { type: "text", x: 68, y: 258, text: "Regular (11pt) — GDI32 & FreeType.", size: 10.5, color: "#334155" },
          { type: "text", x: 68, y: 279, text: "Bold (11pt) — Headings & labels.", size: 10.5, style: "Bold", color: "#0F172A" },
          { type: "text", x: 68, y: 300, text: "Italic (11pt) — Notes & captions.", size: 10.5, style: "Italic", color: "#64748B" },
          { type: "text", x: 68, y: 321, text: "Bold + Italic + Underline (11pt)", size: 11, style: "Bold, Italic, Underline", color: "#EA580C" },
          {
            type: "richText",
            x: 68,
            y: 344,
            runs: [
              { text: "Inline: ", size: 10, style: "Bold", color: "#0F172A" },
              { text: "Consolas", font: "Consolas", size: 9.5, color: "#C2410C", backgroundColor: "#FFF7ED" },
              { text: "  ", size: 10 },
              { text: "Badge", size: 9, style: "Bold", color: "#15803D", backgroundColor: "#DCFCE7" }
            ]
          },

          { type: "rect", x: 306, y: 222, w: 237, h: 158, fill: true, color: "#fff6ed" },
          { type: "text", x: 322, y: 238, text: "DESIGN PHILOSOPHY", size: 8.5, style: "Bold", color: "#74748B" },
          {
            type: "paragraph",
            x: 322,
            y: 258,
            maxWidth: 205,
            lineHeight: 1.5,
            text: "Built directly on raw PDF 1.4 object streams without heavy C++ wrappers. Ideal for serverless workers, containers, and high-throughput billing pipelines.",
            size: 10.5,
            color: "#975569"
          },

          // Architecture table
          { type: "text", x: 52, y: 414, text: "ARCHITECTURE & SUBSYSTEMS", size: 9, style: "Bold", color: "#94A3B8" },
          {
            type: "table",
            x: 52,
            y: 434,
            widths: new Array(135, 276, 80),
            fontSize: 10,
            cellPadding: 10,
            hasHeader: true,
            rows: [
              ["Subsystem", "Implementation Details", "Status"],
              ["PDF Core", "Raw PDF 1.4 object graph + exact byte xref table", "Ready"],
              ["Compression", "Built-in System.IO.Compression.ZLibStream", "Ready"],
              ["Font Engine", "Windows GDI32 & Linux Fontconfig / FreeType", "Ready"],
              ["Unicode CMap", "Identity-H + ToUnicode (copy/paste & search)", "Ready"],
              ["Raster Images", "Direct JPEG DCTDecode without re-encoding", "Ready"]
            ]
          },

          // Page 1 footer
          { type: "line", x1: 52, y1: 786, x2: 543, y2: 786, lineWidth: 0.8, color: "#E2E8F0", absolute: true },
          { type: "text", x: 52, y: 798, absolute: true, text: "KeenPdf Studio  •  NativeAOT PDF Engine", size: 9, color: "#94A3B8" },
          { type: "text", x: 495, y: 798, absolute: true, text: "Page 1 of 2", size: 9, style: "Bold", color: "#64748B" }
        ]
      },
      {
        width: 595,
        height: 842,
        elements: [
          { type: "rect", x: 0, y: 0, w: 595, h: 4, fill: true, color: "#EA580C" },

          { type: "text", x: 52, y: 44, text: "BENCHMARKS & VECTOR PRIMITIVES", size: 9, style: "Bold", color: "#EA580C" },
          { type: "text", x: 52, y: 66, text: "Multi-Page & Cold Start Latency", size: 22, style: "Bold", color: "#0F172A" },

          {
            type: "paragraph",
            x: 52,
            y: 102,
            maxWidth: 491,
            lineHeight: 1.5,
            text: "This page demonstrates multi-page assembly, glyph-measured automatic word wrapping, and crisp vector graphics compiled into a single standalone NativeAOT binary.",
            size: 11,
            color: "#475569"
          },

          // Benchmark bar chart
          { type: "text", x: 52, y: 175, text: "COLD STARTUP TIME (MS) — LOWER IS BETTER", size: 9, style: "Bold", color: "#94A3B8" },
          { type: "line", x1: 52, y1: 215, x2: 543, y2: 215, lineWidth: 0.6, color: "#F1F5F9" },
          { type: "line", x1: 52, y1: 275, x2: 543, y2: 275, lineWidth: 0.6, color: "#F1F5F9" },
          { type: "line", x1: 52, y1: 335, x2: 543, y2: 335, lineWidth: 1.2, color: "#CBD5E1" },

          { type: "text", x: 108, y: 306, text: "12 ms", size: 11, style: "Bold", color: "#EA580C" },
          { type: "rect", x: 84, y: 323, w: 84, h: 12, fill: true, color: "#EA580C" },
          { type: "text", x: 88, y: 348, text: "KeenPdf AOT", size: 10, style: "Bold", color: "#0F172A" },

          { type: "text", x: 278, y: 266, text: "85 ms", size: 11, style: "Bold", color: "#64748B" },
          { type: "rect", x: 255, y: 283, w: 84, h: 52, fill: true, color: "#94A3B8" },
          { type: "text", x: 260, y: 348, text: "Standard JIT", size: 10, color: "#64748B" },

          { type: "text", x: 446, y: 198, text: "240 ms", size: 11, style: "Bold", color: "#64748B" },
          { type: "rect", x: 426, y: 215, w: 84, h: 120, fill: true, color: "#CBD5E1" },
          { type: "text", x: 424, y: 348, text: "Skia / HTML PDF", size: 10, color: "#64748B" },

          // Page 2 footer
          { type: "line", x1: 52, y1: 786, x2: 543, y2: 786, lineWidth: 0.8, color: "#E2E8F0", absolute: true },
          { type: "text", x: 52, y: 798, absolute: true, text: "KeenPdf Studio  •  NativeAOT PDF Engine", size: 9, color: "#94A3B8" },
          { type: "text", x: 495, y: 798, absolute: true, text: "Page 2 of 2", size: 9, style: "Bold", color: "#64748B" }
        ]
      }
    ]
  },

  invoice: {
    defaultFont: "Arial",
    compression: "Fastest",
    useCache: true,
    pages: [
      {
        width: 595,
        height: 842,
        elements: [
          // Top accent bar
          { type: "rect", x: 0, y: 0, w: 595, h: 4, fill: true, color: "#EA580C" },

          // Brand mark & sender details
          { type: "rect", x: 52, y: 38, w: 40, h: 40, fill: true, color: "#0F172A" },
          { type: "text", x: 61, y: 49, text: "KP", size: 15, style: "Bold", color: "#FFFFFF" },
          { type: "text", x: 104, y: 40, text: "KeenPdf Cloud Systems", size: 15, style: "Bold", color: "#0F172A" },
          { type: "text", x: 104, y: 61, text: "742 Evergreen Terrace  •  billing@keenpdf.dev", size: 9.5, color: "#64748B" },

          // Invoice title & status badge
          { type: "text", x: 388, y: 38, text: "INVOICE", size: 10, style: "Bold", color: "#EA580C" },
          { type: "text", x: 388, y: 53, text: "#INV-2026-089", size: 15, style: "Bold", color: "#0F172A" },
          { type: "text", x: 388, y: 74, text: "Issued: Dec 25, 2026", size: 9.5, color: "#64748B" },

          { type: "rect", x: 489, y: 94, w: 54, h: 20, fill: true, color: "#DCFCE7" },
          { type: "text", x: 503, y: 99, text: "PAID", size: 9.5, style: "Bold", color: "#15803D" },

          // Billing & payment info panel
          { type: "rect", x: 52, y: 132, w: 491, h: 86, fill: true, color: "#F8FAFC" },

          { type: "text", x: 68, y: 146, text: "BILLED TO", size: 8.5, style: "Bold", color: "#94A3B8" },
          { type: "text", x: 68, y: 162, text: "Acme Enterprise Solutions Ltd.", size: 11.5, style: "Bold", color: "#0F172A" },
          {
            type: "paragraph",
            x: 68,
            y: 180,
            maxWidth: 220,
            lineHeight: 1.4,
            text: "Attn: Accounts Payable\n100 Innovation Drive, Suite 400",
            size: 9.5,
            color: "#475569"
          },

          { type: "line", x1: 318, y1: 146, x2: 318, y2: 204, lineWidth: 0.8, color: "#E2E8F0" },

          { type: "text", x: 336, y: 146, text: "PAYMENT SUMMARY", size: 8.5, style: "Bold", color: "#94A3B8" },
          { type: "text", x: 336, y: 164, text: "Method: Wire Transfer (ACH)", size: 9.5, color: "#475569" },
          { type: "text", x: 336, y: 180, text: "Terms: Paid in Full", size: 9.5, color: "#475569" },
          { type: "text", x: 336, y: 196, text: "Currency: USD ($)", size: 9.5, color: "#475569" },

          // Line items table
          {
            type: "table",
            x: 52,
            y: 248,
            widths: new Array(251, 56, 92, 92),
            fontSize: 10,
            cellPadding: 10,
            hasHeader: true,
            rows: [
              ["Service / Description", "Qty", "Unit Price", "Total"],
              ["NativeAOT PDF Engine Enterprise License", "1", "$499.00", "$499.00"],
              ["High-Throughput Worker Node Setup", "3", "$150.00", "$450.00"],
              ["Custom Font Subsetting & Unicode CMap", "1", "$120.00", "$120.00"],
              ["24/7 Priority SLA Support (Annual)", "1", "$250.00", "$250.00"]
            ]
          },

          // Notes on the left & totals panel on the right
          { type: "text", x: 52, y: 454, text: "NOTES", size: 8.5, style: "Bold", color: "#94A3B8" },
          {
            type: "paragraph",
            x: 52,
            y: 470,
            maxWidth: 230,
            lineHeight: 1.45,
            text: "Commercial enterprise license — unlimited deployment, zero runtime royalties.",
            size: 9.5,
            color: "#64748B"
          },

          { type: "rect", x: 318, y: 446, w: 225, h: 98, fill: true, color: "#F8FAFC" },
          { type: "text", x: 334, y: 462, text: "Subtotal", size: 10, color: "#64748B" },
          { type: "text", x: 474, y: 462, text: "$1,319.00", size: 10, color: "#334155" },
          { type: "text", x: 334, y: 482, text: "Tax (0%)", size: 10, color: "#64748B" },
          { type: "text", x: 494, y: 482, text: "$0.00", size: 10, color: "#334155" },
          { type: "line", x1: 334, y1: 502, x2: 527, y2: 502, lineWidth: 0.8, color: "#E2E8F0" },
          { type: "text", x: 334, y: 514, text: "Total Paid", size: 11.5, style: "Bold", color: "#0F172A" },
          { type: "text", x: 463, y: 514, text: "$1,319.00", size: 12.5, style: "Bold", color: "#EA580C" },

          // Footer
          { type: "line", x1: 52, y1: 786, x2: 543, y2: 786, lineWidth: 0.8, color: "#E2E8F0", absolute: true },
          { type: "text", x: 52, y: 798, absolute: true, text: "Thank you for your business  •  Generated natively in C# (.NET 11)", size: 9, color: "#94A3B8" },
          { type: "text", x: 495, y: 798, absolute: true, text: "Page 1 of 1", size: 9, style: "Bold", color: "#64748B" }
        ]
      }
    ]
  },

  analytics: {
    defaultFont: "Arial",
    compression: "Fastest",
    useCache: true,
    pages: [
      {
        width: 595,
        height: 842,
        elements: [
          // Top accent bar
          { type: "rect", x: 0, y: 0, w: 595, h: 4, fill: true, color: "#EA580C" },

          // Header & status badge
          { type: "text", x: 52, y: 42, text: "TELEMETRY REPORT  •  .NET 11 NATIVEAOT", size: 9, style: "Bold", color: "#EA580C" },
          { type: "text", x: 52, y: 64, text: "Live Runtime Analytics", size: 24, style: "Bold", color: "#0F172A" },
          { type: "text", x: 52, y: 96, text: "Prepared on-the-fly for: Alex  •  Cluster: eu-central-1", size: 11, color: "#64748B" },

          { type: "rect", x: 451, y: 44, w: 92, h: 22, fill: true, color: "#DCFCE7" },
          { type: "text", x: 465, y: 50, text: "CACHE: ON", size: 9.5, style: "Bold", color: "#15803D" },

          // 3 KPI cards with subtle background panels
          { type: "rect", x: 52, y: 128, w: 153, h: 72, fill: true, color: "#F8FAFC" },
          { type: "line", x1: 52, y1: 128, x2: 205, y2: 128, lineWidth: 2, color: "#EA580C" },
          { type: "text", x: 66, y: 142, text: "MEMORY FOOTPRINT", size: 8, style: "Bold", color: "#64748B" },
          { type: "text", x: 66, y: 162, text: "14.2 MB", size: 17, style: "Bold", color: "#0F172A" },

          { type: "rect", x: 221, y: 128, w: 153, h: 72, fill: true, color: "#F8FAFC" },
          { type: "line", x1: 221, y1: 128, x2: 374, y2: 128, lineWidth: 2, color: "#0284C7" },
          { type: "text", x: 235, y: 142, text: "FONT CACHE MODE", size: 8, style: "Bold", color: "#64748B" },
          { type: "text", x: 235, y: 162, text: "Enabled", size: 17, style: "Bold", color: "#0F172A" },

          { type: "rect", x: 390, y: 128, w: 153, h: 72, fill: true, color: "#F8FAFC" },
          { type: "line", x1: 390, y1: 128, x2: 543, y2: 128, lineWidth: 2, color: "#16A34A" },
          { type: "text", x: 404, y: 142, text: "TARGET RUNTIME", size: 8, style: "Bold", color: "#64748B" },
          { type: "text", x: 404, y: 162, text: ".NET 11 AOT", size: 17, style: "Bold", color: "#0F172A" },

          // Throughput bar chart section
          { type: "text", x: 52, y: 232, text: "REAL-TIME THROUGHPUT (REQUESTS / SEC)", size: 9, style: "Bold", color: "#94A3B8" },
          { type: "rect", x: 52, y: 250, w: 491, h: 146, fill: true, color: "#F8FAFC" },

          // Horizontal grid lines
          { type: "line", x1: 72, y1: 274, x2: 523, y2: 274, lineWidth: 0.6, color: "#E2E8F0" },
          { type: "line", x1: 72, y1: 318, x2: 523, y2: 318, lineWidth: 0.6, color: "#E2E8F0" },
          { type: "line", x1: 72, y1: 362, x2: 523, y2: 362, lineWidth: 1.2, color: "#CBD5E1" },

          // Bars
          { type: "rect", x: 80, y: 324, w: 34, h: 38, fill: true, color: "#CBD5E1" },
          { type: "text", x: 84, y: 372, text: "09:00", size: 8.5, color: "#64748B" },

          { type: "rect", x: 136, y: 301, w: 34, h: 61, fill: true, color: "#94A3B8" },
          { type: "text", x: 140, y: 372, text: "10:00", size: 8.5, color: "#64748B" },

          { type: "rect", x: 192, y: 312, w: 34, h: 50, fill: true, color: "#94A3B8" },
          { type: "text", x: 196, y: 372, text: "11:00", size: 8.5, color: "#64748B" },

          { type: "rect", x: 248, y: 286, w: 34, h: 76, fill: true, color: "#FB923C" },
          { type: "text", x: 252, y: 372, text: "12:00", size: 8.5, color: "#64748B" },

          { type: "rect", x: 304, y: 274, w: 34, h: 88, fill: true, color: "#EA580C" },
          { type: "text", x: 308, y: 372, text: "13:00", size: 8.5, style: "Bold", color: "#0F172A" },

          { type: "rect", x: 360, y: 296, w: 34, h: 66, fill: true, color: "#FB923C" },
          { type: "text", x: 364, y: 372, text: "14:00", size: 8.5, color: "#64748B" },

          { type: "rect", x: 416, y: 278, w: 34, h: 84, fill: true, color: "#EA580C" },
          { type: "text", x: 420, y: 372, text: "15:00", size: 8.5, style: "Bold", color: "#0F172A" },

          { type: "rect", x: 472, y: 283, w: 34, h: 79, fill: true, color: "#FB923C" },
          { type: "text", x: 476, y: 372, text: "16:00", size: 8.5, color: "#64748B" },

          // Telemetry table
          { type: "text", x: 52, y: 430, text: "EXECUTION TELEMETRY", size: 9, style: "Bold", color: "#94A3B8" },
          {
            type: "table",
            x: 52,
            y: 448,
            widths: new Array(165, 241, 85),
            fontSize: 10,
            cellPadding: 9.5,
            hasHeader: true,
            rows: [
              ["Parameter", "Details", "Status"],
              ["Generated At (UTC)", "2026-12-25 10:49:00", "Verified"],
              ["Host OS Architecture", "NativeAOT Runtime", "Native"],
              ["Font Caching", "Static ConcurrentDictionary Hit", "Fast"],
              ["PDF Stream Mode", "In-Memory ZLib FlateDecode + Identity-H", "Optimal"]
            ]
          },

          // Footer
          { type: "line", x1: 52, y1: 786, x2: 543, y2: 786, lineWidth: 0.8, color: "#E2E8F0", absolute: true },
          { type: "text", x: 52, y: 798, absolute: true, text: "Powered by KeenPdf  •  Zero External Dependencies  •  Pure .NET 11", size: 9, color: "#94A3B8" },
          { type: "text", x: 495, y: 798, absolute: true, text: "Page 1 of 1", size: 9, style: "Bold", color: "#64748B" }
        ]
      }
    ]
  },

  lorem: {
    defaultFont: "Arial",
    compression: "Fastest",
    useCache: true,
    autoPageBreak: true,
    footer: {
      text: "KeenPdf Editorial  •  Auto-Pagination & Word Wrap  •  Page {page} of {pages}",
      size: 9,
      color: "#64748B",
      backgroundColor: "#F8FAFC"
    },
    pages: [
      {
        width: 595,
        height: 842,
        elements: [
          // Top accent bar & aligned header (left/right margin = 48pt)
          { type: "rect", x: 0, y: 0, w: 595, h: 4, fill: true, color: "#EA580C", absolute: true },
          { type: "text", x: 48, y: 38, text: "EDITORIAL LAYOUT  •  AUTO-FLOW", size: 9, style: "Bold", color: "#EA580C", absolute: true },
          { type: "text", x: 48, y: 58, text: "Long-Form Typography & Word Wrap", size: 22, style: "Bold", color: "#0F172A", absolute: true },
          { type: "text", x: 48, y: 88, text: "Automatic glyph-measured line breaking & dynamic vertical flow", size: 11, color: "#64748B", absolute: true },
          { type: "line", x1: 48, y1: 110, x2: 547, y2: 110, lineWidth: 1, color: "#E2E8F0", absolute: true },

          // Section 1
          { type: "text", x: 48, y: 132, text: "1. STANDARD EDITORIAL PARAGRAPH (GEORGIA, 11.5PT)", size: 9, style: "Bold", color: "#94A3B8", marginBottom: 8 },
          {
            type: "paragraph",
            x: 48,
            maxWidth: 499,
            font: "Georgia",
            size: 11.5,
            lineHeight: 1.45,
            color: "#334155",
            marginBottom: 22,
            text: "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.\n\nSed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem.\n\nUt enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur? Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum fugiat quo voluptas nulla pariatur? At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident, similique sunt in culpa qui officia deserunt mollitia animi, id est laborum et dolorum fuga.\n\nEt harum quidem rerum facilis est et expedita distinctio. Nam libero tempore, cum soluta nobis est eligendi optio cumque nihil impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est, omnis dolor repellendus. Temporibus autem quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet ut et voluptates repudiandae sint et molestiae non recusandae. Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias consequatur aut perferendis doloribus asperiores repellat."
          },

          // Section 2
          { type: "text", x: 48, text: "2. LARGER LEAD PARAGRAPH (ARIAL, 12.5PT, LINEHEIGHT 1.45)", size: 9, style: "Bold", color: "#EA580C", marginBottom: 8 },
          {
            type: "paragraph",
            x: 48,
            maxWidth: 499,
            font: "Arial",
            size: 12.5,
            lineHeight: 1.45,
            color: "#1E293B",
            marginBottom: 22,
            text: "Curabitur pretium tincidunt lacus. Nulla gravida orci a odio. Nullam varius, turpis et commodo pharetra, est eros bibendum elit, nec luctus magna felis sollicitudin mauris. Integer in mauris eu nibh euismod gravida. Duis ac tellus et risus vulputate vehicula. Donec lobortis risus a elit. Etiam tempor. Ut ullamcorper, ligula eu tempor congue, eros est euismod turpis, id tincidunt sapien risus a quam.\n\nAliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat. Cras mollis scelerisque nunc. Nullam arcu. Aliquam consequat. Curabitur augue lorem, dapibus quis, laoreet et, pretium ac, nisi. Aenean magna nisl, mollis quis, molestie eu, feugiat in, orci. In hac habitasse platea dictumst. Fusce convallis, mauris imperdiet gravida bibendum, nisl turpis suscipit mauris, sed placerat ipsum urna sed risus. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos hymenaeos.\n\nNam dui mi, tincidunt quis, accumsan porttitor, facilisis luctus, metus. Phasellus ultrices nulla quis nibh. Quisque a lectus. Donec consectetuer ligula vulputate sem tristique cursus. Nam nulla quam, gravida non, commodo a, sodales sit amet, nisi. Pellentesque fermentum dolor. Aliquam quam lectus, facilisis auctor, ultrices ut, elementum vulputate, nunc. Sed adipiscing ornare risus. Morbi est est, blandit sit amet, sagittis vel, euismod vel, velit. Pellentesque egestas sem. Suspendisse commodo ullamcorper magna.\n\nNulla sed leo. Integer in mauris eu nibh euismod gravida. Duis ac tellus et risus vulputate vehicula. Donec lobortis risus a elit. Etiam tempor. Ut ullamcorper, ligula eu tempor congue, eros est euismod turpis, id tincidunt sapien risus a quam. Maecenas fermentum consequat mi. Donec fermentum. Pellentesque malesuada nulla a mi. Duis sapien sem, aliquet nec, commodo eget, consequat quis, neque. Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat. Cras mollis scelerisque nunc. Nullam arcu. Aliquam consequat."
          },

          // Section 3
          { type: "text", x: 48, text: "3. MONOSPACE LOG BLOCK (CONSOLAS, 10PT)", size: 9, style: "Bold", color: "#64748B", marginBottom: 8 },
          {
            type: "paragraph",
            x: 48,
            maxWidth: 499,
            font: "Consolas",
            size: 10,
            lineHeight: 1.45,
            color: "#334155",
            marginBottom: 22,
            text: "[INFO] Maecenas fermentum consequat mi. Donec fermentum. Pellentesque malesuada nulla a mi.\n[WARN] Duis sapien sem, aliquet nec, commodo eget, consequat quis, neque. Aliquam faucibus, elit ut dictum aliquet, felis nisl adipiscing sapien, sed malesuada diam lacus eget erat."
          },

          // Section 4
          { type: "text", x: 48, text: "4. AUTO-WRAPPED TABLE CELLS", size: 9, style: "Bold", color: "#94A3B8", marginBottom: 8 },
          {
            type: "table",
            x: 48,
            widths: new Array(135, 364),
            fontSize: 10,
            cellPadding: 9,
            hasHeader: true,
            rows: [
              ["Section", "Auto-Wrapped Cell Content"],
              ["Clause I", "Nam dui ligula, fringilla a, euismod sodales, sollicitudin vel, wisi. Morbi auctor lorem non justo. Nam lacus libero, pretium at, lobortis vitae, ultricies et, tellus."],
              ["Clause II", "Donec aliquet, tortor sed accumsan bibendum, erat ligula aliquet magna, vitae ornare odio metus a mi. Morbi ac orci et nisl hendrerit mollis."]
            ]
          }
        ]
      }
    ]
  }
};
