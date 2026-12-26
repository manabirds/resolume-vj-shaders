/*
 * VJ audio-reactive overlay logic (v1).
 * Pure logic only: no DOM, no audio devices, no network. Loaded by
 * control.html (computes band energies from the same analyser used for
 * BPM detection) and by player.html (turns levels into capped overlay
 * parameters), and by unit tests under Node (UMD export at the bottom).
 *
 * Safety caps live here so no caller can exceed them: overlay opacity
 * is hard-capped, and onset pulses are rate-limited to at most
 * 3 flashes per second (photosensitivity guard).
 */
(function (root) {
'use strict';

var MAX_OPACITY = 0.35;        // hard cap for any overlay layer
var FLASH_MIN_INTERVAL_MS = 334; // <= 3 onset flashes per second
var BANDS = {
  low: [40, 160],              // kick / bass
  mid: [160, 2000],            // body / synths
  high: [2000, 8000]           // hats / air
};
var MODES = ['glow', 'ring', 'edge'];
var ROUTING_SOURCES = ['low', 'mid', 'high', 'onset', 'downbeat'];

function clamp01(v) {
  v = parseFloat(v);
  if (!isFinite(v)) return 0;
  return v < 0 ? 0 : v > 1 ? 1 : v;
}

// Mean magnitude (0..1) of analyser byte-frequency bins in [loHz, hiHz].
function bandEnergy(bins, sampleRate, loHz, hiHz) {
  if (!bins || !bins.length || !(sampleRate > 0)) return 0;
  var nyquist = sampleRate / 2;
  var lo = Math.max(0, Math.floor(loHz / nyquist * bins.length));
  var hi = Math.min(bins.length - 1, Math.ceil(hiHz / nyquist * bins.length));
  if (hi < lo) return 0;
  var sum = 0;
  for (var i = lo; i <= hi; i++) sum += bins[i];
  return clamp01((sum / (hi - lo + 1)) / 255);
}

function bandEnergies(bins, sampleRate, opts) {
  opts = opts && typeof opts === 'object' ? opts : {};
  var loHz = isFinite(opts.lowCutHz) ? Math.max(20, Math.min(120, Number(opts.lowCutHz))) : BANDS.low[0];
  var gate = isFinite(opts.gateThreshold) ? clamp01(opts.gateThreshold) : 0;
  var rawLow = bandEnergy(bins, sampleRate, loHz, BANDS.low[1]);
  var low = gate > 0 ? clamp01((rawLow - gate) / Math.max(0.01, 1 - gate)) : rawLow;
  return {
    low: low,
    mid: bandEnergy(bins, sampleRate, BANDS.mid[0], BANDS.mid[1]),
    high: bandEnergy(bins, sampleRate, BANDS.high[0], BANDS.high[1])
  };
}

// Attack/decay smoothing per band plus a rate-limited onset pulse.
// push(levels, onset, tMs) returns the smoothed state
// {low, mid, high, pulse} with every field in 0..1.
function FxSmoother(opts) {
  opts = opts || {};
  this.attack = opts.attack != null ? opts.attack : 0.55;
  this.decay = opts.decay != null ? opts.decay : 0.12;
  this.pulseDecayMs = opts.pulseDecayMs || 260;
  this.flashMinIntervalMs = Math.max(FLASH_MIN_INTERVAL_MS,
    opts.flashMinIntervalMs || FLASH_MIN_INTERVAL_MS);
  this.state = { low: 0, mid: 0, high: 0, pulse: 0 };
  this.lastPulseAt = -Infinity;
  this.lastT = null;
}
FxSmoother.prototype.push = function (levels, onset, tMs) {
  levels = levels || {};
  var self = this;
  ['low', 'mid', 'high'].forEach(function (k) {
    var target = clamp01(levels[k]);
    var cur = self.state[k];
    var coef = target > cur ? self.attack : self.decay;
    self.state[k] = clamp01(cur + (target - cur) * coef);
  });
  // Pulse decays exponentially; a new onset may retrigger it only
  // after the flash interval, however strong the input is.
  if (this.lastT != null && tMs > this.lastT) {
    this.state.pulse *= Math.exp(-(tMs - this.lastT) / this.pulseDecayMs);
    if (this.state.pulse < 0.001) this.state.pulse = 0;
  }
  this.lastT = tMs;
  if (onset && tMs - this.lastPulseAt >= this.flashMinIntervalMs) {
    this.state.pulse = 1;
    this.lastPulseAt = tMs;
  }
  return {
    low: this.state.low, mid: this.state.mid,
    high: this.state.high, pulse: this.state.pulse
  };
};
FxSmoother.prototype.reset = function () {
  this.state = { low: 0, mid: 0, high: 0, pulse: 0 };
  this.lastPulseAt = -Infinity;
  this.lastT = null;
};

function normalizeRouting(raw) {
  raw = raw && typeof raw === 'object' ? raw : {};
  function pick(v, def) { return ROUTING_SOURCES.indexOf(v) !== -1 ? v : def; }
  return {
    glow: pick(raw.glow, 'low'),
    ring: pick(raw.ring, 'onset'),
    edge: pick(raw.edge, 'high')
  };
}

function normalizeSettings(settings) {
  settings = settings || {};
  return {
    enabled: !!settings.enabled,
    mode: MODES.indexOf(settings.mode) !== -1 ? settings.mode : 'glow',
    intensity: clamp01(settings.intensity != null ? settings.intensity : 0.6),
    routing: normalizeRouting(settings.routing)
  };
}

function resolveRouteVal(src, low, mid, high, pulse, downbeat) {
  if (src === 'mid') return mid;
  if (src === 'high') return high;
  if (src === 'onset') return pulse;
  if (src === 'downbeat') return downbeat;
  return low;
}

// Turn smoothed levels into overlay layer parameters for player.html.
// Every opacity is capped at MAX_OPACITY * intensity, so even a
// full-scale input cannot produce a full-screen white flash.
function overlayParams(levels, settings) {
  var s = normalizeSettings(settings);
  var zero = { glowOpacity: 0, ringOpacity: 0, ringScale: 0.6,
               edgeOpacity: 0, hueDeg: 0 };
  if (!s.enabled) return zero;
  levels = levels || {};
  var low = clamp01(levels.low), mid = clamp01(levels.mid),
      high = clamp01(levels.high), pulse = clamp01(levels.pulse),
      downbeat = levels.downbeat != null ? clamp01(levels.downbeat) : pulse;
  var rGlow = resolveRouteVal(s.routing.glow, low, mid, high, pulse, downbeat);
  var rRing = resolveRouteVal(s.routing.ring, low, mid, high, pulse, downbeat);
  var rEdge = resolveRouteVal(s.routing.edge, low, mid, high, pulse, downbeat);
  var cap = MAX_OPACITY * s.intensity;
  var out = { glowOpacity: 0, ringOpacity: 0, ringScale: 0.6,
              edgeOpacity: 0, hueDeg: Math.round(200 + high * 120) };
  if (s.mode === 'glow') {
    out.glowOpacity = Math.min(cap, cap * (0.75 * Math.max(rGlow, mid * 0.6) + 0.45 * rRing));
    out.edgeOpacity = Math.min(cap * 0.6, cap * 0.6 * rEdge);
  } else if (s.mode === 'ring') {
    out.ringOpacity = Math.min(cap, cap * rRing);
    out.ringScale = 0.6 + 0.9 * (1 - rRing);
    out.glowOpacity = Math.min(cap * 0.4, cap * 0.4 * rGlow);
  } else { // edge
    out.edgeOpacity = Math.min(cap, cap * (0.8 * rEdge + 0.4 * rRing));
    out.glowOpacity = Math.min(cap * 0.3, cap * 0.3 * rGlow);
  }
  return out;
}

var api = {
  MAX_OPACITY: MAX_OPACITY,
  FLASH_MIN_INTERVAL_MS: FLASH_MIN_INTERVAL_MS,
  BANDS: BANDS,
  MODES: MODES,
  ROUTING_SOURCES: ROUTING_SOURCES,
  clamp01: clamp01,
  bandEnergy: bandEnergy,
  bandEnergies: bandEnergies,
  FxSmoother: FxSmoother,
  normalizeSettings: normalizeSettings,
  overlayParams: overlayParams
};
root.VJAudioFx = api;
if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
