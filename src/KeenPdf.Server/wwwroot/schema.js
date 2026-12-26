window.PDF_SCHEMA = {
  rootProps: [
    { name: "defaultFont", desc: "System font family name (e.g., \"Arial\", \"Georgia\", \"Consolas\")." },
    { name: "compression", desc: "\"Fastest\" (default), \"Optimal\", \"SmallestSize\", or \"NoCompression\"." },
    { name: "useCache", desc: "Cache loaded system fonts in memory (true by default)." },
    { name: "autoPageBreak", desc: "Automatically splits overflowing paragraphs, tables, and blocks onto new pages (true by default) using marginTop (40) and marginBottom (52)." },
    { name: "footer", desc: "Optional repeating page footer supporting {page} and {pages}: { \"text\": \"Page {page} of {pages}\", \"color\": \"#64748B\", \"backgroundColor\": \"#F8FAFC\" }." },
    { name: "pages", desc: "Array of page objects. Origin (0, 0) is at the top-left corner (A4 = 595 x 842 pt)." }
  ],
  layoutNote: "Omit y for auto-flow + marginTop / marginBottom, or set explicit x, y (add \"absolute\": true for background shapes or banners).",
  elements: [
    { type: "rect", fields: "x, y, w, h, fill (bool), lineWidth, color (\"#EA580C\" or \"234,88,12\"), marginTop, marginBottom, absolute" },
    { type: "line", fields: "x1, y1, x2, y2, lineWidth, color, marginTop, marginBottom, absolute" },
    { type: "text", fields: "x, y, text, font (\"Arial\", \"Georgia\", \"Consolas\"), size, style (\"Bold, Italic, Underline\"), color, marginTop, marginBottom, absolute" },
    { type: "richText", fields: "x, y, runs: [ { text, font, size, style, color, backgroundColor } ], marginTop, marginBottom, absolute" },
    { type: "paragraph", fields: "x, y, maxWidth, text, font, size, style, lineHeight, color, marginTop, marginBottom, absolute" },
    { type: "table", fields: "x, y, widths: [w1, w2], rows: [[\"H1\",\"H2\"],[\"A\",\"B\"]], font, fontSize, cellPadding, hasHeader, marginTop, marginBottom, absolute" },
    { type: "jpeg", fields: "x, y, w, h, base64 (or local file path), marginTop, marginBottom, absolute" }
  ]
};

window.renderSchemaLists = function (options) {
  if (options.noteId) {
    const noteEl = document.getElementById(options.noteId);
    if (noteEl) noteEl.textContent = window.PDF_SCHEMA.layoutNote;
  }

  if (options.rootListId) {
    const rootUl = document.getElementById(options.rootListId);
    if (rootUl) {
      rootUl.innerHTML = window.PDF_SCHEMA.rootProps
        .map(p => `<li><code>${p.name}</code> — ${p.desc}</li>`)
        .join("");
    }
  }

  if (options.elementsListId) {
    const elUl = document.getElementById(options.elementsListId);
    if (elUl) {
      const items = options.compact
        ? window.PDF_SCHEMA.rootProps
            .filter(p => ["autoPageBreak", "footer"].includes(p.name))
            .map(p => `<li><code>${p.name}</code>: <code>${p.desc}</code></li>`)
        : [];

      const elemItems = window.PDF_SCHEMA.elements
        .map(e => `<li><code>${e.type}</code>: <code>${e.fields}</code></li>`);

      elUl.innerHTML = items.concat(elemItems).join("");
    }
  }
};
