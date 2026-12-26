/*!
 * <json-viewer> v0.0.1 | Built for KeenPdf Studio
 * Copyright (c) 2026 Rowyer L4b
 * Licensed under the MIT License
 *
 * Attributes:
 * - value: initial JSON string
 * - readonly / jv-readonly: disables editing and hides modifying buttons
 * - jv-errors: displays status bar at the bottom
 * - jv-line-numbers: enables line numbering gutter
 * - jv-foldable: enables code folding gutter for objects and arrays
 * - jv-word-wrap: wraps long lines instead of horizontal scrolling
 * - jv-theme="dark": switches viewer to dark mode
 * - jv-validate: shows Validate button
 * - jv-copy: shows Copy button
 * - jv-format: shows Format button
 * - jv-minify: shows Minify button
 * - jv-clear: shows Clear button
 * - jv-theme-toggle: shows Theme toggle button
 *
 * Properties & Methods:
 * - value (get/set): gets or sets the JSON string
 * - getJSON(): parses and returns the JSON object (throws SyntaxError if invalid)
 * - focus(): focuses the editor
 *
 * Events:
 * - input: fired synchronously on user edits
 */

class JsonViewer extends HTMLElement {
  static get observedAttributes() {
    return ['value', 'readonly', 'jv-readonly', 'jv-errors', 'jv-line-numbers', 'jv-foldable', 'jv-word-wrap', 'jv-theme'];
  }

  static #svg = (inner, attrs = '') => `<svg viewBox="0 0 24 24"${attrs}>${inner}</svg>`;

