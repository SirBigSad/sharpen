// Sharpen's map maker: what fingers and the mouse do on a map. Blazor draws the map; this turns presses, drags,
// pinches and the wheel into squares and tells C# what happened. While a stroke of paint or a drag lasts, it draws a
// preview on its own layer, so the map follows the finger without waiting for C#. It also pans and zooms the view,
// which only the page needs to know about.
//
// The map is an <svg> whose user units are squares, moved in by data-margin, with data-width and data-height squares
// of map, data-fit for the box that shows it all, and data-snap for how finely things move (a part can have its own).
// The map can fill the screen under floating bars: a [data-map-clear] element in the [data-map-stage] around the svg
// marks the part they leave clear, and showing it all fits the map in there. Pressable parts carry data-hit
// ("building:2", "exit:0", "place:inn"); resize handles carry data-handle ("se", "size", "start"...), data-for (the part) and data-rect (its
// box in user units), and data-axis ("x" or "y") on an exit says which way it runs. C# hears Paint, Place, Select,
// Open, Move and Resize, always in squares.
(function () {
  'use strict';

  const DRAG_START = 6;
  const DOUBLE_TAP_MS = 350;
  const WHEEL_ZOOM = 0.0015;
  const CLOSEST_VIEW = 4;
  const FURTHEST_VIEW = 4;
  const STROKE_STEP = 0.25;
  const SMALLEST = 1;
  const SVG = 'http://www.w3.org/2000/svg';

  const canvases = new WeakMap();

  function attach(svg, overlay, dotnet) {
    const state = { svg: svg, overlay: overlay, dotnet: dotnet, tool: 'select', pointers: new Map(), gesture: null, pinch: null, lastTap: null };
    state.handlers = {
      pointerdown: function (e) { down(state, e); },
      pointermove: function (e) { move(state, e); },
      pointerup: function (e) { up(state, e); },
      pointercancel: function (e) { cancel(state, e); },
      wheel: function (e) { wheel(state, e); },
      contextmenu: function (e) { e.preventDefault(); }
    };
    Object.keys(state.handlers).forEach(function (name) {
      svg.addEventListener(name, state.handlers[name], name === 'wheel' ? { passive: false } : false);
    });
    // A new map, or one made bigger or smaller, is shown whole; so is a map on a screen that changes size, such as a
    // phone turned on its side, unless it's been zoomed or moved since.
    state.refit = new MutationObserver(function () { showWhole(state); });
    state.refit.observe(svg, { attributes: true, attributeFilter: ['data-fit'] });
    state.resized = new ResizeObserver(function () {
      if (state.whole) {
        showWhole(state);
      }
    });
    state.resized.observe(svg);
    canvases.set(svg, state);
    showWhole(state);
  }

  function detach(svg) {
    const state = canvases.get(svg);
    if (!state) {
      return;
    }

    Object.keys(state.handlers).forEach(function (name) {
      svg.removeEventListener(name, state.handlers[name]);
    });
    state.refit.disconnect();
    state.resized.disconnect();
    clearPreview(state);
    canvases.delete(svg);
  }

  function setTool(svg, tool) {
    const state = canvases.get(svg);
    if (state) {
      state.tool = tool;
    }
  }

  // Back to the whole map.
  function fit(svg) {
    const state = canvases.get(svg);
    if (state) {
      showWhole(state);
    }
  }

  // ---- Pointers ----

  function down(state, e) {
    if (e.pointerType === 'mouse' && e.button !== 0) {
      return;
    }

    state.svg.setPointerCapture(e.pointerId);
    state.pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (state.pointers.size === 2) {
      startPinch(state);
      return;
    }

    if (state.pointers.size > 2 || state.pinch) {
      return;
    }

    const at = point(state, e.clientX, e.clientY);
    if (!at) {
      return;
    }

    const handle = e.target.closest ? e.target.closest('[data-handle]') : null;
    const hit = e.target.closest ? e.target.closest('[data-hit]') : null;
    state.gesture = {
      kind: gestureKind(state.tool, handle, hit),
      start: at,
      last: at,
      client: { x: e.clientX, y: e.clientY },
      matrix: state.svg.getScreenCTM(),
      view: view(state),
      moved: false,
      handle: handle,
      hit: hit,
      squares: new Map()
    };
    if (state.gesture.kind === 'stroke') {
      stroke(state, state.gesture, at);
    }

    e.preventDefault();
  }

  function gestureKind(tool, handle, hit) {
    if (tool === 'paint' || tool === 'erase') {
      return 'stroke';
    }

    if (tool !== 'select') {
      return 'place';
    }

    return handle ? 'resize' : hit ? 'press' : 'pan';
  }

  function move(state, e) {
    if (!state.pointers.has(e.pointerId)) {
      return;
    }

    state.pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (state.pinch) {
      pinch(state);
      return;
    }

    const gesture = state.gesture;
    const at = gesture ? point(state, e.clientX, e.clientY) : null;
    if (!at) {
      return;
    }

    if (!gesture.moved && Math.hypot(e.clientX - gesture.client.x, e.clientY - gesture.client.y) >= DRAG_START) {
      gesture.moved = true;
    }

    if (gesture.kind === 'stroke') {
      stroke(state, gesture, at);
    } else if (!gesture.moved) {
      return;
    } else if (gesture.kind === 'press') {
      ghost(state, moved(gesture, at, state));
    } else if (gesture.kind === 'resize') {
      ghost(state, resized(gesture.handle, gesture.start, at, snapOf(state)));
    } else {
      panBy(state, gesture, e.clientX - gesture.client.x, e.clientY - gesture.client.y);
    }
  }

  function up(state, e) {
    if (!state.pointers.delete(e.pointerId)) {
      return;
    }

    if (state.pinch) {
      if (state.pointers.size < 2) {
        state.pinch = null;
      }

      return;
    }

    const gesture = state.gesture;
    state.gesture = null;
    if (!gesture) {
      return;
    }

    switch (gesture.kind) {
      case 'stroke':
        finishStroke(state, gesture);
        break;
      case 'press':
        if (gesture.moved) {
          const box = moved(gesture, point(state, e.clientX, e.clientY) || gesture.last, state);
          const from = boxOf(gesture.hit);
          send(state, 'Move', gesture.hit.dataset.hit, box.x - from.x, box.y - from.y);
        } else {
          tap(state, gesture.hit.dataset.hit);
        }
        break;
      case 'resize':
        if (gesture.moved) {
          const box = resized(gesture.handle, gesture.start, point(state, e.clientX, e.clientY) || gesture.last, snapOf(state));
          const margin = marginOf(state);
          send(state, 'Resize', gesture.handle.dataset.for, box.x - margin, box.y - margin, box.width, box.height);
        } else {
          clearPreview(state);
        }
        break;
      case 'place':
        if (!gesture.moved) {
          const margin = marginOf(state);
          send(state, 'Place', gesture.start.x - margin, gesture.start.y - margin);
        }
        break;
      default:
        if (!gesture.moved) {
          send(state, 'Select', null);
        }
        break;
    }
  }

  function cancel(state, e) {
    state.pointers.delete(e.pointerId);
    state.pinch = state.pointers.size >= 2 ? state.pinch : null;
    state.gesture = null;
    clearPreview(state);
  }

  function tap(state, id) {
    const now = Date.now();
    const again = state.lastTap && state.lastTap.id === id && now - state.lastTap.time < DOUBLE_TAP_MS;
    state.lastTap = again ? null : { id: id, time: now };
    send(state, again ? 'Open' : 'Select', id);
  }

  // ---- Painting ----

  // Every square the finger passes over, so a quick stroke leaves no gaps.
  function stroke(state, gesture, at) {
    const margin = marginOf(state);
    const width = Number(state.svg.dataset.width);
    const height = Number(state.svg.dataset.height);
    const from = gesture.last;
    const steps = Math.max(1, Math.ceil(Math.hypot(at.x - from.x, at.y - from.y) / STROKE_STEP));
    for (let i = 0; i <= steps; i++) {
      const x = Math.floor(from.x + (at.x - from.x) * i / steps - margin);
      const y = Math.floor(from.y + (at.y - from.y) * i / steps - margin);
      const key = x + ',' + y;
      if (x >= 0 && y >= 0 && x < width && y < height && !gesture.squares.has(key)) {
        gesture.squares.set(key, [x, y]);
        preview(state, 'rect', { x: x + margin, y: y + margin, width: 1, height: 1, class: 'mm-stroke mm-' + state.tool });
      }
    }

    gesture.last = at;
  }

  function finishStroke(state, gesture) {
    const squares = [];
    gesture.squares.forEach(function (square) {
      squares.push(square[0], square[1]);
    });
    if (squares.length === 0) {
      return;
    }

    send(state, 'Paint', squares, state.tool === 'paint');
  }

  // ---- Moving and resizing ----

  // Where a dragged part would go: moved by whole steps of the snap, and only along its wall if it's an exit.
  function moved(gesture, at, state) {
    const snap = Number(gesture.hit.dataset.snap || snapOf(state));
    const box = boxOf(gesture.hit);
    const axis = gesture.hit.dataset.axis;
    const dx = axis === 'y' ? 0 : Math.round((at.x - gesture.start.x) / snap) * snap;
    const dy = axis === 'x' ? 0 : Math.round((at.y - gesture.start.y) / snap) * snap;
    return { x: box.x + dx, y: box.y + dy, width: box.width, height: box.height };
  }

  // The box a handle drags out: corners move their edges, size grows a marker from its middle, and start and end
  // stretch an exit along its wall. Nothing gets smaller than a square.
  function resized(handle, start, at, snap) {
    const rect = handle.dataset.rect.split(' ').map(Number);
    let left = rect[0];
    let top = rect[1];
    let right = rect[0] + rect[2];
    let bottom = rect[1] + rect[3];
    const x = Math.round(at.x / snap) * snap;
    const y = Math.round(at.y / snap) * snap;
    switch (handle.dataset.handle) {
      case 'size': {
        const middleX = (left + right) / 2;
        const middleY = (top + bottom) / 2;
        const size = Math.max(SMALLEST, Math.round(2 * Math.max(Math.abs(at.x - middleX), Math.abs(at.y - middleY)) / snap) * snap);
        return { x: middleX - size / 2, y: middleY - size / 2, width: size, height: size };
      }
      case 'start':
        if (handle.dataset.axis === 'y') {
          top = Math.min(Math.round(at.y), bottom - SMALLEST);
        } else {
          left = Math.min(Math.round(at.x), right - SMALLEST);
        }
        break;
      case 'end':
        if (handle.dataset.axis === 'y') {
          bottom = Math.max(Math.round(at.y), top + SMALLEST);
        } else {
          right = Math.max(Math.round(at.x), left + SMALLEST);
        }
        break;
      default:
        if (handle.dataset.handle.indexOf('w') >= 0) {
          left = Math.min(x, right - SMALLEST);
        }
        if (handle.dataset.handle.indexOf('e') >= 0) {
          right = Math.max(x, left + SMALLEST);
        }
        if (handle.dataset.handle.indexOf('n') >= 0) {
          top = Math.min(y, bottom - SMALLEST);
        }
        if (handle.dataset.handle.indexOf('s') >= 0) {
          bottom = Math.max(y, top + SMALLEST);
        }
        break;
    }

    return { x: left, y: top, width: right - left, height: bottom - top };
  }

  function boxOf(element) {
    return {
      x: Number(element.getAttribute('x')),
      y: Number(element.getAttribute('y')),
      width: Number(element.getAttribute('width')),
      height: Number(element.getAttribute('height'))
    };
  }

  // ---- Panning and zooming ----

  function view(state) {
    const box = state.svg.viewBox.baseVal;
    return { x: box.x, y: box.y, width: box.width, height: box.height };
  }

  function fitOf(state) {
    const box = state.svg.dataset.fit.split(' ').map(Number);
    return { x: box[0], y: box[1], width: box[2], height: box[3] };
  }

  // The view that shows the whole map as large as it goes, in the middle of the part of the svg the floating bars
  // leave clear. Its shape matches the svg's, so the map lands exactly there.
  function wholeView(state) {
    const whole = fitOf(state);
    const frame = state.svg.getBoundingClientRect();
    const stage = state.svg.closest('[data-map-stage]');
    const marker = stage ? stage.querySelector('[data-map-clear]') : null;
    const clear = marker ? marker.getBoundingClientRect() : frame;
    if (frame.width <= 0 || frame.height <= 0 || clear.width <= 0 || clear.height <= 0) {
      return whole;
    }

    const scale = Math.min(clear.width / whole.width, clear.height / whole.height);
    const left = clear.left - frame.left + (clear.width - whole.width * scale) / 2;
    const top = clear.top - frame.top + (clear.height - whole.height * scale) / 2;
    return { x: whole.x - left / scale, y: whole.y - top / scale, width: frame.width / scale, height: frame.height / scale };
  }

  function showWhole(state) {
    setView(state, wholeView(state));
    state.whole = true;
  }

  // Any other view is one the finger or the mouse chose, and stays as it is.
  function setView(state, box) {
    const value = [box.x, box.y, box.width, box.height].join(' ');
    state.svg.setAttribute('viewBox', value);
    state.overlay.setAttribute('viewBox', value);
    state.whole = false;
  }

  function panBy(state, gesture, dx, dy) {
    const scale = gesture.matrix ? gesture.matrix.a : 1;
    setView(state, { x: gesture.view.x - dx / scale, y: gesture.view.y - dy / scale, width: gesture.view.width, height: gesture.view.height });
  }

  // A view zoomed by ratio, keeping the point anchor where it was.
  function zoomed(box, anchor, ratio) {
    return {
      x: anchor.x - (anchor.x - box.x) * ratio,
      y: anchor.y - (anchor.y - box.y) * ratio,
      width: box.width * ratio,
      height: box.height * ratio
    };
  }

  // Keeps the zoom between a few squares across and a few times the whole map.
  function clampRatio(state, box, ratio) {
    const whole = fitOf(state);
    const width = Math.min(Math.max(box.width * ratio, CLOSEST_VIEW), whole.width * FURTHEST_VIEW);
    return width / box.width;
  }

  function wheel(state, e) {
    e.preventDefault();
    const box = view(state);
    const anchor = point(state, e.clientX, e.clientY);
    if (anchor) {
      setView(state, zoomed(box, anchor, clampRatio(state, box, Math.exp(e.deltaY * WHEEL_ZOOM))));
    }
  }

  function startPinch(state) {
    const fingers = Array.from(state.pointers.values());
    state.gesture = null;
    clearPreview(state);
    const middle = middleOf(fingers[0], fingers[1]);
    state.pinch = {
      distance: Math.max(distance(fingers[0], fingers[1]), 1),
      middle: middle,
      anchor: point(state, middle.x, middle.y),
      matrix: state.svg.getScreenCTM(),
      view: view(state)
    };
  }

  // The fingers' starting middle stays under their middle now, at the zoom their spread gives.
  function pinch(state) {
    const fingers = Array.from(state.pointers.values());
    const start = state.pinch;
    if (!start.anchor || !start.matrix || fingers.length < 2) {
      return;
    }

    const ratio = clampRatio(state, start.view, start.distance / Math.max(distance(fingers[0], fingers[1]), 1));
    const box = zoomed(start.view, start.anchor, ratio);
    const middle = middleOf(fingers[0], fingers[1]);
    const scale = start.matrix.a / ratio;
    box.x -= (middle.x - start.middle.x) / scale;
    box.y -= (middle.y - start.middle.y) / scale;
    setView(state, box);
  }

  // ---- Preview layer ----

  function preview(state, tag, attributes) {
    const element = document.createElementNS(SVG, tag);
    Object.keys(attributes).forEach(function (name) {
      element.setAttribute(name, attributes[name]);
    });
    state.overlay.appendChild(element);
    return element;
  }

  // One outline showing where a dragged or resized part will go: a box, or a line for an exit's gap.
  function ghost(state, box) {
    clearPreview(state);
    if (box.width === 0 || box.height === 0) {
      preview(state, 'line', { x1: box.x, y1: box.y, x2: box.x + box.width, y2: box.y + box.height, class: 'mm-ghost' });
    } else {
      preview(state, 'rect', { x: box.x, y: box.y, width: box.width, height: box.height, class: 'mm-ghost' });
    }
  }

  function clearPreview(state) {
    while (state.overlay.firstChild) {
      state.overlay.removeChild(state.overlay.firstChild);
    }
  }

  // ---- Helpers ----

  function point(state, clientX, clientY) {
    const matrix = state.svg.getScreenCTM();
    if (!matrix) {
      return null;
    }

    const p = new DOMPoint(clientX, clientY).matrixTransform(matrix.inverse());
    return { x: p.x, y: p.y };
  }

  function marginOf(state) {
    return Number(state.svg.dataset.margin || 0);
  }

  function snapOf(state) {
    return Number(state.svg.dataset.snap || 1);
  }

  function distance(a, b) {
    return Math.hypot(a.x - b.x, a.y - b.y);
  }

  function middleOf(a, b) {
    return { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 };
  }

  // Tells C#, then clears the preview once C# has drawn the change, so nothing flickers in between.
  function send(state, method) {
    const args = Array.prototype.slice.call(arguments, 2);
    return state.dotnet.invokeMethodAsync.apply(state.dotnet, [method].concat(args))
      .catch(function () { })
      .then(function () { clearPreview(state); });
  }

  window.Sharpen = window.Sharpen || {};
  window.Sharpen.mapMaker = { attach: attach, detach: detach, setTool: setTool, fit: fit };
})();
