// Sharpen's code editor: a textarea for input with a highlighted copy drawn underneath.
// Highlighting runs here, in the page, so typing stays instant; C# only hears about changes
// after a short pause.
(function () {
  'use strict';

  const KEYWORDS = new Set([
    'abstract', 'as', 'base', 'bool', 'break', 'byte', 'case', 'catch', 'char', 'checked', 'class', 'const',
    'continue', 'decimal', 'default', 'delegate', 'do', 'double', 'else', 'enum', 'event', 'explicit', 'extern',
    'false', 'finally', 'fixed', 'float', 'for', 'foreach', 'goto', 'if', 'implicit', 'in', 'int', 'interface',
    'internal', 'is', 'lock', 'long', 'namespace', 'new', 'null', 'object', 'operator', 'out', 'override',
    'params', 'private', 'protected', 'public', 'readonly', 'ref', 'return', 'sbyte', 'sealed', 'short',
    'sizeof', 'stackalloc', 'static', 'string', 'struct', 'switch', 'this', 'throw', 'true', 'try', 'typeof',
    'uint', 'ulong', 'unchecked', 'unsafe', 'ushort', 'using', 'virtual', 'void', 'volatile', 'while',
    'add', 'and', 'async', 'await', 'by', 'closed', 'descending', 'ascending', 'dynamic', 'equals', 'extension',
    'field', 'file', 'from', 'get', 'global', 'group', 'init', 'into', 'join', 'let', 'nameof', 'nint', 'not',
    'nuint', 'on', 'or', 'orderby', 'partial', 'record', 'remove', 'required', 'scoped', 'select', 'set',
    'union', 'value', 'var', 'when', 'where', 'with', 'yield'
  ]);

  const TOKEN = new RegExp([
    /(\/\/[^\n]*)/.source,                                   // 1 line comment
    /(\/\*[\s\S]*?(?:\*\/|(?![\s\S])))/.source,             // 2 block comment
    /(\$*"""[\s\S]*?(?:"""|(?![\s\S])))/.source,            // 3 raw string
    /((?:\$@|@\$|@)"(?:[^"]|"")*"?)/.source,               // 4 verbatim string
    /(\$?"(?:[^"\\\n]|\\.)*"?)/.source,                     // 5 string
    /('(?:[^'\\\n]|\\.)*'?)/.source,                        // 6 char
    /(\b(?:0[xX][0-9a-fA-F_]+|0[bB][01_]+|\d[\d_]*(?:\.\d[\d_]*)?(?:[eE][+-]?\d+)?)[fFdDmMuUlL]*)/.source, // 7 number
    /((?:^|(?<=\n))[ \t]*#[a-z]+[^\n]*)/.source,            // 8 preprocessor line
    /(@?[A-Za-z_][A-Za-z0-9_]*)/.source                     // 9 identifier
  ].join('|'), 'g');

  const NOTIFY_DELAY = 400;
  const COMPLETE_DELAY = 120;
  const HINT_DELAY = 150;
  const INFO_DELAY = 500;
  const INDENT = '    ';
  const BRACKETS = { '(': ')', '[': ']', '{': '}' };
  const OPENERS = { ')': '(', ']': '[', '}': '{' };
  // Typing one of these adds its partner (see autoClose).
  const PAIRS = { '(': ')', '[': ']', '{': '}', '"': '"', "'": "'" };
  const IDENT_CHAR = /[A-Za-z0-9_]/;
  const KIND_GLYPHS = {
    local: 'L', parameter: 'A', field: 'F', property: 'P', method: 'M', event: 'E', enummember: 'V',
    constant: 'C', class: 'C', struct: 'S', interface: 'I', enum: 'E', delegate: 'D', typeparameter: 'T',
    namespace: 'N', keyword: 'K', snippet: '#'
  };

  // Snippets show among the suggestions: pick "for" and a whole for loop appears, with the caret where the first
  // thing goes. $0 marks that place; NAME becomes the name of the class the caret is in.
  const SNIPPETS = [
    { label: 'cw', detail: 'Console.WriteLine(…);', body: 'Console.WriteLine($0);' },
    { label: 'if', detail: 'if block', body: 'if ($0)\n{\n    \n}' },
    { label: 'else', detail: 'else block', body: 'else\n{\n    $0\n}' },
    { label: 'for', detail: 'for loop', body: 'for (var i = 0; i < $0; i++)\n{\n    \n}' },
    { label: 'foreach', detail: 'foreach loop', body: 'foreach (var item in $0)\n{\n    \n}' },
    { label: 'while', detail: 'while loop', body: 'while ($0)\n{\n    \n}' },
    { label: 'switch', detail: 'switch with cases', body: 'switch ($0)\n{\n    case :\n        break;\n    default:\n        break;\n}' },
    { label: 'try', detail: 'try and catch', body: 'try\n{\n    $0\n}\ncatch (Exception exception)\n{\n    Console.WriteLine(exception.Message);\n}' },
    { label: 'class', detail: 'class', body: 'class $0\n{\n    \n}' },
    { label: 'ctor', detail: 'constructor', body: 'public NAME($0)\n{\n    \n}' },
    { label: 'prop', detail: 'property', body: 'public int $0 { get; set; }' },
    { label: 'fact', detail: 'test', body: '[Fact]\npublic void $0()\n{\n    \n}' },
    { label: 'mono', detail: 'Sharpen Engine script', body: 'class $0 : MonoBehaviour\n{\n    void Start()\n    {\n    }\n\n    void Update()\n    {\n    }\n}' }
  ].map(function (s) { return { label: s.label, kind: 'snippet', detail: s.detail, body: s.body, snippet: true }; });
  const editors = new Set();

  function escapeHtml(text) {
    return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
  }

  function escapeAttribute(text) {
    return escapeHtml(text).replace(/"/g, '&quot;');
  }

  function previousWord(code, index) {
    let i = index - 1;
    while (i >= 0 && /\s/.test(code[i])) i--;
    const end = i + 1;
    while (i >= 0 && /[A-Za-z0-9_]/.test(code[i])) i--;
    return { char: end > 0 ? code[end - 1] : '', word: code.slice(i + 1, end) };
  }

  function classifyIdentifier(code, index, word) {
    const verbatim = word.startsWith('@');
    const bare = verbatim ? word.slice(1) : word;
    if (!verbatim && KEYWORDS.has(bare)) return 'tk-keyword';

    const before = previousWord(code, index);
    if (before.word === 'new' || before.word === 'class' || before.word === 'record' || before.word === 'struct'
      || before.word === 'interface' || before.word === 'enum') {
      return 'tk-type';
    }

    const after = code.slice(index + word.length, index + word.length + 80);
    if (/^\s*(?:<[\w\s,<>?\[\]]*>)?\s*\(/.test(after)) return 'tk-method';
    if (before.char === '.') return /^[A-Z]/.test(bare) ? 'tk-member' : null;
    return /^[A-Z]/.test(bare) ? 'tk-type' : null;
  }

  function highlight(code) {
    return spansHtml(code, scanTokens(code, 0, null).tokens, 0, code.length);
  }

  // ----- Colouring, a line at a time -----
  // The coloured copy is a span per line, so typing redraws only the lines it changed. A token can run over several
  // lines (block comments, verbatim and raw strings), and a word's colour depends on what comes near it, so after an
  // edit the tokens are worked out again from a little before it until they line up with the old ones again.

  // How far after a word can change its colour: classifyIdentifier looks this far ahead for a "(".
  const LOOK_AHEAD = 80;

  // The tokens from an offset on, each { start, end, cls }. Stops early when stop(token, found) says the rest are
  // known, and says which token it stopped at.
  function scanTokens(code, from, stop) {
    const tokens = [];
    let match;
    TOKEN.lastIndex = from;
    while ((match = TOKEN.exec(code)) !== null) {
      const text = match[0];
      if (text.length === 0) {
        TOKEN.lastIndex++;
        continue;
      }
      const token = { start: match.index, end: match.index + text.length, cls: tokenClass(code, match) };
      if (stop && stop(token, tokens)) return { tokens: tokens, stoppedAt: token };
      tokens.push(token);
    }
    return { tokens: tokens, stoppedAt: null };
  }

  function tokenClass(code, match) {
    if (match[1] || match[2]) return 'tk-comment';
    if (match[3] || match[4] || match[5] || match[6]) return 'tk-string';
    if (match[7]) return 'tk-number';
    if (match[8]) return 'tk-preproc';
    return classifyIdentifier(code, match.index, match[0]);
  }

  // The first token that ends after an offset: the one it's in, or the next.
  function firstTokenEndingAfter(tokens, offset) {
    let low = 0;
    let high = tokens.length;
    while (low < high) {
      const middle = (low + high) >> 1;
      if (tokens[middle].end > offset) high = middle;
      else low = middle + 1;
    }
    return low;
  }

  // The text between two offsets as HTML, each token in its colour, including the parts of tokens that run past them.
  function spansHtml(code, tokens, from, to) {
    let html = '';
    let at = from;
    for (let i = firstTokenEndingAfter(tokens, from); i < tokens.length && tokens[i].start < to; i++) {
      const token = tokens[i];
      const start = Math.max(token.start, from);
      const end = Math.min(token.end, to);
      if (start > at) html += escapeHtml(code.slice(at, start));
      const text = escapeHtml(code.slice(start, end));
      html += token.cls ? '<span class="' + token.cls + '">' + text + '</span>' : text;
      at = end;
    }
    return html + escapeHtml(code.slice(at, to));
  }

  // Lines of the text, from its line firstLine (0-based) to lastLine, as HTML, each line in a span of its own that
  // ends with its line break, except the text's last line.
  function linesHtml(code, tokens, firstLine, lastLine) {
    const html = [];
    let start = offsetOfLine(code, firstLine + 1);
    for (let line = firstLine; line <= lastLine; line++) {
      const next = code.indexOf('\n', start);
      const end = next < 0 ? code.length : next;
      html.push('<span>' + spansHtml(code, tokens, start, end) + (next < 0 ? '' : '\n') + '</span>');
      start = end + 1;
    }
    return html;
  }

  function countLines(code, from, to) {
    let lines = 0;
    for (let i = code.indexOf('\n', from); i !== -1 && i < to; i = code.indexOf('\n', i + 1)) lines++;
    return lines;
  }

  // What colouring the text anew needs after an edit: the tokens now, and the HTML for the lines that changed, which
  // replace the old ones from firstLine to oldLastLine. Plain text has no tokens, so only the edited lines change.
  function recolour(painted, code, plain) {
    const before = painted.text;
    const shorter = Math.min(before.length, code.length);
    let start = 0;
    while (start < shorter && before.charCodeAt(start) === code.charCodeAt(start)) start++;
    let same = 0;
    while (same < shorter - start && before.charCodeAt(before.length - 1 - same) === code.charCodeAt(code.length - 1 - same)) same++;
    const oldEnd = before.length - same;
    const newEnd = code.length - same;
    const shift = code.length - before.length;

    let tokens = painted.tokens;
    let from = start;
    let settled = newEnd;
    if (!plain) {
      // Tokens that end well before the edit stay as they were; the rest are worked out again until one lines up
      // with an old token after the edit, with the token before it after the edit too, so its colour is settled.
      const kept = firstTokenEndingAfter(painted.tokens, Math.max(0, start - LOOK_AHEAD));
      from = Math.max(0, start - LOOK_AHEAD);
      if (kept < painted.tokens.length) from = Math.min(from, painted.tokens[kept].start);
      let resume = -1;
      const scan = scanTokens(code, from, function (token, found) {
        if (token.start < newEnd + LOOK_AHEAD || found.length === 0 || found[found.length - 1].start < newEnd) return false;
        const twin = firstTokenEndingAfter(painted.tokens, token.start - shift);
        const old = painted.tokens[twin];
        if (!old || old.start !== token.start - shift || old.end - old.start !== token.end - token.start || old.cls !== token.cls) return false;
        resume = twin;
        return true;
      });
      // The old tokens after that are moved along by what the edit added or took away; the old list goes after this.
      const rest = resume < 0 ? [] : painted.tokens.slice(resume);
      if (shift !== 0) rest.forEach(function (token) { token.start += shift; token.end += shift; });
      tokens = painted.tokens.slice(0, kept).concat(scan.tokens, rest);
      settled = rest.length > 0 ? rest[0].start : code.length;
    } else {
      tokens = [];
    }

    const firstLine = countLines(code, 0, Math.min(from, start));
    const lastLine = countLines(code, 0, settled);
    const addedLines = countLines(code, start, newEnd) - countLines(before, start, oldEnd);
    return {
      painted: { text: code, plain: plain, tokens: tokens },
      firstLine: firstLine,
      oldLastLine: lastLine - addedLines,
      lines: linesHtml(code, tokens, firstLine, lastLine)
    };
  }

  // Draws the coloured copy of the text: all of it the first time, then only the lines each edit changed.
  function paint(state) {
    const code = state.textarea.value;
    const plain = state.language === 'text';
    const painted = state.painted;
    if (painted && painted.text === code && painted.plain === plain) return;

    if (!painted || painted.plain !== plain) {
      const tokens = plain ? [] : scanTokens(code, 0, null).tokens;
      state.painted = { text: code, plain: plain, tokens: tokens };
      state.code.innerHTML = linesHtml(code, tokens, 0, countLines(code, 0, code.length)).join('') + '\n ';
      state.lineNodes = Array.from(state.code.children);
      return;
    }

    const change = recolour(painted, code, plain);
    const template = document.createElement('template');
    template.innerHTML = change.lines.join('');
    const fresh = Array.from(template.content.children);
    const following = state.lineNodes[change.oldLastLine + 1] || state.code.lastChild;
    state.lineNodes.slice(change.firstLine, change.oldLastLine + 1).forEach(function (node) { node.remove(); });
    state.code.insertBefore(template.content, following);
    state.lineNodes.splice.apply(state.lineNodes, [change.firstLine, change.oldLastLine - change.firstLine + 1].concat(fresh));
    state.painted = change.painted;
  }

  // Whether an offset is inside a string or a comment, where brackets and names don't count.
  function isQuiet(state, offset) {
    paint(state);
    const tokens = state.painted.tokens;
    const i = firstTokenEndingAfter(tokens, offset);
    return i < tokens.length && tokens[i].start <= offset && (tokens[i].cls === 'tk-comment' || tokens[i].cls === 'tk-string');
  }

  function lineStart(text, index) {
    return text.lastIndexOf('\n', index - 1) + 1;
  }

  function insertText(textarea, text) {
    textarea.focus();
    // execCommand keeps the browser's undo history intact; setRangeText is the fallback.
    if (!document.execCommand || !document.execCommand('insertText', false, text)) {
      textarea.setRangeText(text, textarea.selectionStart, textarea.selectionEnd, 'end');
      textarea.dispatchEvent(new Event('input', { bubbles: true }));
    }
  }

  function create(host, dotnet, text, options) {
    host.innerHTML =
      '<div class="ce">' +
      '<div class="ce-gutter" aria-hidden="true"><div class="ce-gutter-inner"></div></div>' +
      '<div class="ce-body">' +
      '<pre class="ce-highlight" aria-hidden="true"><code></code></pre>' +
      '<div class="ce-matches" aria-hidden="true"><div class="ce-matches-inner ce-stop-layer"></div></div>' +
      '<div class="ce-matches" aria-hidden="true"><div class="ce-matches-inner"></div></div>' +
      '<div class="ce-matches" aria-hidden="true"><div class="ce-matches-inner ce-brackets"></div></div>' +
      '<textarea class="ce-input" spellcheck="false" autocapitalize="off" autocomplete="off" autocorrect="off" wrap="off" aria-label="Code"></textarea>' +
      '<span class="ce-measure" aria-hidden="true">00000000000000000000</span>' +
      '<div class="ce-complete" role="listbox" aria-label="Suggestions" hidden></div>' +
      '<div class="ce-hint" role="status" hidden></div>' +
      '<div class="ce-info" role="status" hidden></div>' +
      '</div></div>';

    const state = {
      dotnet: dotnet,
      host: host,
      textarea: host.querySelector('.ce-input'),
      matches: host.querySelector('.ce-matches-inner:not(.ce-brackets):not(.ce-stop-layer)'),
      stopLayer: host.querySelector('.ce-stop-layer'),
      // Breakpoints by line, each with its condition ('' for none), set by tapping the line numbers, and the line the
      // debugger has stopped at (0 for none).
      breakpoints: new Map(),
      canBreak: !!(options && options.breakpoints),
      stopLine: 0,
      brackets: host.querySelector('.ce-brackets'),
      // The text as last coloured, with its tokens, and the span for each line (see paint).
      painted: null,
      lineNodes: [],
      find: null,
      definitions: !!(options && options.definitions),
      code: host.querySelector('.ce-highlight code'),
      gutter: host.querySelector('.ce-gutter-inner'),
      body: host.querySelector('.ce-body'),
      measure: host.querySelector('.ce-measure'),
      popup: host.querySelector('.ce-complete'),
      completions: !!(options && options.completions),
      hint: host.querySelector('.ce-hint'),
      hints: !!(options && options.hints),
      hintHelp: null,
      hintTimer: 0,
      hintSeq: 0,
      info: host.querySelector('.ce-info'),
      infos: !!(options && options.infos),
      // The name the card is about, shown or on its way: { start, end }.
      infoName: null,
      infoTimer: 0,
      infoSeq: 0,
      tidy: !!(options && options.tidy),
      // 'csharp' (code), 'json' (coloured like code, no suggestions) or 'text' (plain).
      language: (options && options.language) || 'csharp',
      completion: null,
      completeTimer: 0,
      completeSeq: 0,
      suppressComplete: false,
      composing: false,
      markers: new Map(),
      timer: 0,
      dirty: false,
      lineCount: 0
    };
    host.__sharpenEditor = state;
    editors.add(state);

    const textarea = state.textarea;
    textarea.value = text || '';
    textarea.setSelectionRange(0, 0);
    textarea.readOnly = !!(options && options.readOnly);

    state.onInput = function () {
      hideInfo(state);
      shiftBreakpoints(state);
      render(state);
      caretChanged(state);
      const typed = state.textarea.value[state.textarea.selectionStart - 1];
      if (isHintOpen(state) || typed === '(' || typed === ',') scheduleHint(state);
      if (isFindOpen(state)) refreshFind(state);
      scheduleNotify(state);
      if (state.suppressComplete) {
        state.suppressComplete = false;
        hidePopup(state);
      } else if (wantsCompletion(state)) {
        filterPopup(state, false);
        scheduleComplete(state);
      } else {
        hidePopup(state);
      }
    };
    state.onScroll = function () {
      hideInfo(state);
      syncScroll(state);
      positionPopup(state);
      positionHint(state);
    };
    state.onBeforeInput = function (event) { handleBeforeInput(state, event); };
    state.onKeyDown = function (event) { handleKeyDown(state, event); };
    state.onCaretMoved = function () {
      hideInfo(state);
      filterPopup(state, false);
      caretChanged(state);
      if (isHintOpen(state)) scheduleHint(state);
    };
    // Ctrl+click on a name goes to where it's declared, as in an IDE.
    state.onDefinitionClick = function (event) {
      if (state.definitions && (event.ctrlKey || event.metaKey) && state.dotnet) {
        state.dotnet.invokeMethodAsync('RequestDefinition', state.textarea.selectionStart).catch(function () { });
      }
    };
    state.onCompositionStart = function () { state.composing = true; };
    state.onCompositionEnd = function () { state.composing = false; };
    state.onPopupPointerDown = function (event) { event.preventDefault(); };
    state.onPopupClick = function (event) {
      const item = event.target.closest('.ce-item');
      if (item) accept(state, parseInt(item.dataset.index, 10));
    };
    state.onHintClick = function (event) {
      const step = event.target.closest('.ce-hint-step');
      if (step) showOtherSignature(state, parseInt(step.dataset.step, 10));
    };
    // Resting the mouse on a name shows what it is.
    state.onPointerMove = function (event) {
      if (event.pointerType !== 'mouse' || event.buttons || !canDescribe(state)) return;
      const offset = offsetAtPoint(state, event.clientX, event.clientY);
      const name = offset < 0 ? null : nameAt(state, offset);
      if (name && state.infoName && name.start === state.infoName.start) return;
      hideInfo(state);
      if (!name) return;
      state.infoName = name;
      state.infoTimer = setTimeout(function () { requestInfo(state, name, false); }, INFO_DELAY);
    };
    state.onPointerLeave = function (event) {
      if (event.pointerType !== 'mouse' || state.info.contains(event.relatedTarget)) return;
      if (event.relatedTarget !== state.textarea) hideInfo(state);
    };
    state.onInfoClick = function () { hideInfo(state); };
    // A right-click on a PC opens Sharpen's own menu for the code. Outside the selection, it moves the caret first,
    // as in Visual Studio, so the menu acts on what was clicked.
    state.onContextMenu = function (event) {
      if (!desktopMode || !state.dotnet || !(options && options.contextMenu)) return;
      event.preventDefault();
      hideOverlays(state);
      const textarea = state.textarea;
      const offset = offsetAtPoint(state, event.clientX, event.clientY, true);
      if (offset < textarea.selectionStart || offset > textarea.selectionEnd) {
        textarea.setSelectionRange(offset, offset);
        caretChanged(state);
      }
      textarea.focus();
      state.dotnet.invokeMethodAsync('OpenContextMenu', event.clientX, event.clientY, window.innerWidth, window.innerHeight,
        textarea.selectionEnd > textarea.selectionStart).catch(function () { });
    };
    state.onGutterClick = function (event) {
      const number = event.target.closest('.ce-ln');
      if (number && canBreak(state)) toggleBreakpoint(state, parseInt(number.dataset.line, 10));
    };

    textarea.addEventListener('input', state.onInput);
    textarea.addEventListener('scroll', state.onScroll);
    textarea.addEventListener('beforeinput', state.onBeforeInput);
    textarea.addEventListener('keydown', state.onKeyDown);
    textarea.addEventListener('click', state.onCaretMoved);
    textarea.addEventListener('keyup', state.onCaretMoved);
    textarea.addEventListener('mouseup', state.onCaretMoved);
    textarea.addEventListener('click', state.onDefinitionClick);
    textarea.addEventListener('compositionstart', state.onCompositionStart);
    textarea.addEventListener('compositionend', state.onCompositionEnd);
    textarea.addEventListener('pointermove', state.onPointerMove);
    textarea.addEventListener('contextmenu', state.onContextMenu);
    textarea.addEventListener('pointerleave', state.onPointerLeave);
    // Keep the keyboard open while a suggestion is tapped.
    state.popup.addEventListener('pointerdown', state.onPopupPointerDown);
    state.popup.addEventListener('mousedown', state.onPopupPointerDown);
    state.popup.addEventListener('click', state.onPopupClick);
    state.hint.addEventListener('pointerdown', state.onPopupPointerDown);
    state.hint.addEventListener('mousedown', state.onPopupPointerDown);
    state.hint.addEventListener('click', state.onHintClick);
    state.info.addEventListener('pointerdown', state.onPopupPointerDown);
    state.info.addEventListener('mousedown', state.onPopupPointerDown);
    state.info.addEventListener('click', state.onInfoClick);
    state.info.addEventListener('pointerleave', state.onPointerLeave);
    state.gutter.parentElement.addEventListener('click', state.onGutterClick);
    if (state.canBreak) state.gutter.parentElement.classList.add('breakable');
    render(state);
  }

  function handleKeyDown(state, event) {
    if (isInfoOpen(state)) {
      hideInfo(state);
      if (event.key === 'Escape') {
        event.preventDefault();
        return;
      }
    }
    if ((event.ctrlKey || event.metaKey) && !event.altKey && event.key === '/') {
      event.preventDefault();
      if (!state.textarea.readOnly) editLines(state, toggleComment);
      return;
    }
    if (event.ctrlKey || event.altKey || event.metaKey) return;
    const open = isPopupOpen(state);
    if (open && (event.key === 'ArrowDown' || event.key === 'ArrowUp')) {
      event.preventDefault();
      const c = state.completion;
      const step = event.key === 'ArrowDown' ? 1 : -1;
      c.selected = (c.selected + step + c.shown.length) % c.shown.length;
      renderPopup(state);
      return;
    }
    if (open && event.key === 'Escape') {
      event.preventDefault();
      hidePopup(state);
      return;
    }
    if (event.key === 'Escape' && isHintOpen(state)) {
      event.preventDefault();
      hideHint(state);
      return;
    }
    if (event.key === 'Escape' && isFindOpen(state)) {
      event.preventDefault();
      closeFind(state);
      return;
    }
    if (event.key === 'Tab') {
      event.preventDefault();
      if (event.shiftKey) {
        if (!state.textarea.readOnly) editLines(state, outdent);
      } else {
        tab(state);
      }
    }
  }

  function tab(state) {
    const textarea = state.textarea;
    if (textarea.readOnly) return;
    if (isPopupOpen(state) && accept(state, state.completion.selected)) return;
    const selected = textarea.value.slice(textarea.selectionStart, textarea.selectionEnd);
    if (selected.includes('\n')) {
      editLines(state, indent);
    } else {
      insertText(textarea, INDENT);
    }
  }

  // ----- Whole-line edits: indent, outdent, comment -----

  function indent(lines) {
    return lines.map(function (line) { return line.trim() ? INDENT + line : line; });
  }

  function outdent(lines) {
    return lines.map(function (line) { return line.replace(/^(?: {1,4}|\t)/, ''); });
  }

  // Comments out the lines at their shared indentation, or uncomments them if they're all comments already.
  function toggleComment(lines) {
    const code = lines.filter(function (line) { return line.trim(); });
    if (code.length === 0) return lines;
    if (code.every(function (line) { return /^\s*\/\//.test(line); })) {
      return lines.map(function (line) { return line.replace(/^(\s*)\/\/ ?/, '$1'); });
    }
    const column = Math.min.apply(null, code.map(function (line) { return line.match(/^\s*/)[0].length; }));
    return lines.map(function (line) { return line.trim() ? line.slice(0, column) + '// ' + line.slice(column) : line; });
  }

  // Rewrites every line the selection touches as one undoable edit. A bare caret stays put on its line;
  // a selection grows to cover the whole lines, so the edit can be repeated.
  function editLines(state, transform) {
    const textarea = state.textarea;
    const value = textarea.value;
    const selectionStart = textarea.selectionStart;
    const selectionEnd = textarea.selectionEnd;
    const start = lineStart(value, selectionStart);
    // A selection that ends at the very start of a line doesn't include that line.
    const last = selectionEnd > selectionStart && value[selectionEnd - 1] === '\n' ? selectionEnd - 1 : selectionEnd;
    const newline = value.indexOf('\n', last);
    const end = newline === -1 ? value.length : newline;
    const before = value.slice(start, end);
    const after = transform(before.split('\n')).join('\n');
    if (after === before) return;

    state.suppressComplete = true;
    textarea.setSelectionRange(start, end);
    insertText(textarea, after);
    if (selectionStart === selectionEnd) {
      const caret = Math.max(start, selectionStart + after.length - before.length);
      textarea.setSelectionRange(caret, caret);
    } else {
      textarea.setSelectionRange(start, start + after.length);
    }
    caretChanged(state);
  }

  // ----- Caret position, for the desktop status bar, and the brackets beside it -----

  function caretChanged(state) {
    markBrackets(state);
    const label = state.caretLabel;
    if (!label) return;
    const textarea = state.textarea;
    const before = textarea.value.slice(0, textarea.selectionStart);
    const line = before.split('\n').length;
    const column = textarea.selectionStart - lineStart(before, before.length) + 1;
    const selected = textarea.selectionEnd - textarea.selectionStart;
    label.textContent = 'Ln ' + line + ', Col ' + column + (selected > 0 ? ' (' + selected + ' selected)' : '');
  }

  function handleBeforeInput(state, event) {
    const textarea = state.textarea;
    if (textarea.readOnly) return;
    const value = textarea.value;
    const start = textarea.selectionStart;

    if (event.inputType === 'insertLineBreak' || event.inputType === 'insertParagraph') {
      event.preventDefault();
      const lineText = value.slice(lineStart(value, start), start);
      const indent = (lineText.match(/^[ \t]*/) || [''])[0];
      const opensBlock = /[{(\[]\s*$/.test(lineText);
      const closesNext = /^\s*[})\]]/.test(value.slice(start, value.indexOf('\n', start) === -1 ? value.length : value.indexOf('\n', start)));
      if (opensBlock && closesNext) {
        insertText(textarea, '\n' + indent + INDENT + '\n' + indent);
        const caret = textarea.selectionStart - indent.length - 1;
        textarea.setSelectionRange(caret, caret);
      } else {
        insertText(textarea, '\n' + indent + (opensBlock ? INDENT : ''));
      }
      return;
    }

    if (event.inputType === 'insertText' && !state.composing && state.language !== 'text'
      && (typeOver(state, event.data) || autoClose(state, event.data))) {
      event.preventDefault();
      caretChanged(state);
      return;
    }

    if (event.inputType === 'deleteContentBackward' && !state.composing && state.language !== 'text' && deletePair(state)) {
      event.preventDefault();
      return;
    }

    if (event.inputType === 'insertText' && event.data === '}') {
      const lineText = value.slice(lineStart(value, start), start);
      if (/^[ \t]+$/.test(lineText) && lineText.length >= INDENT.length && textarea.selectionEnd === start) {
        event.preventDefault();
        textarea.setSelectionRange(start - INDENT.length, start);
        insertText(textarea, '}');
      }
    }
  }

  // ----- Brackets and quotes in pairs -----

  // Typing a closing bracket, or the quote that ends a string, in front of the same character steps over it.
  function typeOver(state, typed) {
    const textarea = state.textarea;
    const value = textarea.value;
    const start = textarea.selectionStart;
    if (textarea.selectionEnd !== start || value[start] !== typed) return false;
    const endsString = (typed === '"' || typed === "'") && insideQuotes(value.slice(lineStart(value, start), start), typed);
    if (!(typed in OPENERS) && !endsString) return false;
    textarea.setSelectionRange(start + 1, start + 1);
    return true;
  }

  // Typing an opening bracket or quote adds its partner after the caret, or around the selection. A pair is only added
  // where nothing would run into it, and a quote only where a string could start: not straight after a letter or
  // digit (an apostrophe), not in a string already, and not in a comment.
  function autoClose(state, typed) {
    const closer = PAIRS[typed];
    if (!closer) return false;
    const textarea = state.textarea;
    const value = textarea.value;
    const start = textarea.selectionStart;
    const end = textarea.selectionEnd;
    const lineBefore = value.slice(lineStart(value, start), start);
    if (/\/\//.test(lineBefore)) return false;
    if (end > start) {
      const selected = value.slice(start, end);
      insertText(textarea, typed + selected + closer);
      textarea.setSelectionRange(start + 1, start + 1 + selected.length);
      return true;
    }
    if (start < value.length && !/[\s)\]};,]/.test(value[start])) return false;
    if (closer === typed && (/[\w"'\\]$/.test(lineBefore) || insideQuotes(lineBefore, typed))) return false;
    insertText(textarea, typed + closer);
    textarea.setSelectionRange(start + 1, start + 1);
    return true;
  }

  // Backspace between an empty pair, like (|) or "|", removes both halves.
  function deletePair(state) {
    const textarea = state.textarea;
    const value = textarea.value;
    const start = textarea.selectionStart;
    if (textarea.selectionEnd !== start || start === 0 || PAIRS[value[start - 1]] !== value[start]) return false;
    textarea.setSelectionRange(start - 1, start + 1);
    textarea.focus();
    if (!document.execCommand || !document.execCommand('delete')) {
      textarea.setRangeText('', start - 1, start + 1, 'end');
      textarea.dispatchEvent(new Event('input', { bubbles: true }));
    }
    return true;
  }

  // Whether the text so far on a line has an unclosed quote: an odd number of them, not counting escaped ones.
  function insideQuotes(lineBefore, quote) {
    let count = 0;
    for (let i = 0; i < lineBefore.length; i++) {
      if (lineBefore[i] === '\\') i++;
      else if (lineBefore[i] === quote) count++;
    }
    return count % 2 === 1;
  }

  // With the caret beside a bracket, it and its partner are outlined. Brackets in strings and comments don't count.
  function markBrackets(state) {
    const textarea = state.textarea;
    const caret = textarea.selectionStart;
    const pair = state.language !== 'text' && textarea.selectionEnd === caret ? matchingPair(state, caret) : null;
    state.brackets.innerHTML = pair ? bracketMark(state, pair[0]) + bracketMark(state, pair[1]) : '';
  }

  function matchingPair(state, caret) {
    const value = state.textarea.value;
    const quiet = function (offset) { return isQuiet(state, offset); };
    for (const at of [caret - 1, caret]) {
      if (at < 0 || at >= value.length || quiet(at) || !(value[at] in BRACKETS || value[at] in OPENERS)) continue;
      const partner = partnerOf(value, quiet, at);
      if (partner >= 0) return [at, partner];
    }
    return null;
  }

  function partnerOf(value, quiet, from) {
    const self = value[from];
    const step = self in BRACKETS ? 1 : -1;
    const partner = step === 1 ? BRACKETS[self] : OPENERS[self];
    let depth = 0;
    for (let i = from; i >= 0 && i < value.length; i += step) {
      if (quiet(i)) continue;
      if (value[i] === self) depth++;
      else if (value[i] === partner && --depth === 0) return i;
    }
    return -1;
  }

  function bracketMark(state, offset) {
    const m = metrics(state);
    const value = state.textarea.value;
    const column = visualColumn(value.slice(lineStart(value, offset), offset));
    return '<span class="ce-bracket" style="left:' + (m.padLeft + column * m.charWidth) + 'px;top:' + (m.padTop + lineOf(value, offset) * m.line) +
      'px;width:' + m.charWidth + 'px;height:' + m.line + 'px"></span>';
  }

  // The 0-based line an offset is on.
  function lineOf(value, offset) {
    let line = 0;
    for (let i = value.indexOf('\n'); i !== -1 && i < offset; i = value.indexOf('\n', i + 1)) line++;
    return line;
  }

  // ----- Parameter hints -----
  // Inside a call's brackets, a strip above the line shows what goes in them, with the parameter being typed in bold.
  // With several ways to call it, arrows step through them.

  function isHintOpen(state) {
    return !state.hint.hidden && !!state.hintHelp;
  }

  function scheduleHint(state) {
    if (!state.hints || !state.dotnet) return;
    clearTimeout(state.hintTimer);
    state.hintTimer = setTimeout(function () { requestHint(state); }, HINT_DELAY);
  }

  function requestHint(state) {
    const textarea = state.textarea;
    const seq = ++state.hintSeq;
    if (textarea.selectionStart !== textarea.selectionEnd) {
      hideHint(state);
      return;
    }
    state.dotnet.invokeMethodAsync('RequestHints', textarea.value, textarea.selectionStart)
      .then(function (result) {
        if (seq !== state.hintSeq || !state.dotnet) return;
        if (!result || !result.signatures || result.signatures.length === 0) {
          hideHint(state);
          return;
        }
        // A way of calling it the learner picked with the arrows stays picked while they type the same call.
        const previous = state.hintHelp;
        const kept = previous && previous.picked && previous.signatures.length === result.signatures.length
          && previous.signatures[0].prefix === result.signatures[0].prefix;
        state.hintHelp = {
          signatures: result.signatures,
          parameter: result.activeParameter,
          shown: kept ? previous.shown : result.activeSignature,
          picked: kept
        };
        renderHint(state);
      })
      .catch(function () { });
  }

  function showOtherSignature(state, step) {
    const help = state.hintHelp;
    if (!help) return;
    help.shown = (help.shown + step + help.signatures.length) % help.signatures.length;
    help.picked = true;
    renderHint(state);
  }

  function renderHint(state) {
    const help = state.hintHelp;
    const signature = help.signatures[help.shown];
    const parameters = signature.parameters;
    // Every argument past the last parameter goes into a params one.
    const last = parameters.length - 1;
    const active = help.parameter > last && last >= 0 && parameters[last].startsWith('params ') ? last : help.parameter;
    let html = '';
    if (help.signatures.length > 1) {
      html += '<button type="button" class="ce-hint-step" data-step="-1" aria-label="Previous way to call it">‹</button>' +
        '<span class="ce-hint-count">' + (help.shown + 1) + '/' + help.signatures.length + '</span>' +
        '<button type="button" class="ce-hint-step" data-step="1" aria-label="Next way to call it">›</button>';
    }
    html += '<span class="ce-hint-text">' + escapeHtml(signature.prefix) +
      parameters.map(function (p, i) { return i === active ? '<b>' + escapeHtml(p) + '</b>' : escapeHtml(p); }).join(', ') +
      escapeHtml(signature.suffix) + '</span>';
    state.hint.innerHTML = html;
    state.hint.hidden = false;
    positionHint(state);
  }

  // Above the caret's line, so it never covers the suggestions below it; below only when there's no room above.
  function positionHint(state) {
    if (!isHintOpen(state)) return;
    const textarea = state.textarea;
    const m = metrics(state);
    const lineTop = m.padTop + lineOf(textarea.value, textarea.selectionStart) * m.line - textarea.scrollTop;
    const hint = state.hint;
    hint.style.maxWidth = (state.body.clientWidth - 8) + 'px';
    const above = lineTop - hint.offsetHeight - 4;
    hint.style.left = '4px';
    hint.style.top = (above >= 0 ? above : lineTop + m.line + 4) + 'px';
  }

  function hideHint(state) {
    clearTimeout(state.hintTimer);
    state.hintSeq++;
    state.hintHelp = null;
    if (!state.hint.hidden) {
      state.hint.hidden = true;
      state.hint.innerHTML = '';
    }
  }

  // ----- What a name is -----
  // A card under a name says what kind of thing it is, how it's written, where it's declared and its doc comment.
  // It comes from resting the mouse on the name, or from the info key for the name at the caret.

  function isInfoOpen(state) {
    return !state.info.hidden;
  }

  function canDescribe(state) {
    return state.infos && !!state.dotnet && state.language === 'csharp';
  }

  // The name with a character at the offset, as { start, end }, or null for anything else: a number, a string, a comment.
  function nameAt(state, offset) {
    const value = state.textarea.value;
    if (!IDENT_CHAR.test(value[offset] || '') || isQuiet(state, offset)) return null;
    const word = wordAt(value, offset);
    return /[0-9]/.test(value[word.start]) ? null : { start: word.start, end: word.end };
  }

  // The offset of the character under a point on the screen, or -1 when there's none. With toLineEnd, a point past
  // the end of a line, or below the last, gives the end of that line instead.
  function offsetAtPoint(state, clientX, clientY, toLineEnd) {
    const textarea = state.textarea;
    const m = metrics(state);
    const box = textarea.getBoundingClientRect();
    const lineIndex = Math.floor((clientY - box.top + textarea.scrollTop - m.padTop) / m.line);
    const column = (clientX - box.left + textarea.scrollLeft - m.padLeft) / m.charWidth;
    const lines = textarea.value.split('\n');
    if (toLineEnd && lineIndex >= lines.length) return textarea.value.length;
    if (lineIndex < 0 || lineIndex >= lines.length || column < 0) return toLineEnd ? offsetOfLine(textarea.value, Math.max(lineIndex, 0) + 1) : -1;
    let start = 0;
    for (let i = 0; i < lineIndex; i++) start += lines[i].length + 1;
    const line = lines[lineIndex];
    let visual = 0;
    for (let i = 0; i < line.length; i++) {
      visual += columnsOf(line[i], visual);
      if (column < visual) return start + i;
    }
    return toLineEnd ? start + line.length : -1;
  }

  // For the info key: the name the caret is in or just after.
  function showInfoAtCaret(state) {
    if (!canDescribe(state)) return;
    const textarea = state.textarea;
    const caret = textarea.selectionStart;
    const name = nameAt(state, caret) || nameAt(state, caret - 1);
    hidePopup(state);
    hideInfo(state);
    if (name) {
      state.infoName = name;
      requestInfo(state, name, true);
    } else {
      renderInfo(state, '<p class="ce-info-summary">Put the cursor on a name to see what it is.</p>', caret);
    }
  }

  function requestInfo(state, name, asked) {
    const seq = ++state.infoSeq;
    const value = state.textarea.value;
    state.dotnet.invokeMethodAsync('RequestInfo', value, name.start)
      .then(function (card) {
        if (seq !== state.infoSeq || !state.dotnet) return;
        if (card) {
          renderInfo(state, cardHtml(card), name.start);
        } else if (asked) {
          renderInfo(state, '<p class="ce-info-summary">' + unknownName(value.slice(name.start, name.end)) + '</p>', name.start);
        } else {
          hideInfo(state);
        }
      })
      .catch(function () { });
  }

  function cardHtml(card) {
    return '<div class="ce-info-kind">' + escapeHtml(card.kind) + '</div>' +
      '<code class="ce-info-signature">' + highlight(card.signature) + '</code>' +
      (card.summary ? '<p class="ce-info-summary">' + escapeHtml(card.summary) + '</p>' : '') +
      '<div class="ce-info-where">' + escapeHtml(card.where) + '</div>';
  }

  function unknownName(word) {
    const name = '<code>' + escapeHtml(word) + '</code>';
    return KEYWORDS.has(word)
      ? name + ' is a C# keyword: a word with a fixed meaning in the language.'
      : 'C# doesn\'t know what ' + name + ' is yet. Check the spelling, or that it\'s declared.';
  }

  function renderInfo(state, html, offset) {
    state.info.innerHTML = html;
    state.info.hidden = false;
    positionInfo(state, offset);
  }

  // Under the name's line and lined up with it; above the line when there's no room below.
  function positionInfo(state, offset) {
    const textarea = state.textarea;
    const value = textarea.value;
    const m = metrics(state);
    const lineStart = value.lastIndexOf('\n', offset - 1) + 1;
    const x = m.padLeft + visualColumn(value.slice(lineStart, offset)) * m.charWidth - textarea.scrollLeft;
    const lineTop = m.padTop + lineOf(value, offset) * m.line - textarea.scrollTop;
    const info = state.info;
    const left = Math.max(4, Math.min(x, state.body.clientWidth - info.offsetWidth - 4));
    let top = lineTop + m.line + 4;
    if (top + info.offsetHeight > state.body.clientHeight - 4 && lineTop - info.offsetHeight - 4 >= 0) {
      top = lineTop - info.offsetHeight - 4;
    }
    info.style.left = left + 'px';
    info.style.top = top + 'px';
  }

  function hideInfo(state) {
    clearTimeout(state.infoTimer);
    state.infoSeq++;
    state.infoName = null;
    if (!state.info.hidden) {
      state.info.hidden = true;
      state.info.innerHTML = '';
    }
  }

  // Suggestions, parameter hints and the name card: everything that floats over the text.
  function hideOverlays(state) {
    hidePopup(state);
    hideHint(state);
    hideInfo(state);
  }

  // ----- Breakpoints and the debugger's stop -----

  // Breakpoints go on code, not data files.
  function canBreak(state) {
    return state.canBreak && state.language === 'csharp';
  }

  function toggleBreakpoint(state, line) {
    if (state.breakpoints.has(line)) {
      state.breakpoints.delete(line);
    } else {
      state.breakpoints.set(line, '');
    }
    breakpointsChanged(state, true);
  }

  // Breakpoints stay with their lines as lines are added or removed above them, and go with a line that's deleted.
  function shiftBreakpoints(state) {
    if (state.breakpoints.size === 0) return;
    const textarea = state.textarea;
    const delta = textarea.value.split('\n').length - state.lineCount;
    if (delta === 0) return;
    const caretLine = lineOf(textarea.value, textarea.selectionStart) + 1;
    const anchor = delta > 0 ? caretLine - delta : caretLine;
    const shifted = new Map();
    state.breakpoints.forEach(function (condition, line) {
      if (line <= anchor) {
        shifted.set(line, condition);
      } else if (delta > 0 || line > anchor - delta) {
        shifted.set(line + delta, condition);
      }
    });
    state.breakpoints = shifted;
    breakpointsChanged(state, false);
  }

  // toggled: by a tap or F9, rather than moving with the lines around it.
  function breakpointsChanged(state, toggled) {
    state.markersChanged = true;
    render(state);
    if (state.dotnet) {
      const breakpoints = Array.from(state.breakpoints, function (entry) { return { line: entry[0], condition: entry[1] || null }; });
      state.dotnet.invokeMethodAsync('BreakpointsChanged', breakpoints, toggled).catch(function () { });
    }
  }

  // A band across the line the debugger stopped at, scrolled into view.
  function showStop(state, line) {
    state.stopLine = line;
    state.markersChanged = true;
    render(state);
    if (line <= 0) {
      state.stopLayer.innerHTML = '';
      return;
    }
    const m = metrics(state);
    state.stopLayer.innerHTML = '<div class="ce-stop-band" style="top:' + (m.padTop + (line - 1) * m.line) + 'px;height:' + m.line + 'px"></div>';
    reveal(state, offsetOfLine(state.textarea.value, line));
  }

  // Where a 1-based line starts in the text; past the end, where the last line starts.
  function offsetOfLine(value, line) {
    let offset = 0;
    for (let i = 1; i < line; i++) {
      const next = value.indexOf('\n', offset);
      if (next < 0) break;
      offset = next + 1;
    }
    return offset;
  }

  function render(state) {
    const value = state.textarea.value;
    paint(state);

    const lines = countLines(value, 0, value.length) + 1;
    if (lines !== state.lineCount || state.markersChanged) {
      state.lineCount = lines;
      state.markersChanged = false;
      let html = '';
      for (let i = 1; i <= lines; i++) {
        const marker = state.markers.get(i);
        html += '<div class="ce-ln' + (marker ? (marker === 'error' ? ' err' : ' warn') : '') +
          (state.breakpoints.has(i) ? (state.breakpoints.get(i) ? ' bp bp-if' : ' bp') : '') + (state.stopLine === i ? ' stop' : '') +
          '" data-line="' + i + '"' + (state.breakpoints.get(i) ? ' title="Stops when ' + escapeAttribute(state.breakpoints.get(i)) + '"' : '') + '>' + i + '</div>';
      }
      state.gutter.innerHTML = html;
    }
    syncScroll(state);
  }

  function syncScroll(state) {
    const textarea = state.textarea;
    // The layers under the text move rather than scroll: the text box's scroll bars make it scroll further than they
    // could, which hid the end of a long line under the bar.
    const shift = 'translate(' + (-textarea.scrollLeft) + 'px,' + (-textarea.scrollTop) + 'px)';
    state.code.style.transform = shift;
    state.gutter.style.transform = 'translateY(' + (-textarea.scrollTop) + 'px)';
    state.matches.style.transform = shift;
    state.brackets.style.transform = shift;
    state.stopLayer.style.transform = 'translateY(' + (-textarea.scrollTop) + 'px)';
  }

  // Scrolls so the text at an offset is in view, about a third of the way down.
  function reveal(state, offset) {
    const textarea = state.textarea;
    const value = textarea.value;
    const m = metrics(state);
    const before = value.slice(0, offset);
    const line = before.split('\n').length - 1;
    const top = line * m.line;
    if (top < textarea.scrollTop || top + m.line > textarea.scrollTop + textarea.clientHeight) {
      textarea.scrollTop = Math.max(0, top - textarea.clientHeight / 3);
    }
    const left = visualColumn(before.slice(lineStart(before, before.length))) * m.charWidth;
    if (left < textarea.scrollLeft || left + m.charWidth * 4 > textarea.scrollLeft + textarea.clientWidth) {
      textarea.scrollLeft = Math.max(0, left - textarea.clientWidth / 2);
    }
    syncScroll(state);
  }

  function scheduleNotify(state) {
    state.dirty = true;
    clearTimeout(state.timer);
    state.timer = setTimeout(function () { notify(state); }, NOTIFY_DELAY);
  }

  function notify(state) {
    if (!state.dirty) return;
    state.dirty = false;
    clearTimeout(state.timer);
    state.dotnet.invokeMethodAsync('OnTextChanged', state.textarea.value).catch(function () { });
  }

  function get(host) {
    const state = host && host.__sharpenEditor;
    if (!state) throw new Error('Sharpen editor is not attached to this element.');
    return state;
  }

  function history(state, command) {
    if (state.textarea.readOnly) return;
    hidePopup(state);
    state.textarea.focus();
    // The browser's own undo stack: every edit Sharpen makes goes through execCommand, so it's complete.
    document.execCommand(command);
  }

  // ----- Measuring -----

  function metrics(state) {
    const style = getComputedStyle(state.textarea);
    const fontKey = style.fontSize + '|' + style.fontFamily;
    if (state.fontKey !== fontKey) {
      state.fontKey = fontKey;
      state.charWidth = state.measure.getBoundingClientRect().width / 20 || 8;
    }
    return {
      line: parseFloat(style.lineHeight) || 20,
      padLeft: parseFloat(style.paddingLeft) || 0,
      padTop: parseFloat(style.paddingTop) || 0,
      charWidth: state.charWidth
    };
  }

  function visualColumn(lineText) {
    let column = 0;
    for (let i = 0; i < lineText.length; i++) column += columnsOf(lineText[i], column);
    return column;
  }

  // How many columns a character takes up at a column: a tab reaches the next multiple of 4.
  function columnsOf(character, column) {
    return character === '\t' ? 4 - (column % 4) : 1;
  }

  // ----- Find and replace -----
  // A small bar in the editor's corner. Matches are marked on a layer between the coloured code and the textarea,
  // placed with the same measurements as the suggestions, so they line up with the text exactly.

  const MAX_MARKS = 1000;

  function escapeRegExp(text) {
    return text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  }

  function findBar(state) {
    if (state.find) return state.find;
    const bar = document.createElement('div');
    bar.className = 'ce-find';
    bar.hidden = true;
    bar.innerHTML =
      '<div class="ce-find-row">' +
      '<input class="ce-find-input" placeholder="Find" aria-label="Find" spellcheck="false" autocomplete="off" autocapitalize="off">' +
      '<span class="ce-find-count" aria-live="polite"></span>' +
      '<button type="button" class="ce-find-button" data-action="case" title="Match case" aria-pressed="false">Aa</button>' +
      '<button type="button" class="ce-find-button" data-action="previous" title="Previous match (Shift+Enter)" aria-label="Previous match">&#8593;</button>' +
      '<button type="button" class="ce-find-button" data-action="next" title="Next match (Enter)" aria-label="Next match">&#8595;</button>' +
      '<button type="button" class="ce-find-button" data-action="close" title="Close (Esc)" aria-label="Close">&#10005;</button>' +
      '</div>' +
      '<div class="ce-find-row ce-replace-row">' +
      '<input class="ce-find-input" placeholder="Replace with" aria-label="Replace with" spellcheck="false" autocomplete="off" autocapitalize="off">' +
      '<button type="button" class="ce-find-button wide" data-action="replace" title="Replace this match (Enter)">Replace</button>' +
      '<button type="button" class="ce-find-button wide" data-action="replaceAll" title="Replace every match">All</button>' +
      '</div>';
    state.host.querySelector('.ce').appendChild(bar);

    const inputs = bar.querySelectorAll('input');
    const find = { bar: bar, query: inputs[0], replacement: inputs[1], count: bar.querySelector('.ce-find-count'), matchCase: false, current: -1 };
    state.find = find;

    find.query.addEventListener('input', function () { findStep(state, 1, true); });
    find.query.addEventListener('keydown', function (event) {
      if (event.key === 'Enter') {
        event.preventDefault();
        findStep(state, event.shiftKey ? -1 : 1, false);
      } else if (event.key === 'Escape') {
        event.preventDefault();
        closeFind(state);
      }
    });
    find.replacement.addEventListener('keydown', function (event) {
      if (event.key === 'Enter') {
        event.preventDefault();
        replaceOne(state);
      } else if (event.key === 'Escape') {
        event.preventDefault();
        closeFind(state);
      }
    });
    bar.addEventListener('click', function (event) {
      const button = event.target.closest('button');
      if (!button) return;
      switch (button.dataset.action) {
        case 'case':
          find.matchCase = !find.matchCase;
          button.setAttribute('aria-pressed', String(find.matchCase));
          findStep(state, 1, true);
          break;
        case 'previous': findStep(state, -1, false); break;
        case 'next': findStep(state, 1, false); break;
        case 'replace': replaceOne(state); break;
        case 'replaceAll': replaceAll(state); break;
        case 'close': closeFind(state); break;
      }
    });
    return find;
  }

  function isFindOpen(state) {
    return !!state.find && !state.find.bar.hidden;
  }

  function openFind(state, withReplace) {
    const find = findBar(state);
    const textarea = state.textarea;
    const selected = textarea.value.slice(textarea.selectionStart, textarea.selectionEnd);
    if (selected && selected.indexOf('\n') < 0) find.query.value = selected;
    find.bar.hidden = false;
    find.bar.classList.toggle('with-replace', !!withReplace);
    hidePopup(state);
    find.query.focus();
    find.query.select();
    findStep(state, 1, true);
  }

  function closeFind(state) {
    if (!isFindOpen(state)) return;
    state.find.bar.hidden = true;
    state.matches.innerHTML = '';
    state.textarea.focus();
  }

  function searchPattern(find) {
    return new RegExp(escapeRegExp(find.query.value), find.matchCase ? 'g' : 'gi');
  }

  // Where the search text appears, as offsets into the code.
  function findMatches(state) {
    const find = state.find;
    if (!find.query.value) return [];
    const pattern = searchPattern(find);
    const found = [];
    let match;
    while ((match = pattern.exec(state.textarea.value)) !== null) found.push(match.index);
    return found;
  }

  // Selects the next (or previous) match after the selection, wrapping round at the end.
  // fromStart searches from the start of the selection, so typing in the box grows the same match.
  function findStep(state, direction, fromStart) {
    const find = state.find;
    const textarea = state.textarea;
    const found = findMatches(state);
    const length = find.query.value.length;
    find.current = -1;
    if (found.length > 0) {
      const anchor = fromStart || direction < 0 ? textarea.selectionStart : textarea.selectionEnd;
      let index = -1;
      if (direction > 0) {
        index = found.findIndex(function (at) { return at >= anchor; });
        if (index < 0) index = 0;
      } else {
        for (let i = found.length - 1; i >= 0 && index < 0; i--) if (found[i] < anchor) index = i;
        if (index < 0) index = found.length - 1;
      }
      find.current = index;
      textarea.setSelectionRange(found[index], found[index] + length);
      reveal(state, found[index]);
      caretChanged(state);
    }
    showMatches(state, found, length);
  }

  // After an edit: marks the matches again, keeping the current one if the selection is still on it.
  function refreshFind(state) {
    const find = state.find;
    const found = findMatches(state);
    const textarea = state.textarea;
    const length = find.query.value.length;
    find.current = textarea.selectionEnd - textarea.selectionStart === length ? found.indexOf(textarea.selectionStart) : -1;
    showMatches(state, found, length);
  }

  function showMatches(state, found, length) {
    const find = state.find;
    find.count.textContent = !find.query.value ? '' : found.length === 0 ? 'No results'
      : (find.current >= 0 ? (find.current + 1) + ' of ' : '') + found.length;
    const m = metrics(state);
    const value = state.textarea.value;
    let html = '';
    let line = 0;
    let start = 0;
    let nextBreak = value.indexOf('\n');
    const shown = Math.min(found.length, MAX_MARKS);
    for (let i = 0; i < shown; i++) {
      const at = found[i];
      while (nextBreak !== -1 && nextBreak < at) {
        line++;
        start = nextBreak + 1;
        nextBreak = value.indexOf('\n', start);
      }
      const column = visualColumn(value.slice(start, at));
      const width = Math.max(1, visualColumn(value.slice(start, at + length)) - column) * m.charWidth;
      html += '<span class="ce-mark' + (i === find.current ? ' current' : '') + '" style="left:' + (m.padLeft + column * m.charWidth) +
        'px;top:' + (m.padTop + line * m.line) + 'px;width:' + width + 'px;height:' + m.line + 'px"></span>';
    }
    state.matches.innerHTML = html;
  }

  function replaceOne(state) {
    const find = state.find;
    const textarea = state.textarea;
    if (textarea.readOnly || !find.query.value) return;
    const selected = textarea.value.slice(textarea.selectionStart, textarea.selectionEnd);
    const query = find.query.value;
    const onMatch = find.matchCase ? selected === query : selected.toLowerCase() === query.toLowerCase();
    if (onMatch) {
      state.suppressComplete = true;
      insertText(textarea, find.replacement.value);
      find.replacement.focus();
    }
    findStep(state, 1, false);
  }

  // Every match at once, as a single edit that one undo takes back.
  function replaceAll(state) {
    const find = state.find;
    const textarea = state.textarea;
    if (textarea.readOnly || !find.query.value) return;
    const count = findMatches(state).length;
    if (count === 0) return;
    const scrollTop = textarea.scrollTop;
    const replaced = textarea.value.replace(searchPattern(find), function () { return find.replacement.value; });
    state.suppressComplete = true;
    textarea.setSelectionRange(0, textarea.value.length);
    insertText(textarea, replaced);
    textarea.setSelectionRange(0, 0);
    textarea.scrollTop = scrollTop;
    syncScroll(state);
    find.replacement.focus();
    refreshFind(state);
    find.count.textContent = 'Replaced ' + count;
  }

  // ----- Suggestions -----

  function wordAt(value, caret) {
    let start = caret;
    while (start > 0 && IDENT_CHAR.test(value[start - 1])) start--;
    let end = caret;
    while (end < value.length && IDENT_CHAR.test(value[end])) end++;
    return { start: start, end: end, prefix: value.slice(start, caret) };
  }

  function wantsCompletion(state) {
    const textarea = state.textarea;
    if (!state.completions || state.language !== 'csharp' || !state.dotnet || textarea.readOnly || textarea.selectionStart !== textarea.selectionEnd) {
      return false;
    }
    const value = textarea.value;
    const word = wordAt(value, textarea.selectionStart);
    if (word.prefix.length > 0) return !/^[0-9]/.test(word.prefix);
    return word.start > 0 && value[word.start - 1] === '.';
  }

  function scheduleComplete(state) {
    clearTimeout(state.completeTimer);
    state.completeTimer = setTimeout(function () { requestCompletions(state); }, COMPLETE_DELAY);
  }

  function requestCompletions(state) {
    if (!wantsCompletion(state)) {
      hidePopup(state);
      return;
    }
    const seq = ++state.completeSeq;
    const textarea = state.textarea;
    state.dotnet.invokeMethodAsync('RequestCompletions', textarea.value, textarea.selectionStart)
      .then(function (result) {
        if (seq !== state.completeSeq || !state.dotnet) return;
        const items = ((result && result.items) || []).concat(wantsSnippets(state) ? SNIPPETS : []);
        if (items.length === 0) {
          hidePopup(state);
          return;
        }
        const start = result ? result.start : wordAt(textarea.value, textarea.selectionStart).start;
        state.completion = { start: start, items: items, shown: [], selected: 0 };
        filterPopup(state, true);
      })
      .catch(function () { });
  }

  function isPopupOpen(state) {
    return !state.popup.hidden && !!state.completion && state.completion.shown.length > 0;
  }

  function filterPopup(state, fresh) {
    const c = state.completion;
    if (!c) return;
    const textarea = state.textarea;
    const word = wordAt(textarea.value, textarea.selectionStart);
    if (word.start !== c.start || textarea.selectionStart !== textarea.selectionEnd) {
      hidePopup(state);
      return;
    }
    const prefix = word.prefix.toLowerCase();
    const shown = c.items.filter(function (item) { return item.label.toLowerCase().startsWith(prefix); });
    if (shown.length === 0 || (shown.length === 1 && shown[0].label === word.prefix && !shown[0].snippet)) {
      hidePopup(state);
      return;
    }
    const previous = !fresh && c.shown[c.selected];
    c.shown = shown;
    c.selected = previous ? Math.max(0, shown.indexOf(previous)) : 0;
    c.prefixLength = word.prefix.length;
    renderPopup(state);
  }

  function renderPopup(state) {
    const c = state.completion;
    let html = '';
    c.shown.forEach(function (item, i) {
      const kind = String(item.kind || '').toLowerCase();
      const selected = i === c.selected;
      html += '<div class="ce-item' + (selected ? ' selected' : '') + '" role="option" aria-selected="' + selected + '" data-index="' + i + '">'
        + '<span class="ce-kind k-' + kind + '">' + (KIND_GLYPHS[kind] || '·') + '</span>'
        + '<span class="ce-label"><b>' + escapeHtml(item.label.slice(0, c.prefixLength)) + '</b>' + escapeHtml(item.label.slice(c.prefixLength)) + '</span>'
        + (item.detail ? '<span class="ce-detail">' + escapeHtml(item.detail) + '</span>' : '')
        + '</div>';
    });
    state.popup.innerHTML = html;
    state.popup.hidden = false;
    positionPopup(state);
    const active = state.popup.querySelector('.ce-item.selected');
    if (active && active.scrollIntoView) active.scrollIntoView({ block: 'nearest' });
  }

  function positionPopup(state) {
    const c = state.completion;
    if (!c || state.popup.hidden) return;
    const textarea = state.textarea;
    const m = metrics(state);
    const before = textarea.value.slice(0, c.start);
    const lineIndex = before.split('\n').length - 1;
    const column = visualColumn(before.slice(before.lastIndexOf('\n') + 1));
    const x = m.padLeft + column * m.charWidth - textarea.scrollLeft;
    const lineTop = m.padTop + lineIndex * m.line - textarea.scrollTop;
    const popup = state.popup;
    const room = state.body.clientWidth;
    const width = popup.offsetWidth;
    const height = popup.offsetHeight;
    // Line the labels up with the word being typed; the kind badge sits to its left.
    const left = Math.max(4, Math.min(x - 30, room - width - 4));
    let top = lineTop + m.line + 2;
    if (top + height > state.body.clientHeight - 4 && lineTop - height - 2 >= 0) {
      top = lineTop - height - 2;
    }
    popup.style.left = left + 'px';
    popup.style.top = top + 'px';
  }

  function hidePopup(state) {
    clearTimeout(state.completeTimer);
    state.completeSeq++;
    state.completion = null;
    if (!state.popup.hidden) {
      state.popup.hidden = true;
      state.popup.innerHTML = '';
    }
  }

  function accept(state, index) {
    const c = state.completion;
    const item = c && c.shown[index];
    if (!item) return false;
    hidePopup(state);

    const textarea = state.textarea;
    if (state.composing) {
      // Ending the keyboard's composition first stops it re-inserting the half-typed word.
      textarea.blur();
      state.composing = false;
    }
    textarea.focus();
    const value = textarea.value;
    const word = wordAt(value, textarea.selectionStart);
    if (item.snippet) {
      expandSnippet(state, item, word);
      return true;
    }
    const addParens = !!item.method && value[word.end] !== '(';
    textarea.setSelectionRange(word.start, word.end);
    state.suppressComplete = true;
    insertText(textarea, item.label + (addParens ? '()' : ''));
    if (addParens) {
      const caret = textarea.selectionStart - 1;
      textarea.setSelectionRange(caret, caret);
    }
    return true;
  }

  // Snippets are offered where a statement or member could start: not after a dot, and not in a string or comment.
  function wantsSnippets(state) {
    const textarea = state.textarea;
    const value = textarea.value;
    const word = wordAt(value, textarea.selectionStart);
    return word.prefix.length > 0 && value[word.start - 1] !== '.' && !isQuiet(state, word.start);
  }

  function expandSnippet(state, snippet, word) {
    const textarea = state.textarea;
    const value = textarea.value;
    const indent = (value.slice(lineStart(value, word.start), word.start).match(/^[ \t]*/) || [''])[0];
    const body = snippet.body.replace('NAME', enclosingClassName(value, word.start)).split('\n').join('\n' + indent);
    const caret = word.start + body.indexOf('$0');
    textarea.setSelectionRange(word.start, word.end);
    state.suppressComplete = true;
    insertText(textarea, body.replace('$0', ''));
    textarea.setSelectionRange(caret, caret);
    caretChanged(state);
  }

  function enclosingClassName(value, before) {
    const declarations = value.slice(0, before).match(/\b(?:class|struct|record)\s+[A-Za-z_]\w*/g);
    return declarations ? declarations[declarations.length - 1].split(/\s+/).pop() : 'MyClass';
  }

  // Where an offset ends up after edits, each { start, length, text } in the text before them. Inside an edit, it keeps
  // its place in the new text as far as it can.
  function offsetAfterEdits(offset, edits) {
    let result = offset;
    edits.forEach(function (edit) {
      if (edit.start + edit.length <= offset) {
        result += edit.text.length - edit.length;
      } else if (edit.start < offset) {
        result += Math.min(offset - edit.start, edit.text.length) - (offset - edit.start);
      }
    });
    return result;
  }

  // Tidied text differs only in spacing, so the caret stays by the same code: after as many non-space characters as
  // it had before it.
  function tidyText(state, text) {
    const old = state.textarea.value;
    const caret = state.textarea.selectionStart;
    const code = codeBefore(old, caret);
    const afterCode = caret > 0 && !/\s/.test(old[caret - 1]);
    replaceText(state, text);
    placeCaret(state, offsetOfCode(text, code, afterCode));
  }

  // Replaces the text as one change Undo takes back, by typing over only the part that differs.
  function replaceText(state, text) {
    const textarea = state.textarea;
    const old = textarea.value;
    let start = 0;
    while (start < old.length && start < text.length && old[start] === text[start]) start++;
    let end = 0;
    while (end < old.length - start && end < text.length - start && old[old.length - 1 - end] === text[text.length - 1 - end]) end++;
    hideOverlays(state);
    textarea.setSelectionRange(start, old.length - end);
    insertText(textarea, text.slice(start, text.length - end));
  }

  function placeCaret(state, offset) {
    state.textarea.setSelectionRange(offset, offset);
    reveal(state, offset);
    caretChanged(state);
  }

  function codeBefore(text, offset) {
    let count = 0;
    for (let i = 0; i < offset; i++) if (!/\s/.test(text[i])) count++;
    return count;
  }

  // Where to put a caret that had this many non-space characters before it: straight after the last of them, or
  // just before the next one when there was space between.
  function offsetOfCode(text, count, afterCode) {
    let seen = 0;
    for (let i = 0; i < text.length; i++) {
      if (/\s/.test(text[i])) continue;
      if (seen === count) return afterCode ? lastCodeEnd(text, i) : i;
      seen++;
    }
    return afterCode ? lastCodeEnd(text, text.length) : text.length;
  }

  // The end of the last non-space character before an offset.
  function lastCodeEnd(text, offset) {
    let i = offset;
    while (i > 0 && /\s/.test(text[i - 1])) i--;
    return i;
  }

  const editor = {
    create: create,

    setText: function (host, text) {
      const state = get(host);
      hideOverlays(state);
      state.textarea.value = text || '';
      state.textarea.setSelectionRange(0, 0);
      state.textarea.scrollTop = 0;
      state.dirty = false;
      render(state);
      caretChanged(state);
      if (isFindOpen(state)) refreshFind(state);
    },

    getText: function (host) {
      const state = get(host);
      state.dirty = false;
      clearTimeout(state.timer);
      return state.textarea.value;
    },

    insert: function (host, text, caretBack) {
      const state = get(host);
      if (state.textarea.readOnly) return;
      insertText(state.textarea, text);
      if (caretBack > 0) {
        const caret = state.textarea.selectionStart - caretBack;
        state.textarea.setSelectionRange(caret, caret);
      }
      caretChanged(state);
    },

    // Edits given last in the text first, each { start, length, text }, made as one change Undo takes back. The caret
    // ends after the first edit in the text, or with keepCaret, stays in its place in the text around it.
    applyEdits: function (host, edits, keepCaret) {
      const state = get(host);
      const textarea = state.textarea;
      if (textarea.readOnly || !edits || edits.length === 0) return;
      const caret = textarea.selectionStart;
      let text = textarea.value;
      edits.forEach(function (edit) {
        text = text.slice(0, edit.start) + edit.text + text.slice(edit.start + edit.length);
      });
      const first = edits[edits.length - 1];
      replaceText(state, text);
      placeCaret(state, keepCaret ? offsetAfterEdits(caret, edits) : first.start + first.text.length);
    },

    moveCaret: function (host, delta) {
      const state = get(host);
      const textarea = state.textarea;
      textarea.focus();
      const caret = Math.max(0, Math.min(textarea.value.length, textarea.selectionStart + delta));
      textarea.setSelectionRange(caret, caret);
      caretChanged(state);
    },

    caret: function (host) {
      return get(host).textarea.selectionStart;
    },

    // Selects text by its 1-based line and column, scrolling it into view.
    select: function (host, line, column, length) {
      const state = get(host);
      const textarea = state.textarea;
      const lines = textarea.value.split('\n');
      const target = Math.max(1, Math.min(lines.length, line));
      let offset = 0;
      for (let i = 0; i < target - 1; i++) offset += lines[i].length + 1;
      const start = offset + Math.max(0, Math.min(lines[target - 1].length, column - 1));
      textarea.focus();
      textarea.setSelectionRange(start, Math.min(offset + lines[target - 1].length, start + Math.max(0, length)));
      reveal(state, start);
      caretChanged(state);
    },

    find: function (host, withReplace) {
      openFind(get(host), withReplace);
    },

    findNext: function (host, direction) {
      const state = get(host);
      if (isFindOpen(state)) {
        findStep(state, direction, false);
      } else {
        openFind(state, false);
      }
    },

    goToLine: function (host, line) {
      const state = get(host);
      const textarea = state.textarea;
      const lines = textarea.value.split('\n');
      const target = Math.max(1, Math.min(lines.length, line));
      const index = offsetOfLine(textarea.value, target);
      textarea.focus();
      textarea.setSelectionRange(index, index + lines[target - 1].length);
      textarea.scrollTop = Math.max(0, (target - 1) * metrics(state).line - textarea.clientHeight / 3);
      syncScroll(state);
      caretChanged(state);
    },

    setLanguage: function (host, language) {
      const state = get(host);
      if (state.language === language) return;
      state.language = language;
      hidePopup(state);
      render(state);
    },

    // Keeps an element's text at the caret's line and column, like "Ln 4, Col 12".
    trackCaret: function (host, element) {
      const state = get(host);
      state.caretLabel = element;
      caretChanged(state);
    },

    setMarkers: function (host, markers) {
      const state = get(host);
      state.markers = new Map();
      (markers || []).forEach(function (m) {
        if (m.error || !state.markers.has(m.line)) state.markers.set(m.line, m.error ? 'error' : 'warning');
      });
      state.markersChanged = true;
      render(state);
    },

    tab: function (host) {
      tab(get(host));
    },

    undo: function (host) {
      history(get(host), 'undo');
    },

    redo: function (host) {
      history(get(host), 'redo');
    },

    showInfo: function (host) {
      showInfoAtCaret(get(host));
    },

    // Cut or copy the selection, as Ctrl+X and Ctrl+C would. (Pasting comes from C#, which can read the clipboard.)
    clipboard: function (host, action) {
      const state = get(host);
      state.textarea.focus();
      document.execCommand(action === 'cut' ? 'cut' : 'copy');
    },

    // Each breakpoint as { line, condition }, the condition null when there's none.
    setBreakpoints: function (host, breakpoints) {
      const state = get(host);
      state.breakpoints = new Map((breakpoints || []).map(function (b) { return [b.line, b.condition || '']; }));
      state.markersChanged = true;
      render(state);
    },

    // F9: a breakpoint on the caret's line, or off it.
    toggleBreakpoint: function (host) {
      const state = get(host);
      if (canBreak(state)) toggleBreakpoint(state, lineOf(state.textarea.value, state.textarea.selectionStart) + 1);
    },

    showStop: function (host, line) {
      showStop(get(host), line);
    },

    // Asks for the code laid out tidily, and makes the change if nothing was typed while it was worked out. Resolves
    // to true once tidied, false when it was tidy already, and null when it couldn't be.
    tidy: function (host) {
      const state = get(host);
      if (!state.tidy || !state.dotnet || state.textarea.readOnly || state.language === 'text') return Promise.resolve(null);
      const before = state.textarea.value;
      return state.dotnet.invokeMethodAsync('RequestTidy', before)
        .then(function (tidied) {
          if (typeof tidied !== 'string' || !state.dotnet || state.textarea.value !== before) return null;
          if (tidied === before) return false;
          tidyText(state, tidied);
          return true;
        })
        .catch(function () { return null; });
    },

    // All new text, as one change Undo takes back. The caret keeps its offset, as far as the text goes.
    replaceText: function (host, text) {
      const state = get(host);
      const caret = Math.min(state.textarea.selectionStart, text.length);
      replaceText(state, text);
      placeCaret(state, caret);
    },

    destroy: function (host) {
      const state = host && host.__sharpenEditor;
      if (!state) return;
      notify(state);
      hideOverlays(state);
      editors.delete(state);
      const textarea = state.textarea;
      textarea.removeEventListener('input', state.onInput);
      textarea.removeEventListener('scroll', state.onScroll);
      textarea.removeEventListener('beforeinput', state.onBeforeInput);
      textarea.removeEventListener('keydown', state.onKeyDown);
      textarea.removeEventListener('click', state.onCaretMoved);
      textarea.removeEventListener('keyup', state.onCaretMoved);
      textarea.removeEventListener('mouseup', state.onCaretMoved);
      textarea.removeEventListener('click', state.onDefinitionClick);
      textarea.removeEventListener('compositionstart', state.onCompositionStart);
      textarea.removeEventListener('compositionend', state.onCompositionEnd);
      textarea.removeEventListener('pointermove', state.onPointerMove);
      textarea.removeEventListener('pointerleave', state.onPointerLeave);
      textarea.removeEventListener('contextmenu', state.onContextMenu);
      state.popup.removeEventListener('pointerdown', state.onPopupPointerDown);
      state.popup.removeEventListener('mousedown', state.onPopupPointerDown);
      state.popup.removeEventListener('click', state.onPopupClick);
      state.hint.removeEventListener('pointerdown', state.onPopupPointerDown);
      state.hint.removeEventListener('mousedown', state.onPopupPointerDown);
      state.hint.removeEventListener('click', state.onHintClick);
      state.info.removeEventListener('pointerdown', state.onPopupPointerDown);
      state.info.removeEventListener('mousedown', state.onPopupPointerDown);
      state.info.removeEventListener('click', state.onInfoClick);
      state.info.removeEventListener('pointerleave', state.onPointerLeave);
      state.gutter.parentElement.removeEventListener('click', state.onGutterClick);
      state.dotnet = null;
      state.caretLabel = null;
      delete host.__sharpenEditor;
    }
  };

  // The text size lives in the app's settings; a copy is kept here so the very first frame, drawn before the app
  // has started, is already the right size.
  const TEXT_PERCENT_KEY = 'sharpen.textPercent';

  function applyTextScale(textPercent) {
    const scale = Math.max(0.5, Math.min(2, (Number(textPercent) || 100) / 100));
    document.documentElement.style.setProperty('--text-scale', String(scale));
    return scale;
  }

  try {
    const saved = localStorage.getItem(TEXT_PERCENT_KEY);
    if (saved) applyTextScale(saved);
  } catch (e) {
    // No storage: the app applies the setting itself as soon as it starts.
  }

  const ui = {
    highlightIn: function (element) {
      if (!element) return;
      element.querySelectorAll('code[data-lang="csharp"]').forEach(function (code) {
        if (code.dataset.highlighted === 'true') return;
        code.innerHTML = highlight(code.textContent || '');
        code.dataset.highlighted = 'true';
      });
      if (element.matches && element.matches('pre.code-block')) {
        const code = element.querySelector('code');
        if (code && code.dataset.highlighted !== 'true') {
          code.innerHTML = highlight(code.textContent || '');
          code.dataset.highlighted = 'true';
        }
      }
    },

    scrollToBottom: function (element) {
      if (element) element.scrollTop = element.scrollHeight;
    },

    scrollTop: function (element) {
      if (element) element.scrollTop = 0;
    },

    // fraction is how far down to scroll: 0 is the top and 1 the bottom.
    scrollToFraction: function (element, fraction) {
      if (element) element.scrollTop = fraction * (element.scrollHeight - element.clientHeight);
    },

    // textPercent scales all the app's text (see the rem note at the top of app.css); the editor's own size is
    // scaled by it too, then rounded to whole pixels so every line of code sits on the same pixel grid.
    setTextSizes: function (textPercent, editorSize) {
      const scale = applyTextScale(textPercent);
      const px = Math.round((Number(editorSize) || 13) * scale);
      const root = document.documentElement.style;
      root.setProperty('--editor-font', px + 'px');
      root.setProperty('--editor-line', Math.round(px * 1.54) + 'px');
      try {
        localStorage.setItem(TEXT_PERCENT_KEY, String(textPercent));
      } catch (e) {
        // Without storage the first frame after a restart is drawn at the normal size, then corrected.
      }
      editors.forEach(function (state) {
        state.fontKey = null;
        state.markersChanged = true;
        render(state);
        positionPopup(state);
        positionHint(state);
        caretChanged(state);
        if (isFindOpen(state)) refreshFind(state);
      });
    }
  };

  // ----- Running programs -----

  // The console's size in characters, for Console.WindowWidth and WindowHeight. Measured from the console when one
  // is on screen; otherwise estimated from the window, the way the phone's Run screen will lay it out.
  ui.consoleSize = function () {
    const output = document.querySelector('.console');
    const probe = document.createElement('span');
    probe.textContent = '0000000000';
    probe.style.cssText = 'position:absolute;visibility:hidden;white-space:pre;';
    // Without a console on screen, measure with the console's own font: 1.25rem on 2rem lines (see .console in app.css).
    const rem = parseFloat(getComputedStyle(document.documentElement).fontSize) || 10;
    if (!output) probe.style.font = '1.25rem ' + getComputedStyle(document.documentElement).getPropertyValue('--mono');
    (output || document.body).appendChild(probe);
    const charWidth = probe.getBoundingClientRect().width / 10 || 0.75 * rem;
    probe.remove();

    let width = window.innerWidth - 64;
    let height = window.innerHeight - 290;
    let lineHeight = 2 * rem;
    if (output) {
      const style = getComputedStyle(output);
      width = output.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight);
      height = output.clientHeight - parseFloat(style.paddingTop) - parseFloat(style.paddingBottom);
      lineHeight = parseFloat(style.lineHeight) || lineHeight;
    }
    return { columns: Math.max(20, Math.floor(width / charWidth)), rows: Math.max(8, Math.floor(height / lineHeight)) };
  };

  // Console.Beep: a short square-wave tone, quiet enough not to startle.
  let audio = null;
  ui.beep = function (frequency, duration) {
    try {
      audio = audio || new (window.AudioContext || window.webkitAudioContext)();
      if (audio.state === 'suspended') audio.resume();
      const oscillator = audio.createOscillator();
      const gain = audio.createGain();
      oscillator.type = 'square';
      oscillator.frequency.value = frequency;
      gain.gain.value = 0.06;
      oscillator.connect(gain);
      gain.connect(audio.destination);
      oscillator.start();
      oscillator.stop(audio.currentTime + duration / 1000);
    } catch (e) {
      // No sound is no reason to stop the program.
    }
  };

  // Android's back button: closes whatever is open on top, an editor's suggestions or find bar first, then the top
  // menu or sheet, the way tapping outside it would. With nothing open, a screen can take back for itself by marking a
  // button data-back, as a game played full screen does to open its menu. False when back is left to go back a screen.
  ui.back = function () {
    let closed = false;
    editors.forEach(function (state) {
      if (isPopupOpen(state) || isHintOpen(state) || isInfoOpen(state)) {
        hideOverlays(state);
        closed = true;
      } else if (isFindOpen(state)) {
        closeFind(state);
        closed = true;
      }
    });
    if (closed) return true;
    const dismissers = document.querySelectorAll('.sheet-backdrop, .menu-backdrop');
    if (dismissers.length > 0) {
      dismissers[dismissers.length - 1].click();
      return true;
    }
    const own = document.querySelector('[data-back]');
    if (own) {
      own.click();
      return true;
    }
    return false;
  };

  ui.clearValue = function (input) {
    if (input) input.value = '';
  };

  // ----- On-screen keyboard -----
  // The app is drawn edge to edge, so the keyboard covers part of the page instead of resizing it.
  // Two things can report that: the Android side (setKeyboardInset, the CSS pixels of the web view the
  // keyboard covers) and the browser's visual viewport, which shrinks and may pan to show the focused
  // field. The app shell is pinned to whatever is actually visible, so the code keys always sit on top
  // of the keyboard and nothing slides up under the status bar.
  let keyboardInset = 0;
  let tallest = window.innerHeight;
  let desktopMode = false;

  function updateViewport() {
    const viewport = window.visualViewport;
    const pageHeight = document.documentElement.clientHeight || window.innerHeight;
    const top = viewport ? viewport.offsetTop : 0;
    const visible = Math.min(viewport ? viewport.height : pageHeight, pageHeight - keyboardInset);
    const style = document.documentElement.style;
    style.setProperty('--viewport-top', top + 'px');
    style.setProperty('--viewport-height', visible + 'px');
    // How far the bottom of the visible area is from the bottom of the page, for fixed elements.
    style.setProperty('--keyboard-gap', Math.max(0, pageHeight - top - visible) + 'px');

    const focused = document.activeElement && /^(TEXTAREA|INPUT)$/.test(document.activeElement.tagName);
    if (!focused) tallest = Math.max(tallest, viewport ? viewport.height : pageHeight);
    // A desktop window shrinks because someone resized it, never because of an on-screen keyboard.
    const keyboardOpen = !desktopMode && (keyboardInset > 0 || (!!focused && visible < tallest * 0.8));
    document.body.classList.toggle('keyboard-open', keyboardOpen);
    // The keyboard takes room from the code, so the line being typed on is brought back into view.
    editors.forEach(function (state) {
      positionPopup(state);
      if (document.activeElement === state.textarea) reveal(state, state.textarea.selectionStart);
    });
  }

  ui.setKeyboardInset = function (pixels) {
    keyboardInset = Math.max(0, Math.round(Number(pixels) || 0));
    updateViewport();
  };

  if (window.visualViewport) {
    window.visualViewport.addEventListener('resize', updateViewport);
    window.visualViewport.addEventListener('scroll', updateViewport);
  }
  window.addEventListener('resize', updateViewport);
  window.addEventListener('orientationchange', function () { tallest = 0; setTimeout(updateViewport, 300); });
  document.addEventListener('focusin', function () { setTimeout(updateViewport, 300); });
  document.addEventListener('focusout', function () { setTimeout(updateViewport, 300); });

  // Tapping a code key or a suggestion mustn't take focus from the code: that would close the
  // keyboard for a moment and make everything jump.
  document.addEventListener('mousedown', function (event) {
    if (event.target.closest && event.target.closest('.key-bar, .ce-complete')) event.preventDefault();
  }, true);

  // ----- Desktop -----
  // The Windows app is a web view inside a native window. These make it behave like an app rather than a
  // browser tab: keyboard shortcuts, Escape to close dialogs, no reloading or printing the page, and panels
  // that can be resized with the mouse.

  const BROWSER_KEYS = new Set(['F5', 'Ctrl+R', 'Ctrl+Shift+R', 'Ctrl+P', 'Ctrl+F', 'Ctrl+G', 'Ctrl+U', 'F3', 'F7']);
  const shortcutSets = new Map();
  let nextShortcutSet = 1;

  // "Ctrl+Shift+F5" style, matching KeyboardShortcuts on the C# side.
  function shortcutName(event) {
    const key = event.key === ' ' ? 'Space' : event.key.length === 1 ? event.key.toUpperCase() : event.key;
    return (event.ctrlKey || event.metaKey ? 'Ctrl+' : '') + (event.shiftKey ? 'Shift+' : '') + (event.altKey ? 'Alt+' : '') + key;
  }

  function onDesktopKeyDown(event) {
    if (event.isComposing) return;
    const name = shortcutName(event);

    if (name === 'Escape') {
      const dismissers = document.querySelectorAll('.sheet-backdrop, .menu-backdrop');
      if (dismissers.length > 0) {
        event.preventDefault();
        event.stopPropagation();
        dismissers[dismissers.length - 1].click();
      }
      return;
    }

    if (BROWSER_KEYS.has(name)) event.preventDefault();
    // A dialog is in charge while it's open.
    if (document.querySelector('[aria-modal="true"]')) return;

    const sets = Array.from(shortcutSets.values()).reverse();
    for (let i = 0; i < sets.length; i++) {
      if (sets[i].keys.has(name)) {
        event.preventDefault();
        event.stopPropagation();
        sets[i].dotnet.invokeMethodAsync('OnShortcut', name).catch(function () { });
        return;
      }
    }
  }

  ui.useDesktopMode = function () {
    if (desktopMode) return;
    desktopMode = true;
    document.addEventListener('keydown', onDesktopKeyDown, true);
    updateViewport();
  };

  ui.addShortcuts = function (dotnet, keys) {
    const id = nextShortcutSet++;
    shortcutSets.set(id, { dotnet: dotnet, keys: new Set(keys) });
    return id;
  };

  ui.removeShortcuts = function (id) {
    shortcutSets.delete(id);
  };

  function readSetting(key) {
    try { return window.localStorage.getItem(key); } catch (e) { return null; }
  }

  function writeSetting(key, value) {
    try { window.localStorage.setItem(key, String(value)); } catch (e) { /* Remembering the size is a nicety. */ }
  }

  // Lets the handle drag the panel's top edge up and down. The height lives in --panel-height, so a class can
  // still collapse the panel, and it's remembered for next time.
  ui.makeResizable = function (handle, panel, storageKey) {
    if (!handle || !panel || handle.dataset.resizable === 'true') return;
    handle.dataset.resizable = 'true';
    const saved = parseFloat(readSetting(storageKey));
    if (saved > 0) panel.style.setProperty('--panel-height', saved + 'px');

    handle.addEventListener('pointerdown', function (event) {
      if (event.button !== 0) return;
      event.preventDefault();
      handle.setPointerCapture(event.pointerId);
      const startY = event.clientY;
      const startHeight = panel.getBoundingClientRect().height;
      const room = panel.parentElement.getBoundingClientRect().height;
      document.body.classList.add('resizing');

      function move(e) {
        const height = Math.max(96, Math.min(room - 140, startHeight + startY - e.clientY));
        panel.style.setProperty('--panel-height', height + 'px');
      }

      function end() {
        handle.removeEventListener('pointermove', move);
        handle.removeEventListener('pointerup', end);
        handle.removeEventListener('pointercancel', end);
        document.body.classList.remove('resizing');
        writeSetting(storageKey, Math.round(panel.getBoundingClientRect().height));
      }

      handle.addEventListener('pointermove', move);
      handle.addEventListener('pointerup', end);
      handle.addEventListener('pointercancel', end);
    });
  };

  // Glossary words in lesson text are bold with the class "term". Tapping one, or pressing Enter on it, asks the
  // glossary sheet (registered once by Blazor) to show what it means.
  let termHandler = null;
  ui.onTermTap = function (handler) {
    termHandler = handler;
  };

  function openTerm(target) {
    const term = target && target.closest ? target.closest('.term') : null;
    if (!term || !termHandler) return false;
    termHandler.invokeMethodAsync('Open', term.dataset.term);
    return true;
  }

  document.addEventListener('click', function (e) {
    if (openTerm(e.target)) e.preventDefault();
  });
  document.addEventListener('keydown', function (e) {
    if ((e.key === 'Enter' || e.key === ' ') && openTerm(e.target)) e.preventDefault();
  });

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', updateViewport);
  } else {
    updateViewport();
  }

  window.Sharpen = { editor: editor, ui: ui, highlight: highlight };
})();
