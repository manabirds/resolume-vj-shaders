/**
 * Kiwami VJ-Deck — Background WebGL2 Thumbnail Worker (OffscreenCanvas)
 * Single WebGL2 context inside a dedicated Worker to keep the main thread
 * and Deck A/B 60fps render loop completely unblocked.
 */
'use strict';

const THUMB_W = 192;
const THUMB_H = 108;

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

function transpileISFMinimal(rawSource, isEffectSlot) {
  let src = String(rawSource || '');
  if (!src.includes('\n') && src.includes('\\n')) {
    src = src.replace(/\\n/g, '\n');
  }
  let meta = {};
  let body = src;
  const m = src.match(/^\s*\/\*\s*(\{[\s\S]*?\})\s*\*\//);
  if (m) {
    try { meta = JSON.parse(m[1]); } catch (_) { meta = {}; }
    body = src.slice(m[0].length).trimStart();
  }

  const rawInputs = meta.INPUTS || meta.inputs || meta.parameters || [];
  const params = [];
  const uniformDecls = [];
  let isEffect = Boolean(isEffectSlot);
  const inputNames = [];
  const hostReservedNames = new Set([
    'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
    'audioVolume', 'audioBass', 'audioMed', 'audioHigh', 'bpm', 'phase',
    'inputImage', 'inputTexture',
    'u_resolution', 'u_time', 'u_deltaTime', 'u_frame',
    'u_blackCut', 'u_gain', 'u_hueShift', 'u_inputTex',
    'isf_FragNormCoord', 'vv_FragNormCoord', 'fragColor', 'v_uv',
  ]);
  const seenInputNames = new Set();

  for (const inp of rawInputs) {
    const name = inp.NAME || inp.name;
    const type = String(inp.TYPE || inp.type || 'float').toLowerCase();
    if (!name) continue;
    if (type === 'image') {
      isEffect = true;
      if (!seenInputNames.has(name)) {
        inputNames.push(name);
        seenInputNames.add(name);
      }
      continue;
    }
    if (hostReservedNames.has(name) || seenInputNames.has(name)) continue;
    seenInputNames.add(name);
    inputNames.push(name);
    if (type === 'audiofft' || type === 'audio') continue;
    if (type === 'bool') {
      uniformDecls.push(`uniform bool ${name};`);
      params.push({ name, type: 'bool', value: Boolean(inp.DEFAULT ?? inp.default ?? false) });
    } else if (type === 'color') {
      uniformDecls.push(`uniform vec4 ${name};`);
      const d = inp.DEFAULT || inp.default || [0, 0.9, 1, 1];
      params.push({ name, type: 'color', value: Array.isArray(d) ? d : [0, 0.9, 1, 1] });
    } else {
      uniformDecls.push(`uniform float ${name};`);
      const min = Number(inp.MIN ?? inp.min ?? 0);
      const max = Number(inp.MAX ?? inp.max ?? 1);
      const def = Number(inp.DEFAULT ?? inp.default ?? (min + max) * 0.5);
      params.push({ name, type: 'float', value: def });
    }
  }

  const allStrip = inputNames.concat([
    'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
    'audioVolume', 'audioBass', 'audioMed', 'audioHigh', 'bpm', 'phase', 'inputImage', 'inputTexture',
  ]);
  for (const u of allStrip) {
    const esc = u.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    body = body.replace(new RegExp(`^\\s*uniform\\s+(?:(?:lowp|mediump|highp)\\s+)?\\w+\\s+${esc}\\s*(?:=[^;]+)?\\s*;.*$`, 'gm'), '');
  }
  body = body.replace(/^\s*#version\s+.*$/gm, '');
  body = body.replace(/^\s*#extension\s+GL_OES_standard_derivatives\s*:.*$/gm, '');
  body = body.replace(/^\s*precision\s+(?:lowp|mediump|highp)\s+float\s*;.*$/gm, '');
  body = body.replace(/\bsmoothStep\s*\(/g, 'smoothstep(');
  body = body.replace(/\btexture2D\s*\(/g, 'texture(');
  body = body.replace(/\bgl_FragColor\b/g, 'fragColor');

  const inputSet = new Set(inputNames);
  if (!inputSet.has('active') && /\bactive\b/.test(body)) {
    body = body.replace(/\bactive\b/g, '_isf_active');
  }
  for (const u of allStrip) {
    const esc = u.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    const fnDefRe = new RegExp(`\\b(?:void|float|int|bool|vec[234]|mat[234])\\s+${esc}\\s*\\(`);
    if (fnDefRe.test(body)) {
      body = body.replace(new RegExp(`\\b${esc}\\s*\\(`, 'g'), `_isf_fn_${u}(`);
    }
  }
  body = body.replace(/\b(float\s*\([^()]+\))\s*%\s*(\d+\.\d*|\.\d+|\d+\b)/g, (_, a, b) => {
    const rhs = b.includes('.') ? b : `${b}.0`;
    return `mod(${a}, ${rhs})`;
  });
  body = body.replace(/([a-zA-Z_]\w*(?:\s*\([^()]*\))?)\s*%\s*(\d+\.\d*|\.\d+)/g, 'mod($1, $2)');

  const compatDefs = [];
  const hasDecl = (id) => inputSet.has(id) || new RegExp(`\\b(?:uniform|const|float|int|vec[234])\\s+${id}\\b`).test(body);
  if (/\baudioLow\b/.test(body) && !hasDecl('audioLow')) compatDefs.push('#define audioLow audioBass');
  if (/\baudioMid\b/.test(body) && !hasDecl('audioMid')) compatDefs.push('#define audioMid audioMed');
  if (/\baudioTreble\b/.test(body) && !hasDecl('audioTreble')) compatDefs.push('#define audioTreble audioHigh');
  if (/\btime\b/.test(body) && !hasDecl('time') && !/\bfloat\s+time\s*=/.test(body)) compatDefs.push('#define time TIME');
  if (/\bsaturate\s*\(/.test(body) && !/\bsaturate\s*\([^)]*\)\s*\{/.test(body)) compatDefs.push('#define saturate(x) clamp((x), 0.0, 1.0)');

  const polyfills = [];
  if (/\brgb2hsv\s*\(/.test(body) && !/\bvec3\s+rgb2hsv\s*\(/.test(body)) {
    polyfills.push(`vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}`);
  }
  if (/\bhsv2rgb\s*\(/.test(body) && !/\bvec3\s+hsv2rgb\s*\(/.test(body)) {
    polyfills.push(`vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}`);
  }
  if (/\brot\s*\(/.test(body) && !/\bmat2\s+rot\s*\(/.test(body)) {
    polyfills.push(`mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }`);
  }

  const hasMain = /\bvoid\s+main\s*\(\s*(?:void\s*)?\)/.test(body);
  if (hasMain) {
    body = body.replace(/\bvoid\s+main\s*\(\s*(?:void\s*)?\)/, 'void _isf_main()');
  }

  const header = `#version 300 es
precision highp float;
in vec2 v_uv;
out vec4 fragColor;
uniform vec2  u_resolution;
uniform float u_time;
uniform float u_deltaTime;
uniform int   u_frame;
uniform float bpm;
uniform float phase;
uniform float audioVolume;
uniform float audioBass;
uniform float audioMed;
uniform float audioHigh;
uniform float u_blackCut;
uniform float u_gain;
uniform float u_hueShift;
uniform sampler2D u_inputTex;
#define RENDERSIZE u_resolution
#define TIME u_time
#define TIMEDELTA u_deltaTime
#define FRAMEINDEX u_frame
#define PASSINDEX 0
#define isf_FragNormCoord v_uv
#define vv_FragNormCoord v_uv
#define IMG_NORM_PIXEL(s, c) texture(u_inputTex, clamp((c), vec2(0.0), vec2(1.0)))
#define IMG_PIXEL(s, c) texture(u_inputTex, clamp((c) / max(u_resolution, vec2(1.0)), vec2(0.0), vec2(1.0)))
#define IMG_THIS_PIXEL(s) texture(u_inputTex, v_uv)
#define IMG_THIS_NORM_PIXEL(s) texture(u_inputTex, v_uv)
${compatDefs.join('\n')}
${uniformDecls.join('\n')}
${polyfills.join('\n')}
`;

  const footer = hasMain ? `
vec3 _vjHueRot(vec3 col, float shift) {
  if (abs(shift) < 0.001) return col;
  float a = shift * 6.2831853;
  float c = cos(a), s = sin(a);
  vec3 k = vec3(0.57735);
  return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}
void main() {
  fragColor = vec4(0.0, 0.0, 0.0, 1.0);
  _isf_main();
  vec3 _c = max(fragColor.rgb, vec3(0.0));
  _c = max(_c - vec3(u_blackCut), vec3(0.0)) / max(1.0 - u_blackCut, 0.001);
  _c = _vjHueRot(_c, u_hueShift) * u_gain;
  float _pk = max(_c.r, max(_c.g, _c.b));
  if (_pk > 0.78) {
    float _ov = _pk - 0.78;
    _c *= (0.78 + _ov * 0.22 / (0.22 + _ov)) / _pk;
  }
  fragColor.rgb = clamp(_c, 0.0, 1.0);
}
` : '';

  return { glsl: header + body + footer, params, isEffect };
}

let canvas = null;
let gl = null;
let vao = null;
let vsShader = null;

function ensureGL() {
  if (gl) return true;
  if (typeof OffscreenCanvas === 'undefined') return false;
  try {
    canvas = new OffscreenCanvas(THUMB_W, THUMB_H);
    gl = canvas.getContext('webgl2', { preserveDrawingBuffer: true, alpha: false, antialias: false });
    if (!gl) return false;
    vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    vsShader = gl.createShader(gl.VERTEX_SHADER);
    gl.shaderSource(vsShader, FULLSCREEN_VS);
    gl.compileShader(vsShader);
    if (!gl.getShaderParameter(vsShader, gl.COMPILE_STATUS)) {
      gl = null;
      return false;
    }
    return true;
  } catch (_) {
    gl = null;
    return false;
  }
}

async function encodeCanvasBlob() {
  if (!canvas || typeof canvas.convertToBlob !== 'function') return null;
  try {
    const blob = await canvas.convertToBlob({ type: 'image/webp', quality: 0.72 });
    if (blob && blob.size > 0) return blob;
  } catch (_) {}
  try {
    return await canvas.convertToBlob({ type: 'image/jpeg', quality: 0.76 });
  } catch (_) {
    return null;
  }
}

async function renderItem(item) {
  if (!ensureGL() || !item || !item.file || item.fx) return null;
  const controller = typeof AbortController !== 'undefined' ? new AbortController() : null;
  const timer = controller ? setTimeout(() => controller.abort(), 2600) : null;
  try {
    const resp = await fetch(item.file, controller ? { signal: controller.signal } : undefined);
    if (!resp.ok) return null;
    const src = await resp.text();
    const parsed = transpileISFMinimal(src, false);

    const fs = gl.createShader(gl.FRAGMENT_SHADER);
    gl.shaderSource(fs, parsed.glsl);
    gl.compileShader(fs);
    if (!gl.getShaderParameter(fs, gl.COMPILE_STATUS)) {
      gl.deleteShader(fs);
      return null;
    }

    const prog = gl.createProgram();
    gl.attachShader(prog, vsShader);
    gl.attachShader(prog, fs);
    gl.linkProgram(prog);
    gl.deleteShader(fs);
    if (!gl.getProgramParameter(prog, gl.LINK_STATUS)) {
      gl.deleteProgram(prog);
      return null;
    }

    gl.viewport(0, 0, THUMB_W, THUMB_H);
    gl.clearColor(0, 0, 0, 1);
    gl.clear(gl.COLOR_BUFFER_BIT);
    gl.useProgram(prog);

    const u = (n) => gl.getUniformLocation(prog, n);
    gl.uniform2f(u('u_resolution'), THUMB_W, THUMB_H);
    gl.uniform1f(u('u_time'), 2.4);
    gl.uniform1f(u('u_deltaTime'), 0.016);
    gl.uniform1i(u('u_frame'), 120);
    gl.uniform1f(u('bpm'), 138);
    gl.uniform1f(u('phase'), 0.25);
    gl.uniform1f(u('audioVolume'), 0.5);
    gl.uniform1f(u('audioBass'), 0.65);
    gl.uniform1f(u('audioMed'), 0.45);
    gl.uniform1f(u('audioHigh'), 0.4);
    gl.uniform1f(u('u_blackCut'), 0.01);
    gl.uniform1f(u('u_gain'), 1.1);
    gl.uniform1f(u('u_hueShift'), 0.0);

    for (const p of parsed.params) {
      const loc = u(p.name);
      if (!loc) continue;
      if (p.type === 'bool') gl.uniform1i(loc, p.value ? 1 : 0);
      else if (p.type === 'color') {
        const c = p.value || [0, 0.9, 1, 1];
        gl.uniform4f(loc, c[0], c[1], c[2], 1);
      } else {
        gl.uniform1f(loc, Number(p.value));
      }
    }

    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.deleteProgram(prog);
    return await encodeCanvasBlob();
  } catch (_) {
    return null;
  } finally {
    if (timer) clearTimeout(timer);
  }
}

self.onmessage = async (ev) => {
  const msg = ev.data;
  if (!msg) return;
  if (msg.type === 'init') {
    const ok = ensureGL();
    self.postMessage({ type: 'init-result', ok });
    return;
  }
  if (msg.type === 'render') {
    const blob = await renderItem(msg.item);
    self.postMessage({ type: 'render-result', jobId: msg.jobId, id: msg.item?.id, ok: Boolean(blob), blob: blob || null });
  }
};