  static #ICONS = {
    check: JsonViewer.#svg('<polyline points="20 6 9 17 4 12"/>', ' style="stroke-width:2.2"'),
    copy: JsonViewer.#svg(
      '<path d="M16 1H4c-1.1 0-2 .9-2 2v14h2V3h12V1zm3 4H8c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h11c1.1 0 2-.9 2-2V7c0-1.1-.9-2-2-2zm0 16H8V7h11v14z"/>',
      ' style="fill:currentColor;stroke:none"'
    ),
    format: JsonViewer.#svg(
      '<path d="M8 3H7a2 2 0 0 0-2 2v5a2 2 0 0 1-2 2 2 2 0 0 1 2 2v5c0 1.1.9 2 2 2h1"/><path d="M16 21h1a2 2 0 0 0 2-2v-5c0-1.1.9-2 2-2a2 2 0 0 1-2-2V5a2 2 0 0 0-2-2h-1"/>'
    ),
    minify: JsonViewer.#svg(
      '<polyline points="4 14 10 14 10 20"/><polyline points="20 10 14 10 14 4"/><line x1="14" y1="10" x2="21" y2="3"/><line x1="3" y1="21" x2="10" y2="14"/>'
    ),
    moon: JsonViewer.#svg('<path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"/>'),
    sun: JsonViewer.#svg(
      '<circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>'
    ),
    clear: JsonViewer.#svg(
      '<polyline points="3 6 5 6 21 6"/><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/><line x1="10" y1="11" x2="10" y2="17"/><line x1="14" y1="11" x2="14" y2="17"/>'
    )
  };

  static #TEMPLATE = `
  <style>
    :host {
      --bg: #f6f8fa;
      --bg-focus: #ffffff;
      --bg-fold: #e2e5e9;
      --bg-toolbar: #f0f2f5;
      --border: #d0d7de;
      --border-focus: #ea580c;
      --text: #1f2328;
      --text-muted: #57606a;
      --btn-hover: #e2e5e9;
      --tok-key: #881391;
      --tok-str: #c41a16;
      --tok-num: #1c00cf;
      --tok-bool: #0d22aa;
      --err-line-bg: rgba(207, 34, 46, 0.14);
      --err-line-border: #cf222e;
      --gutter-w: 34px;
      display: flex;
      flex-direction: column;
      width: 100%;
      height: 100%;
      min-height: 140px;
      border: 1px solid var(--border);
      border-radius: 0;
      background: var(--bg);
      color: var(--text);
      font-family: system-ui, -apple-system, sans-serif;
      box-sizing: border-box;
      overflow: hidden;
      color-scheme: light;
    }
    :host([jv-theme="dark" i]) {
      --bg: #161b22;
      --bg-focus: #0d1117;
      --bg-fold: #30363d;
      --bg-toolbar: #21262d;
      --border: #30363d;
      --border-focus: #fb923c;
      --text: #c9d1d9;
      --text-muted: #8b949e;
      --btn-hover: #30363d;
      --tok-key: #7ee787;
      --tok-str: #a5d6ff;
      --tok-num: #79c0ff;
      --tok-bool: #ff7b72;
      --err-line-bg: rgba(248, 81, 73, 0.2);
      --err-line-border: transparent;
      color-scheme: dark;
    }
    :host(:focus-within) { border-color: var(--border-focus); }
    .toolbar {
      flex-shrink: 0;
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 6px 12px;
      background: var(--bg-toolbar);
      border-bottom: 1px solid var(--border);
      user-select: none;
    }
    .lang-label {
      font-size: 13px;
      font-weight: 600;
      color: var(--text-muted);
      font-family: 'Fira Code', Consolas, monospace;
    }
    .actions { display: flex; gap: 4px; }
    .actions button { display: none; }
    :host([jv-validate]) #btn-validate,
    :host([jv-copy]) #btn-copy,
    :host([jv-theme-toggle]) #btn-theme,
    :host([jv-format]) #btn-format,
    :host([jv-minify]) #btn-minify,
    :host([jv-clear]) #btn-clear { display: inline-flex; }
    :host([readonly]) #btn-format, :host([jv-readonly]) #btn-format,
    :host([readonly]) #btn-minify, :host([jv-readonly]) #btn-minify,
    :host([readonly]) #btn-clear, :host([jv-readonly]) #btn-clear { display: none; }
    button {
      align-items: center;
      justify-content: center;
      width: 28px;
      height: 28px;
      padding: 0;
      border: none;
      border-radius: 6px;
      background: transparent;
      cursor: pointer;
      color: var(--text-muted);
      transition: background 0.15s, color 0.15s;
    }
    button:hover { background: var(--btn-hover); color: var(--text); }
    button.success { color: #1a7f37; background: rgba(46, 160, 67, 0.2); }
    button.fail { color: #cf222e; background: rgba(248, 81, 73, 0.2); }
    button svg {
      width: 17px;
      height: 17px;
      fill: none;
      stroke: currentColor;
      stroke-width: 2;
      stroke-linecap: round;
      stroke-linejoin: round;
    }
    .body-wrap {
      position: relative;
      flex: 1;
      min-height: 0;
      display: flex;
      align-items: stretch;
      overflow: auto;
    }
    :host([jv-word-wrap]) .body-wrap { overflow-x: hidden; }
    :host(:not(:is([readonly], [jv-readonly]))) .body-wrap:focus-within { background-color: var(--bg-focus); }
    :host([jv-line-numbers]) .body-wrap {
      background-image: linear-gradient(to right, var(--bg-toolbar) var(--gutter-w), var(--border) var(--gutter-w), var(--border) calc(var(--gutter-w) + 1px), transparent calc(var(--gutter-w) + 1px));
    }
    .fold-gutter {
      --gutter-bg: var(--bg);
      display: none;
      flex-shrink: 0;
      width: 24px;
      padding: 12px 0;
      font-family: 'Fira Code', Consolas, monospace;
      font-size: 14px;
      line-height: 1.5;
      user-select: none;
      box-sizing: border-box;
      height: max-content;
      min-height: 100%;
    }
    :host([jv-foldable]) .fold-gutter { display: block; position: sticky; left: 0; z-index: 2; background: var(--gutter-bg); }
    :host(:not(:is([readonly], [jv-readonly]))) .body-wrap:focus-within .fold-gutter { --gutter-bg: var(--bg-focus); }
    :host([jv-line-numbers][jv-foldable]) .fold-gutter {
      width: calc(var(--gutter-w) + 25px);
      padding-left: calc(var(--gutter-w) + 1px);
      background-image: linear-gradient(to right, var(--bg-toolbar) var(--gutter-w), var(--border) var(--gutter-w), var(--border) calc(var(--gutter-w) + 1px), var(--gutter-bg) calc(var(--gutter-w) + 1px));
    }
    .fold-slot { display: flex; align-items: flex-start; justify-content: center; height: 1.5em; }
    .fold-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 14px;
      height: 14px;
      border: 1px solid var(--border);
      border-radius: 2px;
      background: var(--bg-toolbar);
      color: var(--text-muted);
      font-size: 14px;
      font-weight: 600;
      line-height: 1;
      cursor: pointer;
      box-sizing: border-box;
      margin-top: 3px;
    }
    .fold-btn:hover { border-color: var(--text-muted); color: var(--text); background: var(--btn-hover); }
    .viewer {
      flex: 1 0 auto;
      min-height: 100%;
      height: max-content;
      font-family: 'Fira Code', Consolas, monospace;
      font-size: 14px;
      line-height: 1.5;
      padding: 12px;
      white-space: pre;
      outline: none;
      box-sizing: border-box;
    }
    :host([jv-foldable]) .viewer { padding-left: 2px; }
    :host([jv-word-wrap]) .viewer {
      flex: 1 1 0%;
      min-width: 0;
      width: 100%;
      white-space: pre-wrap;
      word-break: break-word;
      overflow-wrap: anywhere;
    }
    .code-line { min-height: 1.5em; }
    :host([jv-line-numbers]:not([jv-foldable])) .viewer { padding-left: 0; padding-right: 0; }
    :host([jv-line-numbers]:not([jv-foldable])) .code-line {
      display: grid;
      grid-template-columns: var(--gutter-w) minmax(0, 1fr);
      column-gap: 12px;
      padding-right: 12px;
    }
    :host([jv-line-numbers]:not([jv-foldable])) .code-line::before {
      content: attr(data-line-num);
      position: sticky;
      left: 0;
      width: var(--gutter-w);
      padding-right: 8px;
      text-align: right;
      color: var(--text-muted);
      background: var(--bg-toolbar);
      border-right: 1px solid var(--border);
      box-sizing: border-box;
      user-select: none;
      z-index: 2;
    }
    :host([jv-line-numbers][jv-foldable]) .fold-slot { position: relative; }
    :host([jv-line-numbers][jv-foldable]) .fold-slot::before {
      content: attr(data-line-num);
      position: absolute;
      left: calc(-1 * var(--gutter-w) - 1px);
      top: 0;
      width: var(--gutter-w);
      padding-right: 8px;
      text-align: right;
      color: var(--text-muted);
      box-sizing: border-box;
    }
    .code-line.folded-hidden, .fold-slot.folded-hidden { display: none; }
    .fold-placeholder {
      display: inline-block;
      line-height: 1;
      vertical-align: baseline;
      color: var(--text-muted);
      background: var(--bg-fold);
      border: 1px solid var(--border);
      border-radius: 3px;
      padding: 0 4px 2px 4px;
      margin: 0 1px;
      font-size: 12px;
      cursor: pointer;
      user-select: none;
    }
    .fold-placeholder:hover { color: var(--text); border-color: var(--text-muted); }
    .fold-placeholder::selection { background: Highlight; color: HighlightText; }
    .fold-placeholder.selected { background: Highlight; color: HighlightText; border-color: Highlight; }
    .drop-caret {
      display: none;
      position: absolute;
      width: 1px;
      height: 20px;
      background: var(--text);
      pointer-events: none;
      z-index: 10;
    }
    :host([readonly]) .viewer, :host([jv-readonly]) .viewer { opacity: 0.85; }
    .status-bar {
      flex-shrink: 0;
      display: none;
      padding: 8px 12px;
      border-top: 1px solid transparent;
      font-family: 'Fira Code', Consolas, monospace;
      font-size: 12px;
      word-break: break-word;
    }
    :host([jv-errors]) .status-bar.visible.error {
      display: block;
      background: rgba(248, 81, 73, 0.15);
      color: #f85149;
      border-top-color: rgba(248, 81, 73, 0.4);
    }
    :host([jv-errors]) .status-bar.visible.ok {
      display: block;
      background: rgba(46, 160, 67, 0.15);
      color: #2ea043;
      border-top-color: rgba(46, 160, 67, 0.4);
    }
    .tok-key { color: var(--tok-key); font-weight: bold; }
    .tok-str { color: var(--tok-str); }
    .tok-num { color: var(--tok-num); }
    .tok-bool { color: var(--tok-bool); font-weight: bold; }
    .err-line { background: var(--err-line-bg); box-shadow: inset 3px 0 0 var(--err-line-border); }
  </style>

  <div class="toolbar">
    <span class="lang-label">json</span>
    <div class="actions">
      <button type="button" id="btn-validate" title="Validate" aria-label="Validate JSON">${JsonViewer.#ICONS.check}</button>
      <button type="button" id="btn-copy" title="Copy" aria-label="Copy JSON">${JsonViewer.#ICONS.copy}</button>
      <button type="button" id="btn-format" title="Format" aria-label="Format JSON">${JsonViewer.#ICONS.format}</button>
      <button type="button" id="btn-minify" title="Minify" aria-label="Minify JSON">${JsonViewer.#ICONS.minify}</button>
      <button type="button" id="btn-theme" title="Toggle theme" aria-label="Toggle theme">${JsonViewer.#ICONS.moon}</button>
      <button type="button" id="btn-clear" title="Clear" aria-label="Clear JSON">${JsonViewer.#ICONS.clear}</button>
    </div>
  </div>
  <div class="body-wrap">
    <div class="fold-gutter" id="fold-gutter"></div>
    <div class="viewer" role="textbox" aria-multiline="true" aria-label="JSON viewer" spellcheck="false"></div>
    <div class="drop-caret" id="drop-caret"></div>
  </div>
  <div class="status-bar" id="status-bar" role="status" aria-live="polite"></div>
`;

  #initialized = false;
  #pendingValue = undefined;
  #cachedValue = '';
  #lineStarts = [];
  #errorLine = null;

  #folded = new Set();
  #foldBlocks = [];
  #history = [];
  #historyIdx = -1;
  #dragRange = null;

  #histTimer = null;
  #autoTimer = null;
  #statusTimer = null;
  #copyTimer = null;

  #ro = null;
  #onSelectionChange = null;

  #toolbarEl = null;
  #bodyWrapEl = null;
  #viewerEl = null;
  #dropCaretEl = null;
  #foldGutterEl = null;
  #statusEl = null;
  #copyBtn = null;
  #validateBtn = null;
  #themeBtn = null;

  constructor() {
    super();
    this.attachShadow({ mode: 'open', delegatesFocus: true });
  }

  get value() {
    return this.#viewerEl ? this.#cachedValue : (this.#pendingValue ?? '');
  }

  set value(val) {
    const str = val === undefined ? '' : (typeof val === 'string' ? val : JSON.stringify(val, null, 2));
    if (!this.#viewerEl) {
      this.#pendingValue = str;
      return;
    }
    this.#applyText(str, { caret: null, history: 'reset', validate: 'now', scroll: false });
    this.#bodyWrapEl?.scrollTo(0, 0);
  }

  getJSON() {
    const res = this.#parse(this.value);
    if (res.ok) {
      this.#setStatus();
      return res.data;
    }
    this.#setStatus('error', res.error.message);
    throw res.error;
  }

  connectedCallback() {
    if (this.#initialized) {
      if (this.#ro && this.#viewerEl) this.#ro.observe(this.#viewerEl);
      if (this.#onSelectionChange) document.addEventListener('selectionchange', this.#onSelectionChange);
      this.#syncGutterHeights();
      return;
    }
    this.#initialized = true;

    this.shadowRoot.innerHTML = JsonViewer.#TEMPLATE;
    this.#toolbarEl = this.shadowRoot.querySelector('.toolbar');
    this.#bodyWrapEl = this.shadowRoot.querySelector('.body-wrap');
    this.#viewerEl = this.shadowRoot.querySelector('.viewer');
    this.#dropCaretEl = this.shadowRoot.getElementById('drop-caret');
    this.#foldGutterEl = this.shadowRoot.getElementById('fold-gutter');
    this.#statusEl = this.shadowRoot.getElementById('status-bar');
    this.#copyBtn = this.shadowRoot.getElementById('btn-copy');
    this.#validateBtn = this.shadowRoot.getElementById('btn-validate');
    this.#themeBtn = this.shadowRoot.getElementById('btn-theme');

    this.#initState();
    this.#bindEvents();
  }

  disconnectedCallback() {
    this.#ro?.disconnect();
    if (this.#onSelectionChange) document.removeEventListener('selectionchange', this.#onSelectionChange);
    [this.#histTimer, this.#autoTimer, this.#statusTimer, this.#copyTimer].forEach(clearTimeout);
  }

  attributeChangedCallback(name, oldVal, newVal) {
    if (name === 'value' && oldVal !== newVal && this.#viewerEl && newVal !== this.value) {
      this.value = newVal ?? '';
    }
    if (name === 'readonly' || name === 'jv-readonly') this.#syncReadonly();
    if (name === 'jv-theme') this.#syncThemeIcon();
    if (name === 'jv-errors' && this.#viewerEl) this.#autoValidate();
    if (name === 'jv-foldable' && this.#viewerEl) {
      this.#folded.clear();
      this.#renderHighlighted(this.value, false);
    }
    if (name === 'jv-word-wrap') this.#syncGutterHeights();
  }

  get #readonly() {
    return this.hasAttribute('readonly') || this.hasAttribute('jv-readonly');
  }

  get #lineEls() {
    return Array.from(this.#viewerEl.querySelectorAll('.code-line'));
  }

  #upgradeProperty(prop) {
    if (Object.prototype.hasOwnProperty.call(this, prop)) {
      const val = this[prop];
      delete this[prop];
      this[prop] = val;
    }
  }

  #initState() {
    this.#upgradeProperty('value');

    this.#syncReadonly();
    this.#syncThemeIcon();

    const readLightDom = () => this.textContent.replace(/^\r?\n|\r?\n$/g, '');
    const initialText = this.#pendingValue !== undefined
      ? this.#pendingValue
      : (this.hasAttribute('value') ? this.getAttribute('value') : readLightDom());
    this.#pendingValue = undefined;

    this.#renderHighlighted(initialText, false);
    this.#resetHistory(initialText);
    if (initialText) this.#autoValidate();

    if (!initialText && !this.hasAttribute('value') && document.readyState === 'loading') {
      document.addEventListener('DOMContentLoaded', () => {
        const text = readLightDom();
        if (text && !this.#cachedValue) {
          this.#applyText(text, { history: 'reset', validate: 'now', scroll: false });
        }
      }, { once: true });
    }
  }

  #validate() {
    clearTimeout(this.#autoTimer);
    if (!this.value.trim()) {
      this.#setStatus('error', 'Empty JSON');
      return false;
    }
    try {
      this.getJSON();
      this.#setStatus('ok', 'Valid JSON ✓');
      this.#statusTimer = setTimeout(() => this.#setStatus(), 2000);
      return true;
    } catch {
      return false;
    }
  }

  #format() {
    return this.#transform(2);
  }

  #minify() {
    return this.#transform(0);
  }

  async #copy() {
    const text = this.value;
    let ok = false;

    if (navigator.clipboard && window.isSecureContext) {
      try {
        await navigator.clipboard.writeText(text);
        ok = true;
      } catch {}
    }

    if (!ok) {
      const ta = document.createElement('textarea');
      ta.value = text;
      ta.style.cssText = 'position:fixed;top:-9999px;left:-9999px;opacity:0';
      document.body.appendChild(ta);
      ta.select();
      try {
        ok = document.execCommand('copy');
      } catch {}
      ta.remove();
    }

    if (!ok) return false;

    clearTimeout(this.#copyTimer);
    this.#copyBtn.innerHTML = JsonViewer.#ICONS.check;
    this.#copyBtn.classList.add('success');
    this.#copyTimer = setTimeout(() => {
      this.#copyBtn.innerHTML = JsonViewer.#ICONS.copy;
      this.#copyBtn.classList.remove('success');
    }, 1500);
    return true;
  }

  #clear() {
    if (!this.#viewerEl || this.#readonly) return;
    this.#applyText('', { caret: 0, history: 'push', validate: 'now', scroll: false });
    this.#viewerEl.focus();
  }

  #toggleTheme() {
    const isDark = (this.getAttribute('jv-theme') || '').toLowerCase() === 'dark';
    isDark ? this.removeAttribute('jv-theme') : this.setAttribute('jv-theme', 'dark');
  }

  #bindEvents() {
    this.#toolbarEl.addEventListener('mousedown', (e) => e.preventDefault());
    this.#foldGutterEl.addEventListener('mousedown', (e) => e.preventDefault());

    const actions = {
      'btn-validate': () => this.#validate(),
      'btn-copy': () => this.#copy(),
      'btn-format': () => this.#format(),
      'btn-minify': () => this.#minify(),
      'btn-theme': () => this.#toggleTheme(),
      'btn-clear': () => this.#clear()
    };
    this.#toolbarEl.querySelector('.actions').addEventListener('click', (e) => {
      const btn = e.target.closest('button');
      if (btn && actions[btn.id]) actions[btn.id]();
    });
    this.#foldGutterEl.addEventListener('click', (e) => {
      const btn = e.target.closest('.fold-btn');
      if (btn) this.#toggleFoldLine(parseInt(btn.dataset.line, 10));
    });

    this.#viewerEl.addEventListener('copy', (e) => this.#onCopyCut(e, false));
    this.#viewerEl.addEventListener('cut', (e) => this.#onCopyCut(e, true));
    this.#viewerEl.addEventListener('mousedown', () => {
      if (!this.#readonly) this.#ensurePreMutationSnapshot();
    });

    const resolveDropTarget = (clientX, clientY) => {
      const lines = this.#lineEls.filter((el) => !el.classList.contains('folded-hidden'));
      if (!lines.length) return { offset: 0, rect: null };

      const line = lines.find((el) => {
        const r = el.getBoundingClientRect();
        return clientY >= r.top && clientY <= r.bottom;
      }) || (clientY < lines[0].getBoundingClientRect().top ? lines[0] : lines[lines.length - 1]);

      let dropOffset = this.#getOffset(line, 1, true);
      let caretRect = null;
      const walker = document.createTreeWalker(line, NodeFilter.SHOW_TEXT);
      const r = document.createRange();
      let node;
      let bestDist = Infinity;

      while ((node = walker.nextNode())) {
        for (let i = 0; i <= node.nodeValue.length; i++) {
          r.setStart(node, i);
          r.collapse(true);
          const rect = r.getBoundingClientRect();
          if (rect.height && clientY >= rect.top - 4 && clientY <= rect.bottom + 4 && Math.abs(clientX - rect.left) < bestDist) {
            bestDist = Math.abs(clientX - rect.left);
            dropOffset = this.#getOffset(node, i, false);
            caretRect = rect;
          }
        }
      }

      if (!caretRect) {
        const contentEl = line.querySelector('.line-content') || line;
        const lr = contentEl.getBoundingClientRect();
        caretRect = { left: lr.left, top: lr.top, height: line.getBoundingClientRect().height };
      }
      return { offset: dropOffset, rect: caretRect };
    };

    const hideDropCaret = () => {
      if (this.#dropCaretEl) this.#dropCaretEl.style.display = 'none';
    };

    this.#viewerEl.addEventListener('dragover', (e) => {
      if (this.#readonly) return;
      e.preventDefault();
      const { rect } = resolveDropTarget(e.clientX, e.clientY);
      if (rect && this.#dropCaretEl && this.#bodyWrapEl) {
        const wrapRect = this.#bodyWrapEl.getBoundingClientRect();
        this.#dropCaretEl.style.display = 'block';
        this.#dropCaretEl.style.left = `${Math.round(rect.left - wrapRect.left + this.#bodyWrapEl.scrollLeft)}px`;
        this.#dropCaretEl.style.top = `${Math.round(rect.top - wrapRect.top + this.#bodyWrapEl.scrollTop)}px`;
      }
    });

    this.#viewerEl.addEventListener('dragleave', (e) => {
      if (!this.#viewerEl.contains(e.relatedTarget)) hideDropCaret();
    });

    this.#viewerEl.addEventListener('dragstart', (e) => {
      const range = this.#getSelectionRange();
      if (!range || range.collapsed) return;
      const start = this.#getOffset(range.startContainer, range.startOffset, false);
      const end = this.#getOffset(range.endContainer, range.endOffset, true);
      if (start !== null && end !== null && start !== end) {
        this.#dragRange = { start, end };
        e.dataTransfer?.setData('text/plain', this.value.slice(start, end));
      }
    });

    this.#viewerEl.addEventListener('dragend', () => {
      this.#dragRange = null;
      hideDropCaret();
    });

    this.#viewerEl.addEventListener('drop', (e) => {
      e.preventDefault();
      hideDropCaret();
      const drag = this.#dragRange;
      this.#dragRange = null;
      if (this.#readonly) return;

      const { offset: dropOffset } = resolveDropTarget(e.clientX, e.clientY);
      const text = (e.dataTransfer?.getData('text/plain') || '').replace(/\r\n/g, '\n');

      if (drag) {
        if (dropOffset >= drag.start && dropOffset <= drag.end) return;
        this.#ensurePreMutationSnapshot();

        const val = this.value;
        const moved = val.slice(drag.start, drag.end);
        const movedLen = moved.length;
        const withoutSrc = val.slice(0, drag.start) + val.slice(drag.end);
        const insertAt = dropOffset > drag.end ? dropOffset - movedLen : dropOffset;
        const nextText = withoutSrc.slice(0, insertAt) + moved + withoutSrc.slice(insertAt);

        const nextFolded = new Set();
        for (const s of this.#folded) {
          const block = this.#foldBlocks.find((b) => b.startOffset === s);
          const eOff = block ? block.endOffset : s;
          if (eOff <= drag.start) {
            nextFolded.add(s >= insertAt ? s + movedLen : s);
          } else if (s >= drag.end) {
            const afterCut = s - movedLen;
            nextFolded.add(afterCut >= insertAt ? afterCut + movedLen : afterCut);
          }
        }
        this.#folded = nextFolded;

        this.#applyText(nextText, {
          caret: insertAt + movedLen,
          history: 'push',
          validate: 'schedule',
          scroll: true,
          clearFolds: false
        });
      } else if (text) {
        this.#replaceRange(dropOffset, dropOffset, text);
      }
    });

    this.#viewerEl.addEventListener('beforeinput', (e) => {
      if (this.#readonly || e.isComposing) return;
      const range = this.#getSelectionRange();
      if (!range) return;

      const start = this.#getOffset(range.startContainer, range.startOffset, false);
      const end = this.#getOffset(range.endContainer, range.endOffset, true);
      if (start === null || end === null) return;

      if (!range.collapsed || this.#folded.size > 0) {
        if ((e.inputType === 'insertText' || e.inputType === 'insertReplacementText') && e.data !== null) {
          e.preventDefault();
          this.#replaceRange(start, end, e.data);
          return;
        }
        if (e.inputType === 'insertParagraph' || e.inputType === 'insertLineBreak') {
          e.preventDefault();
          this.#replaceRange(start, end, '\n');
          return;
        }
        if (e.inputType.startsWith('delete')) {
          e.preventDefault();
                    if (!range.collapsed) {
            this.#replaceRange(start, end, '');
            return;
          }
          if (e.inputType === 'deleteContentBackward' && start > 0) {
            const foldBefore = this.#getActiveTopFolds().find((f) => f.endOffset === start);
            this.#replaceRange(foldBefore ? foldBefore.startOffset : start - 1, start, '');
            return;
          }
          if (e.inputType === 'deleteContentForward' && end < this.value.length) {
            const foldAfter = this.#getActiveTopFolds().find((f) => f.startOffset === end);
            this.#replaceRange(end, foldAfter ? foldAfter.endOffset : end + 1, '');
            return;
          }
          const targetRanges = e.getTargetRanges ? e.getTargetRanges() : new Array();
          if (targetRanges.length > 0) {
            const tr = targetRanges[0];
            const delStart = this.#getOffset(tr.startContainer, tr.startOffset, false);
            const delEnd = this.#getOffset(tr.endContainer, tr.endOffset, true);
            if (delStart !== null && delEnd !== null && delStart !== delEnd) {
              this.#replaceRange(delStart, delEnd, '');
            }
          }
        }
      }
    });

    this.#viewerEl.addEventListener('click', (e) => this.#onViewerClick(e));
    this.#viewerEl.addEventListener('paste', (e) => this.#onPaste(e));
    this.#viewerEl.addEventListener('keydown', (e) => this.#onKeyDown(e));
    this.#viewerEl.addEventListener('input', (e) => this.#onInput(e));

    this.#onSelectionChange = () => this.#syncSelectedFolds();
    document.addEventListener('selectionchange', this.#onSelectionChange);

    this.addEventListener('focusout', () => {
      this.#syncSelectedFolds();
      this.#autoValidate();
    });

    this.#ro = new ResizeObserver(() => this.#syncGutterHeights());
    this.#ro.observe(this.#viewerEl);
  }
  #onViewerClick(e) {
    const badge = e.target.closest('.fold-placeholder');
    if (!badge) return;
    const range = this.#getSelectionRange();
    if (range && !range.collapsed) return;

    e.preventDefault();
    const start = parseInt(badge.dataset.foldStart, 10);
    if (!Number.isNaN(start)) {
      this.#folded.delete(start);
      if (this.#history[this.#historyIdx]) {
        this.#history[this.#historyIdx].folded = new Set(this.#folded);
      }
      this.#renderHighlighted(this.value, false);
      this.#setCaretOffset(start);
    }
  }

  #onCopyCut(e, isCut) {
    const range = this.#getSelectionRange();
    if (!range || range.collapsed) return;

    const start = this.#getOffset(range.startContainer, range.startOffset, false);
    const end = this.#getOffset(range.endContainer, range.endOffset, true);
    if (start === null || end === null || start === end) return;

    e.preventDefault();
    e.clipboardData?.setData('text/plain', this.value.slice(start, end));
    if (isCut && !this.#readonly) {
      this.#replaceRange(start, end, '');
    }
  }

  #onPaste(e) {
    if (this.#readonly) return;
    e.preventDefault();
    this.#insertPlainText((e.clipboardData || window.clipboardData).getData('text/plain'), true);
  }

  #onKeyDown(e) {
    if ((e.ctrlKey || e.metaKey) && !e.altKey) {
      if (e.code === 'KeyZ') {
        e.preventDefault();
        if (this.#readonly) return;
        this.#applyHistory(e.shiftKey ? 1 : -1);
        return;
      }
      if (e.code === 'KeyY' && !e.metaKey) {
        e.preventDefault();
        if (this.#readonly) return;
        this.#applyHistory(1);
        return;
      }
      if (e.code === 'KeyA') {
        e.preventDefault();
        const sel = this.shadowRoot.getSelection ? this.shadowRoot.getSelection() : window.getSelection();
        if (sel) {
          const r = document.createRange();
          r.selectNodeContents(this.#viewerEl);
          sel.removeAllRanges();
          sel.addRange(r);
          this.#syncSelectedFolds();
        }
        return;
      }
      if (!e.shiftKey && (e.key === 'Home' || e.key === 'End')) {
        e.preventDefault();
        this.#setCaretOffset(e.key === 'Home' ? 0 : this.value.length);
        this.#scrollCaretIntoView();
        return;
      }
    }

    if (!e.ctrlKey && !e.metaKey && !e.altKey && (e.key === 'ArrowRight' || e.key === 'ArrowLeft')) {
      const range = this.#getSelectionRange();
      const sel = this.shadowRoot.getSelection ? this.shadowRoot.getSelection() : window.getSelection();
      if (range && sel && (range.collapsed || e.shiftKey)) {
        const isRight = e.key === 'ArrowRight';
        const useFocus = e.shiftKey && !range.collapsed && sel.focusNode && this.#viewerEl.contains(sel.focusNode);
        const activeNode = useFocus ? sel.focusNode : (isRight ? range.endContainer : range.startContainer);
        const activeOffset = useFocus ? sel.focusOffset : (isRight ? range.endOffset : range.startOffset);

        const focusOffset = this.#getOffset(activeNode, activeOffset, isRight);
        if (focusOffset !== null) {
          const activeFolds = this.#getActiveTopFolds();
          const targetFold = isRight
            ? activeFolds.find((f) => f.startOffset === focusOffset)
            : activeFolds.find((f) => f.endOffset === focusOffset);

          if (targetFold) {
            e.preventDefault();
            const nextPos = isRight ? targetFold.endOffset : targetFold.startOffset;
            if (e.shiftKey && sel.extend) {
              const anchorNode = sel.anchorNode;
              const anchorOffset = sel.anchorOffset;
              this.#setCaretOffset(nextPos);
              const nextRange = this.#getSelectionRange();
              if (anchorNode && nextRange) {
                sel.collapse(anchorNode, anchorOffset);
                sel.extend(nextRange.startContainer, nextRange.startOffset);
              }
            } else {
              this.#setCaretOffset(nextPos);
            }
            return;
          }
        }
      }
    }

    if (this.#readonly) return;

    if (e.key === 'Tab') {
      e.preventDefault();
      this.#insertPlainText('  ', false);
      return;
    }
    if (e.key === 'Enter') {
      e.preventDefault();
      this.#insertPlainText('\n', true);
      return;
    }

    if (e.key === 'Delete' || e.key === 'Backspace') {
      const range = this.#getSelectionRange();
      if (!range) return;

      if (!range.collapsed) {
        const start = this.#getOffset(range.startContainer, range.startOffset, false);
        const end = this.#getOffset(range.endContainer, range.endOffset, true);
        if (start !== null && end !== null) {
          e.preventDefault();
          this.#replaceRange(start, end);
        }
        return;
      }

      const caretOffset = this.#getOffset(range.startContainer, range.startOffset, false);
      if (caretOffset === null) return;

      const activeFolds = this.#getActiveTopFolds();

      if (e.key === 'Delete') {
        const foldAfter = activeFolds.find((f) => f.startOffset === caretOffset);
        if (foldAfter) {
          e.preventDefault();
          this.#replaceRange(foldAfter.startOffset, foldAfter.endOffset);
          return;
        }
        if (this.value[caretOffset] === '\n') {
          e.preventDefault();
          this.#replaceRange(caretOffset, caretOffset + 1);
          return;
        }
      }

      if (e.key === 'Backspace') {
        const foldBefore = activeFolds.find((f) => f.endOffset === caretOffset);
        if (foldBefore) {
          e.preventDefault();
          this.#replaceRange(foldBefore.startOffset, foldBefore.endOffset);
          return;
        }
        if (caretOffset > 0 && this.value[caretOffset - 1] === '\n') {
          e.preventDefault();
          this.#replaceRange(caretOffset - 1, caretOffset);
          return;
        }
      }
    }
  }
  #onInput(e) {
    const oldText = this.#cachedValue;
    const text = this.#readDomText();
    const caret = this.#getCaretOffset();

    this.#shiftFoldOffsets(oldText, text);
    this.#setStatus();
    this.#renderHighlighted(text, true);

    const isBreak = e.inputType === 'insertLineBreak' || e.data === ' ';
    isBreak ? this.#pushHistory(text, caret) : this.#scheduleHistory(text, caret);

    this.#scheduleAutoValidate();
    this.dispatchEvent(new Event('input', { bubbles: true, composed: true }));
  }

  #readDomText() {
    const lines = this.#lineEls;
    const stripZws = (s) => s.replace(/\u200B/g, '');
    if (!lines.length) return stripZws(this.#viewerEl.textContent);
    if (!this.#getActiveTopFolds().length) {
      return lines.map((el) => stripZws((el.querySelector('.line-content') || el).textContent)).join('\n');
    }

    const lineTexts = new Array();
    for (const lineEl of lines) {
      if (lineEl.classList.contains('folded-hidden')) continue;
      const contentEl = lineEl.querySelector('.line-content') || lineEl;
      let str = '';
      for (const node of contentEl.childNodes) {
        if (node.nodeType === 1 && node.classList.contains('fold-placeholder')) {
          const start = parseInt(node.dataset.foldStart, 10);
          const end = parseInt(node.dataset.foldEnd, 10);
          str += this.#cachedValue.slice(start, end);
        } else {
          str += stripZws(node.textContent);
        }
      }
      lineTexts.push(str);
    }
    return lineTexts.join('\n');
  }

  #shiftFoldOffsets(oldText, newText) {
    if (this.#folded.size === 0 || oldText === newText) return;
    let prefix = 0;
    const minLen = Math.min(oldText.length, newText.length);
    while (prefix < minLen && oldText[prefix] === newText[prefix]) prefix++;

    let suffix = 0;
    while (
      suffix < minLen - prefix &&
      oldText[oldText.length - 1 - suffix] === newText[newText.length - 1 - suffix]
    ) {
      suffix++;
    }

    const oldChangeEnd = oldText.length - suffix;
    const delta = newText.length - oldText.length;

    const nextFolded = new Set();
    for (const startOffset of this.#folded) {
      if (startOffset < prefix) {
        nextFolded.add(startOffset);
      } else if (startOffset >= oldChangeEnd) {
        nextFolded.add(startOffset + delta);
      }
    }
    this.#folded = nextFolded;
  }

  #replaceRange(startOffset, endOffset, insertStr = '') {
    this.#ensurePreMutationSnapshot();
    const oldText = this.value;
    const nextText = oldText.slice(0, startOffset) + insertStr + oldText.slice(endOffset);
    const delta = insertStr.length - (endOffset - startOffset);

    const nextFolded = new Set();
    for (const s of this.#folded) {
      const block = this.#foldBlocks.find((b) => b.startOffset === s);
      const e = block ? block.endOffset : s;
      if (e <= startOffset) {
        nextFolded.add(s);
      } else if (s >= endOffset) {
        nextFolded.add(s + delta);
      }
    }
    this.#folded = nextFolded;

    this.#applyText(nextText, {
      caret: startOffset + insertStr.length,
      history: 'push',
      validate: 'schedule',
      scroll: true,
      clearFolds: false
    });
  }

  #applyText(text, { caret = null, history = 'push', validate = 'schedule', scroll = true, clearFolds = true } = {}) {
    clearTimeout(this.#autoTimer);
    this.#errorLine = null;
    if (clearFolds) this.#folded.clear();
    this.#setStatus();
    this.#renderHighlighted(text, false);

    if (caret !== null) {
      this.#setCaretOffset(caret);
      if (scroll) requestAnimationFrame(() => this.#scrollCaretIntoView());
    }

    const histCaret = caret ?? 0;
    if (history === 'reset') this.#resetHistory(text);
    else if (history === 'push') this.#pushHistory(text, histCaret);
    else if (history === 'schedule') this.#scheduleHistory(text, histCaret);

    if (validate === 'now') {
      this.#autoValidate();
    } else if (validate === 'schedule') {
      this.#scheduleAutoValidate();
    }

    if (history !== 'reset') {
      this.dispatchEvent(new Event('input', { bubbles: true, composed: true }));
    }
  }

  #insertPlainText(str, immediateHistory) {
    const range = this.#getSelectionRange();
    if (!range || !this.#viewerEl.contains(range.startContainer)) return;

    const startOffset = this.#getOffset(range.startContainer, range.startOffset, false) ?? 0;
    const endOffset = range.collapsed
      ? startOffset
      : (this.#getOffset(range.endContainer, range.endOffset, true) ?? startOffset);

    const normalized = str.replace(/\r\n/g, '\n');
    this.#replaceRange(startOffset, endOffset, normalized);
    if (!immediateHistory) {
      this.#scheduleHistory(this.value, startOffset + normalized.length);
    }
  }

  #scrollCaretIntoView() {
    if (!this.#bodyWrapEl) return;
    const range = this.#getSelectionRange();
    if (!range) return;
    let rect = range.getBoundingClientRect();
    if (rect.height === 0) {
      const el = range.startContainer.nodeType === 1 ? range.startContainer : range.startContainer.parentElement;
      if (el) rect = el.getBoundingClientRect();
    }
    const wrapRect = this.#bodyWrapEl.getBoundingClientRect();
    const pad = 24;
    if (rect.bottom > wrapRect.bottom - pad) {
      this.#bodyWrapEl.scrollTop += rect.bottom - wrapRect.bottom + pad;
    } else if (rect.top < wrapRect.top + pad) {
      this.#bodyWrapEl.scrollTop -= wrapRect.top + pad - rect.top;
    }
  }

  #setsEqual(a, b) {
    if (!a || !b || a.size !== b.size) return false;
    for (const v of a) if (!b.has(v)) return false;
    return true;
  }

  #ensurePreMutationSnapshot() {
    clearTimeout(this.#histTimer);
    const top = this.#history[this.#historyIdx];
    if (!top || top.text !== this.value || !this.#setsEqual(top.folded, this.#folded)) {
      this.#pushHistory(this.value, this.#getCaretOffset() ?? 0);
    }
  }

  #resetHistory(text) {
    clearTimeout(this.#histTimer);
    this.#history = [{ text, caret: 0, folded: new Set(this.#folded) }];
    this.#historyIdx = 0;
  }

  #pushHistory(text, caret) {
    clearTimeout(this.#histTimer);
    const top = this.#history[this.#historyIdx];
    if (top && top.text === text && this.#setsEqual(top.folded, this.#folded)) return;
    this.#history = this.#history.slice(0, this.#historyIdx + 1);
    this.#history.push({ text, caret, folded: new Set(this.#folded) });
    if (this.#history.length > 50) {
      this.#history.shift();
      this.#historyIdx = this.#history.length - 1;
    } else {
      this.#historyIdx++;
    }
  }

  #scheduleHistory(text, caret) {
    clearTimeout(this.#histTimer);
    this.#histTimer = setTimeout(() => this.#pushHistory(text, caret), 200);
  }

  #applyHistory(step) {
    clearTimeout(this.#histTimer);
    if (step < 0) this.#ensurePreMutationSnapshot();
    const nextIdx = this.#historyIdx + step;
    if (nextIdx < 0 || nextIdx >= this.#history.length) return;
    this.#historyIdx = nextIdx;
    const entry = this.#history[this.#historyIdx];
    this.#folded = new Set(entry.folded);
    this.#applyText(entry.text, {
      caret: entry.caret,
      history: 'none',
      validate: 'schedule',
      scroll: true,
      clearFolds: false
    });
  }

  #syncReadonly() {
    if (!this.#viewerEl) return;
    const isReadonly = this.#readonly;
    this.#viewerEl.setAttribute('contenteditable', isReadonly ? 'false' : 'true');
    this.#viewerEl.setAttribute('aria-readonly', isReadonly ? 'true' : 'false');
    isReadonly ? this.#viewerEl.setAttribute('tabindex', '0') : this.#viewerEl.removeAttribute('tabindex');
  }

  #syncThemeIcon() {
    if (!this.#themeBtn) return;
    const isDark = (this.getAttribute('jv-theme') || '').toLowerCase() === 'dark';
    this.#themeBtn.innerHTML = isDark ? JsonViewer.#ICONS.sun : JsonViewer.#ICONS.moon;
  }
  #computeFoldBlocks(text) {
    const blocks = new Array();
    const stack = new Array();
    let line = 0;
    let lineStart = 0;

    const scanLine = (start, end, lineNum) => {
      let str = false;
      let esc = false;
      for (let i = start; i < end; i++) {
        const ch = text[i];
        if (esc) { esc = false; continue; }
        if (ch === '\\' && str) { esc = true; continue; }
        if (ch === '"') { str = !str; continue; }
        if (str) continue;

        if (ch === '{' || ch === '[') {
          stack.push({ startOffset: i, startLine: lineNum, char: ch });
        } else if (ch === '}' || ch === ']') {
          const open = stack.pop();
          if (open) {
            const validPair = (open.char === '{' && ch === '}') || (open.char === '[' && ch === ']');
            if (validPair && i > open.startOffset + 1) {
              blocks.push({ startOffset: open.startOffset, endOffset: i + 1, startLine: open.startLine, endLine: lineNum });
            }
          }
        }
      }
      return str;
    };

    for (let i = 0; i <= text.length; i++) {
      if (i === text.length || text[i] === '\n') {
        const stackSnapshot = stack.slice();
        const blocksBeforeLine = blocks.length;
        const unclosedQuote = scanLine(lineStart, i, line);

        if (unclosedQuote) {
          stack.length = 0;
          stack.push(...stackSnapshot);
          blocks.length = blocksBeforeLine;
          const lastQuote = text.lastIndexOf('"', i - 1);
          if (lastQuote >= lineStart) {
            scanLine(lineStart, lastQuote, line);
            scanLine(lastQuote + 1, i, line);
          }
        }

        line++;
        lineStart = i + 1;
      }
    }

    return blocks.sort((a, b) => a.startOffset - b.startOffset);
  }

  #filterTopBlocks(blocks) {
    const top = new Array();
    let lastEnd = -1;
    for (const b of blocks) {
      if (b.startOffset >= lastEnd) {
        top.push(b);
        lastEnd = b.endOffset;
      }
    }
    return top;
  }

  #getActiveTopFolds() {
    if (!this.hasAttribute('jv-foldable') || this.#folded.size === 0) return new Array();
    return this.#filterTopBlocks(this.#foldBlocks.filter((b) => this.#folded.has(b.startOffset)));
  }

  #toggleFoldLine(lineIdx) {
    if (!this.hasAttribute('jv-foldable')) return;
    const topLineBlocks = this.#filterTopBlocks(this.#foldBlocks.filter((b) => b.startLine === lineIdx));
    if (!topLineBlocks.length) return;

    const caret = this.#getCaretOffset();
    let nextCaret = null;

    const foldedOnLine = topLineBlocks.filter((b) => this.#folded.has(b.startOffset));
    if (foldedOnLine.length > 0) {
      for (const b of foldedOnLine) this.#folded.delete(b.startOffset);
    } else {
      for (const b of topLineBlocks) {
        this.#folded.add(b.startOffset);
        if (caret !== null && caret > b.startOffset && caret <= b.endOffset) {
          nextCaret = b.startOffset;
        }
      }
    }

    if (this.#history[this.#historyIdx]) {
      this.#history[this.#historyIdx].folded = new Set(this.#folded);
    }
    this.#renderHighlighted(this.value, false);
    if (nextCaret !== null) this.#setCaretOffset(nextCaret);
  }

  #syncGutterHeights() {
    if (!this.hasAttribute('jv-foldable') || !this.#viewerEl || !this.#foldGutterEl) return;
    const foldSlots = this.#foldGutterEl.querySelectorAll('.fold-slot');
    if (!this.hasAttribute('jv-word-wrap')) {
      for (const slot of foldSlots) if (slot.style.height) slot.style.height = '';
      return;
    }
    const heights = this.#lineEls.map((el) => el.offsetHeight);
    for (let i = 0; i < foldSlots.length; i++) {
      const h = heights[i] ? `${heights[i]}px` : '';
      if (foldSlots[i].style.height !== h) foldSlots[i].style.height = h;
    }
  }

  #syncSelectedFolds() {
    if (!this.#viewerEl || this.#folded.size === 0) return;
    const badges = this.#viewerEl.querySelectorAll('.fold-placeholder');
    if (!badges.length) return;

    const range = this.#getSelectionRange();
    if (!range || range.collapsed || !this.#viewerEl.contains(range.commonAncestorContainer)) {
      for (const b of badges) b.classList.remove('selected');
      return;
    }

    const start = this.#getOffset(range.startContainer, range.startOffset, false);
    const end = this.#getOffset(range.endContainer, range.endOffset, true);
    if (start === null || end === null || start === end) {
      for (const b of badges) b.classList.remove('selected');
      return;
    }

    for (const b of badges) {
      const fStart = parseInt(b.dataset.foldStart, 10);
      const fEnd = parseInt(b.dataset.foldEnd, 10);
      b.classList.toggle('selected', fStart < end && fEnd > start);
    }
  }

  #getSelectionRange() {
    const sel = this.shadowRoot.getSelection ? this.shadowRoot.getSelection() : window.getSelection();
    if (!sel) return null;
    if (sel.getComposedRanges) {
      try {
        const composed = sel.getComposedRanges({ shadowRoots: [this.shadowRoot] });
        if (composed && composed.length > 0) {
          const r = document.createRange();
          r.setStart(composed[0].startContainer, composed[0].startOffset);
          r.setEnd(composed[0].endContainer, composed[0].endOffset);
          return r;
        }
      } catch {}
    }
    return sel.rangeCount > 0 ? sel.getRangeAt(0) : null;
  }

  #getOffset(targetNode, targetOffset, isEnd = false) {
    if (!targetNode || !this.#viewerEl.contains(targetNode)) return null;
    const lines = this.#lineEls;
    const realLen = (s) => s.replace(/\u200B/g, '').length;

    const getLineStart = (idx) => (idx < this.#lineStarts.length ? this.#lineStarts[idx] : this.#cachedValue.length);

    if (targetNode === this.#viewerEl) {
      if (targetOffset >= lines.length) return this.#cachedValue.length;
      return Math.min(getLineStart(targetOffset), this.#cachedValue.length);
    }

    for (let i = 0; i < lines.length; i++) {
      const lineEl = lines[i];
      if (!lineEl.contains(targetNode)) continue;

      if (targetNode === lineEl) {
        if (targetOffset === 0) return getLineStart(i);
        for (let next = i + 1; next < lines.length; next++) {
          if (!lines[next].classList.contains('folded-hidden')) {
            return getLineStart(next) - 1;
          }
        }
        return this.#cachedValue.length;
      }

      const contentEl = lineEl.querySelector('.line-content') || lineEl;
      let offset = getLineStart(i);

      const walk = (node) => {
        if (node === targetNode) {
          if (node.nodeType === 3) {
            offset += realLen(node.nodeValue.slice(0, targetOffset));
            return true;
          }
          const kids = node.childNodes;
          const limit = Math.min(targetOffset, kids.length);
          for (let k = 0; k < limit; k++) {
            const child = kids[k];
            if (child.nodeType === 1 && child.classList.contains('fold-placeholder')) {
              offset = parseInt(child.dataset.foldEnd, 10);
            } else {
              offset += realLen(child.textContent);
            }
          }
          return true;
        }
        if (node.nodeType === 1 && node.classList.contains('fold-placeholder')) {
          const fStart = parseInt(node.dataset.foldStart, 10);
          const fEnd = parseInt(node.dataset.foldEnd, 10);
          if (node.contains(targetNode)) {
            offset = isEnd ? fEnd : fStart;
            return true;
          }
          offset = fEnd;
          return false;
        }
        if (node.nodeType === 3) {
          offset += realLen(node.nodeValue);
          return false;
        }
        for (const child of node.childNodes) {
          if (walk(child)) return true;
        }
        return false;
      };

      walk(contentEl);
      return offset;
    }
    return null;
  }

  #getCaretOffset() {
    const range = this.#getSelectionRange();
    return range ? this.#getOffset(range.startContainer, range.startOffset, false) : null;
  }

  #setCaretOffset(offset) {
    if (offset === null) return;
    const sel = this.shadowRoot.getSelection ? this.shadowRoot.getSelection() : window.getSelection();
    if (!sel) return;

    const val = this.#cachedValue;
    if (offset > 0 && offset < val.length) {
      const prev = val.charCodeAt(offset - 1);
      const curr = val.charCodeAt(offset);
      if (prev >= 0xD800 && prev <= 0xDBFF && curr >= 0xDC00 && curr <= 0xDFFF) {
        offset++;
      }
    }

    const activeFolds = this.#getActiveTopFolds();
    const hitFold = activeFolds.find((f) => offset >= f.startOffset && offset <= f.endOffset);
    if (hitFold) {
      const badge = this.#viewerEl.querySelector(`.fold-placeholder[data-fold-start="${hitFold.startOffset}"]`);
      if (badge) {
        const r = document.createRange();
        if (offset === hitFold.startOffset) {
          const prev = badge.previousSibling;
          if (prev && prev.nodeType === 3) r.setStart(prev, Math.max(0, prev.nodeValue.length - 1));
          else r.setStartBefore(badge);
        } else {
          const next = badge.nextSibling;
          if (next && next.nodeType === 3) r.setStart(next, Math.min(1, next.nodeValue.length));
          else r.setStartAfter(badge);
        }
        r.collapse(true);
        sel.removeAllRanges();
        sel.addRange(r);
        return;
      }
    }

    const lines = this.#lineEls;
    const starts = this.#lineStarts;
    if (!lines.length) return;

    let lo = 0;
    let hi = starts.length - 1;
    let targetLineIdx = 0;
    while (lo <= hi) {
      const mid = (lo + hi) >> 1;
      if (starts[mid] <= offset) {
        targetLineIdx = mid;
        lo = mid + 1;
      } else {
        hi = mid - 1;
      }
    }

    for (let i = targetLineIdx; i < lines.length; i++) {
      const lineStart = starts[i] ?? 0;
      const lineEnd = (i + 1 < starts.length) ? starts[i + 1] - 1 : val.length;
      if (offset <= lineEnd || i === lines.length - 1) {
        if (lines[i].classList.contains('folded-hidden')) continue;
        const contentEl = lines[i].querySelector('.line-content') || lines[i];
        if (!val) {
          const r = document.createRange();
          r.setStart(contentEl, 0);
          r.collapse(true);
          sel.removeAllRanges();
          sel.addRange(r);
          return;
        }

        let cur = lineStart;
        const place = (node) => {
          if (node.nodeType === 1 && node.classList.contains('fold-placeholder')) {
            const fStart = parseInt(node.dataset.foldStart, 10);
            const fEnd = parseInt(node.dataset.foldEnd, 10);
            if (offset <= fStart) {
              const r = document.createRange();
              const prev = node.previousSibling;
              if (prev && prev.nodeType === 3) r.setStart(prev, Math.max(0, prev.nodeValue.length - 1));
              else r.setStartBefore(node);
              r.collapse(true);
              sel.removeAllRanges();
              sel.addRange(r);
              return true;
            }
            if (offset <= fEnd) {
              const r = document.createRange();
              const next = node.nextSibling;
              if (next && next.nodeType === 3) r.setStart(next, Math.min(1, next.nodeValue.length));
              else r.setStartAfter(node);
              r.collapse(true);
              sel.removeAllRanges();
              sel.addRange(r);
              return true;
            }
            cur = fEnd;
            return false;
          }
          if (node.nodeType === 3) {
            const raw = node.nodeValue;
            const cleanLen = raw.replace(/\u200B/g, '').length;
            if (cur + cleanLen >= offset) {
              const targetClean = Math.max(0, Math.min(offset - cur, cleanLen));
              let domIdx = 0;
              let seenClean = 0;
              while (domIdx < raw.length && seenClean < targetClean) {
                if (raw[domIdx] !== '\u200B') seenClean++;
                domIdx++;
              }
              const r = document.createRange();
              r.setStart(node, domIdx);
              r.collapse(true);
              sel.removeAllRanges();
              sel.addRange(r);
              return true;
            }
            cur += cleanLen;
            return false;
          }
          for (const child of node.childNodes) {
            if (place(child)) return true;
          }
          return false;
        };

        if (!place(contentEl)) {
          const r = document.createRange();
          r.selectNodeContents(contentEl);
          r.collapse(false);
          sel.removeAllRanges();
          sel.addRange(r);
        }
        return;
      }
    }
  }

  #getErrorLine(text, errMessage) {
    const lineMatch = errMessage.match(/line (\d+)/i);
    if (lineMatch) return Math.max(0, parseInt(lineMatch[1], 10) - 1);

    const posMatch = errMessage.match(/position (\d+)/i);
    if (posMatch) return text.slice(0, parseInt(posMatch[1], 10)).split('\n').length - 1;

    const ctxMatch = errMessage.match(/,\s*(?:\.\.\.)?"([^"]+)"(?:\.\.\.)?\s+is not valid JSON/i);
    if (ctxMatch && ctxMatch[1]) {
      const snippet = ctxMatch[1];
      const normalizedText = text.replace(/\s+/g, ' ');
      const normalizedSnippet = snippet.replace(/\s+/g, ' ').trim();
      if (normalizedSnippet.length >= 3) {
        const firstIdx = normalizedText.indexOf(normalizedSnippet);
        if (firstIdx !== -1 && normalizedText.indexOf(normalizedSnippet, firstIdx + 1) === -1) {
          let normPos = 0;
          let rawIdx = 0;
          let inSpace = false;
          while (rawIdx < text.length && normPos < firstIdx) {
            if (/\s/.test(text[rawIdx])) {
              if (!inSpace) { normPos++; inSpace = true; }
            } else {
              normPos++;
              inSpace = false;
            }
            rawIdx++;
          }
          const tokMatch = errMessage.match(/Unexpected token '([^']+)'/i);
          if (tokMatch) {
            const tokPos = text.indexOf(tokMatch[1], rawIdx);
            if (tokPos !== -1 && tokPos <= rawIdx + snippet.length + 10) {
              return text.slice(0, tokPos).split('\n').length - 1;
            }
          }
          return text.slice(0, rawIdx).split('\n').length - 1;
        }
      }
    }

    const lines = text.split('\n');
    const stack = new Array();
    for (let i = 0; i < lines.length; i++) {
      let inStr = false;
      let esc = false;
      const line = lines[i];
      for (let c = 0; c < line.length; c++) {
        const ch = line[c];
        if (esc) { esc = false; continue; }
        if (ch === '\\' && inStr) { esc = true; continue; }
        if (ch === '"') { inStr = !inStr; continue; }
        if (inStr) continue;

        if (ch === '{' || ch === '[') {
          stack.push({ char: ch, line: i });
        } else if (ch === '}' || ch === ']') {
          const open = stack.pop();
          if (!open || (open.char === '{' && ch !== '}') || (open.char === '[' && ch !== ']')) {
            return i;
          }
        } else if (!/[\s:,0-9\-+.eEtfn]/.test(ch)) {
          return i;
        }
      }
      if (inStr) return i;
    }

    if (stack.length > 0) return stack[stack.length - 1].line;

    for (let i = lines.length - 1; i >= 0; i--) {
      if (lines[i].trim()) return i;
    }
    return 0;
  }

  #highlightFragment(str) {
    const esc = (s) =>
      s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
    const tokenRegex =
      /("(\\u[a-zA-Z0-9]{4}|\\[^u]|[^\\"])*"(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d+)?(?:[eE][+\-]?\d+)?)/g;
    let colored = '';
    let lastIdx = 0;
    let m;

    while ((m = tokenRegex.exec(str)) !== null) {
      if (m.index > lastIdx) colored += esc(str.slice(lastIdx, m.index));
      const tok = m[0];
      const cls = tok.startsWith('"')
        ? (tok.endsWith(':') ? 'tok-key' : 'tok-str')
        : (/^(true|false|null)$/.test(tok) ? 'tok-bool' : 'tok-num');
      colored += `<span class="${cls}">${esc(tok)}</span>`;
      lastIdx = m.index + tok.length;
    }
    if (lastIdx < str.length) colored += esc(str.slice(lastIdx));
    return colored;
  }
  #renderHighlighted(text, preserveCaret) {
    this.#cachedValue = text;
    const offset = preserveCaret ? this.#getCaretOffset() : null;
    const lines = text ? text.split('\n') : [''];

    const digits = Math.max(2, String(lines.length).length);
    this.style.setProperty('--gutter-w', `${digits * 8.5 + 17}px`);

    const isFoldable = this.hasAttribute('jv-foldable');
    this.#foldBlocks = isFoldable ? this.#computeFoldBlocks(text) : new Array();

    const activeFolds = isFoldable ? this.#getActiveTopFolds() : new Array();
    const hiddenLines = new Set();
    for (const f of activeFolds) {
      for (let l = f.startLine + 1; l <= f.endLine; l++) hiddenLines.add(l);
    }

    const lineStarts = new Array();
    let pos = 0;
    for (let i = 0; i < lines.length; i++) {
      lineStarts.push(pos);
      pos += lines[i].length + 1;
    }
    this.#lineStarts = lineStarts;

    const htmlLines = new Array();
    const foldSlots = new Array();
    let fIdx = 0;

    for (let idx = 0; idx < lines.length; idx++) {
      const lineStart = lineStarts[idx];
      const lineEnd = lineStart + lines[idx].length;
      const lineNum = idx + 1;
      const hasFoldedErr =
        this.#errorLine !== null &&
        activeFolds.some((f) => f.startLine === idx && this.#errorLine > f.startLine && this.#errorLine <= f.endLine);
      const errCls = (idx === this.#errorLine || hasFoldedErr) ? ' err-line' : '';

      const isHidden = hiddenLines.has(idx);
      const hiddenCls = isHidden ? ' folded-hidden' : '';

      let lineHtml = '';
      if (!isHidden) {
        let cursor = lineStart;
        let curLineEnd = lineEnd;
        while (fIdx < activeFolds.length && activeFolds[fIdx].startOffset <= curLineEnd) {
          const f = activeFolds[fIdx];
          if (f.startOffset > cursor) {
            lineHtml += this.#highlightFragment(text.slice(cursor, f.startOffset));
          }
          lineHtml += `\u200B<span class="fold-placeholder" contenteditable="false" data-fold-start="${f.startOffset}" data-fold-end="${f.endOffset}">...</span>\u200B`;
          cursor = f.endOffset;
          curLineEnd = lineStarts[f.endLine] + lines[f.endLine].length;
          fIdx++;
        }
        if (cursor < curLineEnd) {
          lineHtml += this.#highlightFragment(text.slice(cursor, curLineEnd));
        }
      }

      htmlLines.push(`<div class="code-line${errCls}${hiddenCls}" data-line-num="${lineNum}"><span class="line-content">${lineHtml || '<br>'}</span></div>`);

      if (isFoldable) {
        const lineBlocks = this.#foldBlocks.filter((b) => b.startLine === idx);
        const hasFoldedOnLine = activeFolds.some((f) => f.startLine === idx);
        let sign = '';
        if (lineBlocks.length > 0 && !isHidden) {
          const char = hasFoldedOnLine ? '+' : '−';
          const label = `${hasFoldedOnLine ? 'Expand' : 'Collapse'} line ${lineNum}`;
          sign = `<span class="fold-btn" role="button" aria-label="${label}" data-line="${idx}">${char}</span>`;
        }
        foldSlots.push(`<div class="fold-slot${hiddenCls}" data-line-num="${lineNum}">${sign}</div>`);
      }
    }

    this.#viewerEl.innerHTML = htmlLines.join('');
    this.#foldGutterEl.innerHTML = isFoldable ? foldSlots.join('') : '';
    this.#syncGutterHeights();
    if (preserveCaret) this.#setCaretOffset(offset);
    this.#syncSelectedFolds();
  }

  #parse(raw = this.value) {
    try {
      return { ok: true, data: JSON.parse(raw) };
    } catch (error) {
      return { ok: false, error };
    }
  }

  #scheduleAutoValidate() {
    clearTimeout(this.#autoTimer);
    this.#autoTimer = setTimeout(() => {
      this.#autoValidate();
    }, 500);
  }

  #autoValidate() {
    clearTimeout(this.#statusTimer);
    const raw = this.value;
    if (!raw.trim()) {
      this.#setStatus();
      return false;
    }
    const res = this.#parse(raw);
    res.ok ? this.#setStatus() : this.#setStatus('error', res.error.message);
    return res.ok;
  }

  #setStatus(type = null, message = '') {
    clearTimeout(this.#statusTimer);

    if (this.#viewerEl) {
      let nextErrLine = type === 'error' ? this.#getErrorLine(this.value, message) : null;
      const fold = nextErrLine !== null && this.#getActiveTopFolds().find((f) => nextErrLine > f.startLine && nextErrLine <= f.endLine);
      if (fold) nextErrLine = fold.startLine;

      if (this.#errorLine !== nextErrLine) {
        const lines = this.#lineEls;
        if (this.#errorLine !== null && lines[this.#errorLine]) lines[this.#errorLine].classList.remove('err-line');
        this.#errorLine = nextErrLine;
        if (this.#errorLine !== null && lines[this.#errorLine]) lines[this.#errorLine].classList.add('err-line');
      }
    }

    if (this.#validateBtn) {
      this.#validateBtn.classList.toggle('fail', type === 'error');
      this.#validateBtn.classList.toggle('success', type === 'ok');
      const title = type === 'error' ? `Invalid JSON: ${message}` : (type === 'ok' ? 'Valid JSON' : 'Validate');
      this.#validateBtn.title = title;
      this.#validateBtn.setAttribute('aria-label', title);
    }

    if (this.#statusEl) {
      this.#statusEl.textContent = message;
      this.#statusEl.className = type ? `status-bar visible ${type}` : 'status-bar';
    }
  }

  #transform(space) {
    if (this.#readonly) return false;
    clearTimeout(this.#autoTimer);
    const raw = this.value.trim();
    if (!raw) {
      this.#setStatus();
      return true;
    }
    const res = this.#parse(raw);
    if (!res.ok) {
      this.#setStatus('error', res.error.message);
      return false;
    }
    this.#applyText(JSON.stringify(res.data, null, space), { caret: 0, history: 'push', validate: 'now', scroll: false });
    return true;
  }
}

if (!customElements.get('json-viewer')) {
  customElements.define('json-viewer', JsonViewer);
}

