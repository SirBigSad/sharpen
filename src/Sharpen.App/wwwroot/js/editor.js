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
  const INDENT = '    ';
  const IDENT_CHAR = /[A-Za-z0-9_]/;
  const KIND_GLYPHS = {
    local: 'L', parameter: 'A', field: 'F', property: 'P', method: 'M', event: 'E', enummember: 'V',
    constant: 'C', class: 'C', struct: 'S', interface: 'I', enum: 'E', delegate: 'D', typeparameter: 'T',
    namespace: 'N', keyword: 'K'
  };
  const editors = new Set();

  function escapeHtml(text) {
    return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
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
    let html = '';
    let last = 0;
    let match;
    TOKEN.lastIndex = 0;
    while ((match = TOKEN.exec(code)) !== null) {
      const text = match[0];
      if (text.length === 0) {
        TOKEN.lastIndex++;
        continue;
      }
      if (match.index > last) html += escapeHtml(code.slice(last, match.index));

      let cls = null;
      if (match[1] || match[2]) cls = 'tk-comment';
      else if (match[3] || match[4] || match[5] || match[6]) cls = 'tk-string';
      else if (match[7]) cls = 'tk-number';
      else if (match[8]) cls = 'tk-preproc';
      else if (match[9]) cls = classifyIdentifier(code, match.index, text);

      html += cls ? '<span class="' + cls + '">' + escapeHtml(text) + '</span>' : escapeHtml(text);
      last = match.index + text.length;
    }
    return html + escapeHtml(code.slice(last));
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
      '<textarea class="ce-input" spellcheck="false" autocapitalize="off" autocomplete="off" autocorrect="off" wrap="off" aria-label="Code"></textarea>' +
      '<span class="ce-measure" aria-hidden="true">00000000000000000000</span>' +
      '<div class="ce-complete" role="listbox" aria-label="Suggestions" hidden></div>' +
      '</div></div>';

    const state = {
      dotnet: dotnet,
      textarea: host.querySelector('.ce-input'),
      code: host.querySelector('.ce-highlight code'),
      highlightPre: host.querySelector('.ce-highlight'),
      gutter: host.querySelector('.ce-gutter-inner'),
      body: host.querySelector('.ce-body'),
      measure: host.querySelector('.ce-measure'),
      popup: host.querySelector('.ce-complete'),
      completions: !!(options && options.completions),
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
    textarea.readOnly = !!(options && options.readOnly);

    state.onInput = function () {
      render(state);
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
      syncScroll(state);
      positionPopup(state);
    };
    state.onBeforeInput = function (event) { handleBeforeInput(state, event); };
    state.onKeyDown = function (event) { handleKeyDown(state, event); };
    state.onCaretMoved = function () { filterPopup(state, false); };
    state.onCompositionStart = function () { state.composing = true; };
    state.onCompositionEnd = function () { state.composing = false; };
    state.onPopupPointerDown = function (event) { event.preventDefault(); };
    state.onPopupClick = function (event) {
      const item = event.target.closest('.ce-item');
      if (item) accept(state, parseInt(item.dataset.index, 10));
    };

    textarea.addEventListener('input', state.onInput);
    textarea.addEventListener('scroll', state.onScroll);
    textarea.addEventListener('beforeinput', state.onBeforeInput);
    textarea.addEventListener('keydown', state.onKeyDown);
    textarea.addEventListener('click', state.onCaretMoved);
    textarea.addEventListener('keyup', state.onCaretMoved);
    textarea.addEventListener('compositionstart', state.onCompositionStart);
    textarea.addEventListener('compositionend', state.onCompositionEnd);
    // Keep the keyboard open while a suggestion is tapped.
    state.popup.addEventListener('pointerdown', state.onPopupPointerDown);
    state.popup.addEventListener('mousedown', state.onPopupPointerDown);
    state.popup.addEventListener('click', state.onPopupClick);
    render(state);
  }

  function handleKeyDown(state, event) {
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
    if (event.key === 'Tab') {
      event.preventDefault();
      tab(state);
    }
  }

  function tab(state) {
    if (state.textarea.readOnly) return;
    if (!(isPopupOpen(state) && accept(state, state.completion.selected))) {
      insertText(state.textarea, INDENT);
    }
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

    // Typing a closing bracket in front of the same bracket steps over it instead of doubling it.
    if (event.inputType === 'insertText' && (event.data === ')' || event.data === ']')
      && value[start] === event.data && textarea.selectionEnd === start) {
      event.preventDefault();
      textarea.setSelectionRange(start + 1, start + 1);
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

  function render(state) {
    const value = state.textarea.value;
    state.code.innerHTML = highlight(value) + '\n ';

    const lines = value.split('\n').length;
    if (lines !== state.lineCount || state.markersChanged) {
      state.lineCount = lines;
      state.markersChanged = false;
      let html = '';
      for (let i = 1; i <= lines; i++) {
        const marker = state.markers.get(i);
        html += '<div class="ce-ln' + (marker ? (marker === 'error' ? ' err' : ' warn') : '') + '">' + i + '</div>';
      }
      state.gutter.innerHTML = html;
    }
    syncScroll(state);
  }

  function syncScroll(state) {
    const textarea = state.textarea;
    state.highlightPre.scrollTop = textarea.scrollTop;
    state.highlightPre.scrollLeft = textarea.scrollLeft;
    state.gutter.style.transform = 'translateY(' + (-textarea.scrollTop) + 'px)';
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
    for (let i = 0; i < lineText.length; i++) {
      column += lineText[i] === '\t' ? 4 - (column % 4) : 1;
    }
    return column;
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
    if (!state.completions || !state.dotnet || textarea.readOnly || textarea.selectionStart !== textarea.selectionEnd) {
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
        if (!result || !result.items || result.items.length === 0) {
          hidePopup(state);
          return;
        }
        state.completion = { start: result.start, items: result.items, shown: [], selected: 0 };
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
    if (shown.length === 0 || (shown.length === 1 && shown[0].label === word.prefix)) {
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

  const editor = {
    create: create,

    setText: function (host, text) {
      const state = get(host);
      hidePopup(state);
      state.textarea.value = text || '';
      state.textarea.scrollTop = 0;
      state.dirty = false;
      render(state);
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
    },

    moveCaret: function (host, delta) {
      const textarea = get(host).textarea;
      textarea.focus();
      const caret = Math.max(0, Math.min(textarea.value.length, textarea.selectionStart + delta));
      textarea.setSelectionRange(caret, caret);
    },

    goToLine: function (host, line) {
      const state = get(host);
      const textarea = state.textarea;
      const lines = textarea.value.split('\n');
      const target = Math.max(1, Math.min(lines.length, line));
      let index = 0;
      for (let i = 0; i < target - 1; i++) index += lines[i].length + 1;
      textarea.focus();
      textarea.setSelectionRange(index, index + lines[target - 1].length);
      textarea.scrollTop = Math.max(0, (target - 1) * metrics(state).line - textarea.clientHeight / 3);
      syncScroll(state);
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

    destroy: function (host) {
      const state = host && host.__sharpenEditor;
      if (!state) return;
      notify(state);
      hidePopup(state);
      editors.delete(state);
      const textarea = state.textarea;
      textarea.removeEventListener('input', state.onInput);
      textarea.removeEventListener('scroll', state.onScroll);
      textarea.removeEventListener('beforeinput', state.onBeforeInput);
      textarea.removeEventListener('keydown', state.onKeyDown);
      textarea.removeEventListener('click', state.onCaretMoved);
      textarea.removeEventListener('keyup', state.onCaretMoved);
      textarea.removeEventListener('compositionstart', state.onCompositionStart);
      textarea.removeEventListener('compositionend', state.onCompositionEnd);
      state.popup.removeEventListener('pointerdown', state.onPopupPointerDown);
      state.popup.removeEventListener('mousedown', state.onPopupPointerDown);
      state.popup.removeEventListener('click', state.onPopupClick);
      state.dotnet = null;
      delete host.__sharpenEditor;
    }
  };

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

    setEditorFontSize: function (size) {
      const px = Math.max(10, Math.min(24, Number(size) || 13));
      const root = document.documentElement.style;
      root.setProperty('--editor-font', px + 'px');
      root.setProperty('--editor-line', Math.round(px * 1.54) + 'px');
      editors.forEach(function (state) {
        state.fontKey = null;
        state.markersChanged = true;
        render(state);
        positionPopup(state);
      });
    }
  };

  // ----- On-screen keyboard -----
  // The app is drawn edge to edge, so the keyboard covers part of the page instead of resizing it.
  // Two things can report that: the Android side (setKeyboardInset, the CSS pixels of the web view the
  // keyboard covers) and the browser's visual viewport, which shrinks and may pan to show the focused
  // field. The app shell is pinned to whatever is actually visible, so the code keys always sit on top
  // of the keyboard and nothing slides up under the status bar.
  let keyboardInset = 0;
  let tallest = window.innerHeight;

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
    document.body.classList.toggle('keyboard-open', keyboardInset > 0 || (!!focused && visible < tallest * 0.8));
    editors.forEach(function (state) { positionPopup(state); });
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

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', updateViewport);
  } else {
    updateViewport();
  }

  window.Sharpen = { editor: editor, ui: ui, highlight: highlight };
})();
