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

  const LINE_HEIGHT = 20;
  const NOTIFY_DELAY = 400;
  const INDENT = '    ';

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
      '</div></div>';

    const state = {
      dotnet: dotnet,
      textarea: host.querySelector('.ce-input'),
      code: host.querySelector('.ce-highlight code'),
      highlightPre: host.querySelector('.ce-highlight'),
      gutter: host.querySelector('.ce-gutter-inner'),
      markers: new Map(),
      timer: 0,
      dirty: false,
      lineCount: 0
    };
    host.__sharpenEditor = state;

    const textarea = state.textarea;
    textarea.value = text || '';
    textarea.readOnly = !!(options && options.readOnly);

    state.onInput = function () {
      render(state);
      scheduleNotify(state);
    };
    state.onScroll = function () { syncScroll(state); };
    state.onBeforeInput = function (event) { handleBeforeInput(state, event); };
    state.onKeyDown = function (event) {
      if (event.key === 'Tab' && !event.ctrlKey && !event.altKey && !event.metaKey) {
        event.preventDefault();
        insertText(textarea, INDENT);
      }
    };

    textarea.addEventListener('input', state.onInput);
    textarea.addEventListener('scroll', state.onScroll);
    textarea.addEventListener('beforeinput', state.onBeforeInput);
    textarea.addEventListener('keydown', state.onKeyDown);
    render(state);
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

  const editor = {
    create: create,

    setText: function (host, text) {
      const state = get(host);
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
      textarea.scrollTop = Math.max(0, (target - 1) * LINE_HEIGHT - textarea.clientHeight / 3);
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

    destroy: function (host) {
      const state = host && host.__sharpenEditor;
      if (!state) return;
      notify(state);
      const textarea = state.textarea;
      textarea.removeEventListener('input', state.onInput);
      textarea.removeEventListener('scroll', state.onScroll);
      textarea.removeEventListener('beforeinput', state.onBeforeInput);
      textarea.removeEventListener('keydown', state.onKeyDown);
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
    }
  };

  // Hide the tab bar while the on-screen keyboard is open, to give the code more room.
  let tallest = window.innerHeight;
  function updateKeyboardState() {
    const height = window.visualViewport ? window.visualViewport.height : window.innerHeight;
    const focused = document.activeElement && /^(TEXTAREA|INPUT)$/.test(document.activeElement.tagName);
    if (!focused) tallest = Math.max(tallest, height);
    document.body.classList.toggle('keyboard-open', !!focused && height < tallest * 0.8);
  }
  (window.visualViewport || window).addEventListener('resize', updateKeyboardState);
  window.addEventListener('orientationchange', function () { tallest = 0; setTimeout(updateKeyboardState, 300); });
  document.addEventListener('focusin', function () { setTimeout(updateKeyboardState, 300); });
  document.addEventListener('focusout', function () { setTimeout(updateKeyboardState, 300); });

  window.Sharpen = { editor: editor, ui: ui, highlight: highlight };
})();
