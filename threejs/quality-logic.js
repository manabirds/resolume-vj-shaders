// Shared quality & maxFps scaling helper for Stage & Deck (Backlog #9 & #26).
(function (root) {
  'use strict';

  var PRESETS = {
    low:   { key: 'low',   pixelRatioCap: 1.0, defaultMaxFps: 30, particleScale: 0.45 },
    med:   { key: 'med',   pixelRatioCap: 1.5, defaultMaxFps: 60, particleScale: 0.75 },
    high:  { key: 'high',  pixelRatioCap: 2.0, defaultMaxFps: 60, particleScale: 1.0  },
    ultra: { key: 'ultra', pixelRatioCap: 3.0, defaultMaxFps: 0,  particleScale: 1.25 }
  };

  function normalizeQuality(val) {
    var s = String(val == null ? '' : val).trim().toLowerCase();
    if (s === 'mid' || s === 'medium') s = 'med';
    return PRESETS[s] ? s : 'med';
  }

  function normalizeMaxFps(val, qualityKey) {
    if (val === '' || val === null || typeof val === 'undefined') {
      return PRESETS[normalizeQuality(qualityKey)].defaultMaxFps;
    }
    var n = Number(val);
    if (!isFinite(n) || n < 0) return 0;
    if (n === 0) return 0; // 0 = uncapped
    return Math.max(15, Math.min(240, Math.round(n)));
  }

  function getQualityProfile(qualityVal, maxFpsVal) {
    var q = normalizeQuality(qualityVal);
    var base = PRESETS[q];
    var maxFps = normalizeMaxFps(maxFpsVal, q);
    return {
      quality: q,
      pixelRatioCap: base.pixelRatioCap,
      maxFps: maxFps,
      particleScale: base.particleScale,
      minFrameMs: maxFps > 0 ? 1000 / maxFps : 0
    };
  }

  function parseQualityParams(search) {
    var sp = new URLSearchParams(search || '');
    var q = normalizeQuality(sp.get('quality') || 'med');
    var rawFps = sp.get('maxFps');
    var maxFps = rawFps !== null ? normalizeMaxFps(rawFps, q) : PRESETS[q].defaultMaxFps;
    return getQualityProfile(q, maxFps);
  }

  function applyQualityToUrl(urlObj, qualityVal, maxFpsVal) {
    var prof = getQualityProfile(qualityVal, maxFpsVal);
    urlObj.searchParams.set('quality', prof.quality);
    if (prof.maxFps > 0) urlObj.searchParams.set('maxFps', String(prof.maxFps));
    else urlObj.searchParams.delete('maxFps');
    return urlObj;
  }

  var api = {
    PRESETS: PRESETS,
    normalizeQuality: normalizeQuality,
    normalizeMaxFps: normalizeMaxFps,
    getQualityProfile: getQualityProfile,
    parseQualityParams: parseQualityParams,
    applyQualityToUrl: applyQualityToUrl
  };
  root.VJQuality = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
