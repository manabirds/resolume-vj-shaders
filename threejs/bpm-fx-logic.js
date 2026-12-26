/*
 * Three.js BPM Sync FX logic (Backlog #29).
 * Pure logic: no DOM, no network. Used by player.html, threejs-output.html,
 * control.html, and Node unit tests.
 *
 * Safety invariants:
 * - Hard opacity cap MAX_OPACITY = 0.35 (never full-screen flash)
 * - Rate-limited flash/strobe/glitch triggers: min interval 334ms (<= 3 Hz)
 */
(function (root) {
  'use strict';

  var MAX_OPACITY = 0.35;
  var MIN_FLASH_INTERVAL_MS = 334; // <= 3 flashes / sec

  var MODES = [
    'light_full',
    'light_center_out',
    'light_edge_soft',
    'light_edge_strong',
    'glitch',
    'rgb_glitch',
    'laser',
    'lidar',
    'soft_strobe',
    'hue_invert',
    'zoom_pulse',
    'mirror'
  ];

  var COOL_MODES = ['light_edge_soft', 'light_full', 'light_center_out'];
  var MID_MODES = ['light_center_out', 'light_edge_strong', 'lidar', 'laser', 'zoom_pulse', 'glitch'];
  var PEAK_MODES = ['laser', 'rgb_glitch', 'glitch', 'zoom_pulse', 'light_edge_strong', 'soft_strobe', 'hue_invert', 'mirror'];

  function clamp01(v) {
    var n = Number(v);
    if (!isFinite(n)) return 0;
    return n < 0 ? 0 : n > 1 ? 1 : n;
  }

  function normalizeSettings(raw) {
    raw = raw && typeof raw === 'object' ? raw : {};
    var mode = MODES.indexOf(raw.mode) !== -1 ? raw.mode : 'light_full';
    return {
      enabled: !!raw.enabled,
      mode: mode,
      autoRotate: raw.autoRotate !== false,
      intensity: clamp01(raw.intensity != null ? raw.intensity : 0.7),
      energy: isFinite(raw.energy) ? Math.max(1, Math.min(5, Number(raw.energy))) : 3.0
    };
  }

  function poolForEnergy(energy) {
    if (energy <= 2.4) return COOL_MODES;
    if (energy >= 3.8) return PEAK_MODES;
    return MID_MODES;
  }

  // Pick mode for the current 16-bar block when autoRotate is enabled.
  function pickModeForBar(barIndex, settings) {
    var s = normalizeSettings(settings);
    if (!s.autoRotate) return s.mode;
    var pool = poolForEnergy(s.energy);
    var block = Math.floor(Math.max(0, barIndex || 0) / 16);
    return pool[block % pool.length];
  }

  function BpmSyncFxEngine() {
    this.lastTriggerAt = -Infinity;
    this.lastBeatIndex = -1;
    this.activeTrigger = 0;
  }

  BpmSyncFxEngine.prototype.reset = function () {
    this.lastTriggerAt = -Infinity;
    this.lastBeatIndex = -1;
    this.activeTrigger = 0;
  };

  // Compute safe frame parameters from (nowMs, bpm, settings).
  BpmSyncFxEngine.prototype.step = function (nowMs, bpm, settings) {
    var s = normalizeSettings(settings);
    if (!s.enabled) {
      return {
        enabled: false, mode: s.mode, opacity: 0, beatPhase: 0,
        barIndex: 0, barPhase: 0, trigger: 0, scale: 1, mirrorX: false, hueDeg: 0, invert: false
      };
    }
    var safeBpm = isFinite(bpm) && bpm > 0 ? Math.max(40, Math.min(240, Number(bpm))) : 138;
    var beatsTotal = (nowMs * 0.001) * (safeBpm / 60);
    var beatIndex = Math.floor(beatsTotal);
    var beatPhase = beatsTotal - beatIndex;
    var barIndex = Math.floor(beatsTotal / 4);
    var barPhase = (beatsTotal % 4) / 4;
    var mode = pickModeForBar(barIndex, s);

    // Rate-limit beat triggers to <= 3/sec (photosensitivity guard)
    if (beatIndex !== this.lastBeatIndex) {
      this.lastBeatIndex = beatIndex;
      if (nowMs - this.lastTriggerAt >= MIN_FLASH_INTERVAL_MS) {
        this.lastTriggerAt = nowMs;
        this.activeTrigger = 1;
      }
    }
    var sinceTrig = nowMs - this.lastTriggerAt;
    var pulse = sinceTrig >= 0 && sinceTrig < 280 ? Math.exp(-sinceTrig / 95) : 0;
    var beatEnv = Math.pow(1 - beatPhase, 2.2);
    var cap = MAX_OPACITY * s.intensity;

    var opacity = 0;
    var scale = 1;
    var mirrorX = false;
    var hueDeg = 0;
    var invert = false;

    if (mode === 'light_full') {
      opacity = Math.min(cap * 0.7, cap * 0.7 * (0.35 + 0.65 * beatEnv));
    } else if (mode === 'light_center_out') {
      opacity = Math.min(cap * 0.85, cap * 0.85 * beatEnv);
    } else if (mode === 'light_edge_soft') {
      opacity = Math.min(cap * 0.5, cap * 0.5 * (0.3 + 0.7 * beatEnv));
    } else if (mode === 'light_edge_strong') {
      opacity = Math.min(cap, cap * beatEnv);
    } else if (mode === 'glitch' || mode === 'rgb_glitch') {
      // Short bursts on beat / bar head, strictly rate-limited
      var isBarHead = (beatIndex % 4) === 0;
      opacity = (isBarHead || pulse > 0.35) ? Math.min(cap, cap * pulse) : 0;
    } else if (mode === 'laser' || mode === 'lidar') {
      opacity = Math.min(cap, cap * (0.25 + 0.75 * beatEnv));
    } else if (mode === 'soft_strobe') {
      opacity = pulse > 0.45 ? Math.min(cap * 0.85, cap * 0.85 * pulse) : 0;
    } else if (mode === 'hue_invert') {
      opacity = Math.min(cap * 0.4, cap * 0.4 * pulse);
      hueDeg = (beatIndex % 2 === 0) ? 180 : 0;
      invert = pulse > 0.55;
    } else if (mode === 'zoom_pulse') {
      opacity = Math.min(cap * 0.35, cap * 0.35 * beatEnv);
      scale = 1 + 0.045 * s.intensity * beatEnv;
    } else if (mode === 'mirror') {
      opacity = Math.min(cap * 0.25, cap * 0.25 * beatEnv);
      mirrorX = (Math.floor(barIndex) % 2) === 1;
    }

    return {
      enabled: true,
      mode: mode,
      opacity: Math.min(MAX_OPACITY, Math.max(0, opacity)),
      beatPhase: beatPhase,
      barIndex: barIndex,
      barPhase: barPhase,
      trigger: pulse,
      scale: scale,
      mirrorX: mirrorX,
      hueDeg: hueDeg,
      invert: invert
    };
  };

  var api = {
    MAX_OPACITY: MAX_OPACITY,
    MIN_FLASH_INTERVAL_MS: MIN_FLASH_INTERVAL_MS,
    MODES: MODES,
    COOL_MODES: COOL_MODES,
    MID_MODES: MID_MODES,
    PEAK_MODES: PEAK_MODES,
    normalizeSettings: normalizeSettings,
    pickModeForBar: pickModeForBar,
    BpmSyncFxEngine: BpmSyncFxEngine
  };
  root.VJBpmSyncFx = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
