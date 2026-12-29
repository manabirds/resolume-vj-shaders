/**
 * Kiwami VJ-Stage — Lightweight GLSL v3 A/B Crossfade Player
 * Reuses window.VJShaderEngine.transpileISF from ./studio/isf-engine.js (no duplicated transpiler).
 * Max 2 WebGL2 contexts (#glslSlotA / #glslSlotB). Stops inactive / hidden rAF loops immediately.
 */
window.stageGlslPlayer = (function () {
  'use strict';

  const FULLSCREEN_VS = `#version 300 es
    precision highp float;
    const vec2 POS[3] = vec2[3](vec2(-1.0, -1.0), vec2(3.0, -1.0), vec2(-1.0, 3.0));
    out vec2 v_uv;
    void main() {
      vec2 p = POS[gl_VertexID];
      gl_Position = vec4(p, 0.0, 1.0);
      v_uv = p * 0.5 + 0.5;
    }
  `;

  // Palette table matching Stage #paletteSelect (0:Default..5:Sakura)
  const PALETTES = [
    { hueShift: 0.0, cssHue: 0, cssSat: 1.0 },
    { hueShift: 0.52, cssHue: 185, cssSat: 1.25 },
    { hueShift: 0.96, cssHue: 345, cssSat: 1.3 },
    { hueShift: 0.36, cssHue: 130, cssSat: 1.2 },
    { hueShift: 0.56, cssHue: 200, cssSat: 0.45 },
    { hueShift: 0.88, cssHue: 315, cssSat: 1.15 },
  ];

  const DEFAULT_FADE_MS = 800;

  let container = null;
  let slots = []; // [slotA, slotB]
  let activeIdx = 0;
  let fadeTimer = 0;
  let isVisible = false;
  let paletteIdx = 0;
  let baseSpeed = 1.0;
  let baseIntensity = 1.0;
  let loadSeq = 0;

  function createSlot(canvasId) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) {
      console.error(`[stageGlslPlayer] Missing canvas #${canvasId}`);
      return null;
    }
    const gl = canvas.getContext('webgl2', {
      alpha: true,
      antialias: false,
      depth: false,
      stencil: false,
      preserveDrawingBuffer: false,
      powerPreference: 'high-performance',
    });
    if (!gl) {
      console.error(`[stageGlslPlayer] WebGL2 unavailable for #${canvasId}`);
    }
    return {
      id: canvasId,
      canvas,
      gl,
      vao: gl ? gl.createVertexArray() : null,
      program: null,
      uniforms: {},
      entry: null,
      rafId: 0,
      startTime: 0,
      lastTime: 0,
      running: false,
    };
  }

  function ensureInit() {
    if (container && slots.length === 2) return true;
    container = document.getElementById('glslStageWrap');
    const a = createSlot('glslSlotA');
    const b = createSlot('glslSlotB');
    if (!container || !a || !b) return false;
    slots = [a, b];
    resizeSlots();
    window.addEventListener('resize', resizeSlots);
    return true;
  }

  function resizeSlots() {
    const dpr = Math.min(window.devicePixelRatio || 1, 2);
    const w = Math.max(1, Math.floor(window.innerWidth * dpr));
    const h = Math.max(1, Math.floor(window.innerHeight * dpr));
    for (const s of slots) {
      if (!s || !s.canvas) continue;
      if (s.canvas.width !== w || s.canvas.height !== h) {
        s.canvas.width = w;
        s.canvas.height = h;
      }
      if (s.gl) s.gl.viewport(0, 0, w, h);
    }
  }

  function compileShader(gl, type, src) {
    const sh = gl.createShader(type);
    gl.shaderSource(sh, src);
    gl.compileShader(sh);
    if (!gl.getShaderParameter(sh, gl.COMPILE_STATUS)) {
      const log = gl.getShaderInfoLog(sh) || 'unknown compile error';
      gl.deleteShader(sh);
      throw new Error(log);
    }
    return sh;
  }

  function buildProgram(gl, fragSrc) {
    const vs = compileShader(gl, gl.VERTEX_SHADER, FULLSCREEN_VS);
    let fs = null;
    try {
      fs = compileShader(gl, gl.FRAGMENT_SHADER, fragSrc);
      const prog = gl.createProgram();
      gl.attachShader(prog, vs);
      gl.attachShader(prog, fs);
      gl.linkProgram(prog);
      if (!gl.getProgramParameter(prog, gl.LINK_STATUS)) {
        const log = gl.getProgramInfoLog(prog) || 'unknown link error';
        gl.deleteProgram(prog);
        throw new Error(log);
      }
      return prog;
    } finally {
      gl.deleteShader(vs);
      if (fs) gl.deleteShader(fs);
    }
  }

  function stopSlot(slot) {
    if (!slot) return;
    slot.running = false;
    if (slot.rafId) {
      cancelAnimationFrame(slot.rafId);
      slot.rafId = 0;
    }
  }

  function applyCssFallback(entry) {
    if (!container) return;
    const pal = PALETTES[paletteIdx] || PALETTES[0];
    const parts = [];
    if (entry && !entry.hasHueShift && pal.cssHue !== 0) {
      parts.push(`hue-rotate(${pal.cssHue}deg)`);
    }
    if (entry && !entry.hasHueShift && pal.cssSat !== 1.0) {
      parts.push(`saturate(${pal.cssSat})`);
    }
    if (entry && !entry.hasIntensity) {
      const mul = Number(entry.defaultIntensityMul || 1.0);
      const bright = Math.max(0.15, Math.min(2.0, baseIntensity * mul));
      parts.push(`brightness(${bright.toFixed(3)})`);
    }
    container.style.filter = parts.join(' ');
  }

  function startSlotLoop(slot) {
    if (!slot || !slot.gl || !slot.program) return;
    stopSlot(slot);
    slot.running = true;
    slot.startTime = performance.now();
    slot.lastTime = slot.startTime;

    function tick(now) {
      if (!slot.running || !isVisible) return;
      const gl = slot.gl;
      const t = (now - slot.startTime) * 0.001;
      const entry = slot.entry || {};
      const speedMul = Number(entry.defaultSpeedMul || 1.0);
      const intMul = Number(entry.defaultIntensityMul || 1.0);
      const effSpeed = baseSpeed * speedMul;
      const effInt = Math.max(0.0, Math.min(2.0, baseIntensity * intMul));
      const pal = PALETTES[paletteIdx] || PALETTES[0];

      gl.viewport(0, 0, slot.canvas.width, slot.canvas.height);
      gl.clearColor(0, 0, 0, 0);
      gl.clear(gl.COLOR_BUFFER_BIT);
      gl.useProgram(slot.program);
      if (slot.vao) gl.bindVertexArray(slot.vao);

      const u = slot.uniforms;
      const bpmEl = document.getElementById('bpmInput');
      const bpm = Math.max(40, Math.min(240, Number(bpmEl && bpmEl.value) || 138));
      const beatPhase = ((t * bpm) / 60) % 1.0;
      const pulse = Math.pow(1.0 - beatPhase, 2.2);
      const midPulse = 0.45 + 0.35 * Math.sin(t * bpm * Math.PI / 60);
      const highPulse = 0.35 + 0.35 * Math.sin(t * bpm * Math.PI / 30);

      if (u.u_time) gl.uniform1f(u.u_time, t * effSpeed);
      if (u.u_resolution) gl.uniform2f(u.u_resolution, slot.canvas.width, slot.canvas.height);
      if (u.u_frame) gl.uniform1i(u.u_frame, Math.floor(t * 60));
      if (u.u_deltaTime) gl.uniform1f(u.u_deltaTime, Math.max(0.001, (now - slot.lastTime) * 0.001));
      if (u.bpm) gl.uniform1f(u.bpm, bpm);
      if (u.phase) gl.uniform1f(u.phase, beatPhase);
      if (u.audioVolume) gl.uniform1f(u.audioVolume, 0.55 + 0.35 * pulse);
      if (u.audioBass) gl.uniform1f(u.audioBass, 0.35 + 0.55 * pulse);
      if (u.audioMed) gl.uniform1f(u.audioMed, midPulse);
      if (u.audioHigh) gl.uniform1f(u.audioHigh, highPulse);
      if (u.u_gain) gl.uniform1f(u.u_gain, 1.0);
      if (u.u_blackCut) gl.uniform1f(u.u_blackCut, 0.0);
      if (u.u_hueShift) gl.uniform1f(u.u_hueShift, entry.hasHueShift ? 0.0 : pal.hueShift);
      if (entry.hasSpeed && u.uSpeed) gl.uniform1f(u.uSpeed, effSpeed);
      if (entry.hasHueShift && u.uHueShift) gl.uniform1f(u.uHueShift, pal.hueShift);
      if (entry.hasIntensity && u.uIntensity) gl.uniform1f(u.uIntensity, effInt);

      // Apply each ISF INPUT default (isf-engine.js returns lowercase { name, type, value, def })
      if (Array.isArray(slot.params)) {
        for (const p of slot.params) {
          if (!p) continue;
          const pName = p.name || p.NAME;
          if (!pName || pName === 'uSpeed' || pName === 'uHueShift' || pName === 'uIntensity') continue;
          const loc = slot.paramLocs && slot.paramLocs[pName];
          if (!loc) continue;
          const pType = p.type || p.TYPE;
          const pVal = p.value !== undefined ? p.value : (p.def !== undefined ? p.def : p.DEFAULT);
          if (pVal === undefined) continue;
          if (pType === 'float') gl.uniform1f(loc, Number(pVal));
          else if (pType === 'bool') gl.uniform1i(loc, pVal ? 1 : 0);
          else if (pType === 'long') gl.uniform1i(loc, Math.round(Number(pVal)));
          else if (pType === 'color' && Array.isArray(pVal) && pVal.length >= 3) {
            gl.uniform4f(loc, Number(pVal[0]), Number(pVal[1]), Number(pVal[2]), pVal[3] !== undefined ? Number(pVal[3]) : 1.0);
          } else if (pType === 'point2D' && Array.isArray(pVal) && pVal.length >= 2) {
            gl.uniform2f(loc, Number(pVal[0]), Number(pVal[1]));
          }
        }
      }

      gl.drawArrays(gl.TRIANGLES, 0, 3);
      slot.lastTime = now;
      slot.rafId = requestAnimationFrame(tick);
    }

    slot.rafId = requestAnimationFrame(tick);
  }

  function cacheUniforms(gl, prog) {
    const names = [
      'u_time', 'u_resolution', 'u_frame', 'u_deltaTime',
      'bpm', 'phase', 'audioVolume', 'audioBass', 'audioMed', 'audioHigh',
      'u_gain', 'u_blackCut', 'u_hueShift',
      'uSpeed', 'uHueShift', 'uIntensity',
    ];
    const map = {};
    for (const n of names) {
      map[n] = gl.getUniformLocation(prog, n);
    }
    return map;
  }

  async function load(entry, fadeMs = DEFAULT_FADE_MS) {
    if (!entry || !entry.file) {
      console.warn('[stageGlslPlayer] Invalid manifest entry', entry);
      return false;
    }
    if (!ensureInit()) return false;

    const engine = window.VJShaderEngine;
    if (!engine || typeof engine.transpileISF !== 'function') {
      console.error('[stageGlslPlayer] VJShaderEngine.transpileISF not available. Check studio/isf-engine.js.');
      return false;
    }

    const seq = ++loadSeq;
    const nextIdx = 1 - activeIdx;
    const nextSlot = slots[nextIdx];
    const prevSlot = slots[activeIdx];
    if (!nextSlot || !nextSlot.gl) return false;

    let raw = '';
    try {
      const resp = await fetch(entry.file);
      if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
      raw = await resp.text();
    } catch (err) {
      console.warn(`[stageGlslPlayer] Failed to fetch ${entry.id} (${entry.file}):`, err);
      return false;
    }
    if (seq !== loadSeq) return false;

    let fragSrc = '';
    let parsedParams = [];
    try {
      const parsed = engine.transpileISF(raw);
      fragSrc = parsed && (parsed.glsl || parsed.fragment || parsed.frag || parsed.fs || parsed.code);
      parsedParams = (parsed && Array.isArray(parsed.params)) ? parsed.params : [];
      if (!fragSrc || typeof fragSrc !== 'string') {
        throw new Error('transpileISF returned empty fragment source');
      }
    } catch (err) {
      console.error(`[stageGlslPlayer] Transpile failed for ${entry.id}:`, err);
      return false;
    }

    let prog = null;
    try {
      prog = buildProgram(nextSlot.gl, fragSrc);
    } catch (err) {
      console.error(`[stageGlslPlayer] WebGL2 compile failed for ${entry.id}:`, err);
      return false;
    }

    if (seq !== loadSeq) {
      nextSlot.gl.deleteProgram(prog);
      return false;
    }

    // Replace program on inactive slot
    if (nextSlot.program) nextSlot.gl.deleteProgram(nextSlot.program);
    nextSlot.program = prog;
    nextSlot.uniforms = cacheUniforms(nextSlot.gl, prog);
    nextSlot.params = parsedParams;
    nextSlot.paramLocs = {};
    for (const p of parsedParams) {
      const pName = p && (p.name || p.NAME);
      if (pName) nextSlot.paramLocs[pName] = nextSlot.gl.getUniformLocation(prog, pName);
    }
    nextSlot.entry = entry;

    isVisible = true;
    container.style.display = 'block';
    applyCssFallback(entry);
    startSlotLoop(nextSlot);

    // Crossfade via CSS opacity
    nextSlot.canvas.style.transition = `opacity ${fadeMs}ms ease`;
    prevSlot.canvas.style.transition = `opacity ${fadeMs}ms ease`;
    nextSlot.canvas.style.opacity = '1';
    prevSlot.canvas.style.opacity = '0';

    if (fadeTimer) clearTimeout(fadeTimer);
    activeIdx = nextIdx;
    fadeTimer = setTimeout(() => {
      stopSlot(prevSlot);
      fadeTimer = 0;
    }, fadeMs + 40);

    return true;
  }

  function stop() {
    isVisible = false;
    loadSeq++;
    if (fadeTimer) {
      clearTimeout(fadeTimer);
      fadeTimer = 0;
    }
    for (const s of slots) stopSlot(s);
    if (container) {
      container.style.display = 'none';
      container.style.filter = '';
    }
  }

  function setPalette(idx) {
    const n = Number(idx);
    paletteIdx = Number.isFinite(n) && n >= 0 && n < PALETTES.length ? n : 0;
    const active = slots[activeIdx];
    if (active && active.entry) applyCssFallback(active.entry);
  }

  function setSpeed(val) {
    const n = Number(val);
    if (Number.isFinite(n)) baseSpeed = Math.max(0.0, Math.min(4.0, n));
  }

  function setIntensity(val) {
    const n = Number(val);
    if (Number.isFinite(n)) baseIntensity = Math.max(0.0, Math.min(2.0, n));
    const active = slots[activeIdx];
    if (active && active.entry) applyCssFallback(active.entry);
  }

  return { load, stop, setPalette, setSpeed, setIntensity };
})();
