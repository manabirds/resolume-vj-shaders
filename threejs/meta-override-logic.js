/* Meta manual-override logic (prototype, night of 2026-12-20).
 * Pure logic only. Override shape matches timetable-logic.js:
 *   { file: { tags:[...], energy, brightness, motion, warmth, bpm:[lo,hi] } }
 * stored in localStorage "vj-meta-overrides".
 * Only fields that differ from the auto-derived meta are kept, so a
 * later improvement of the auto metadata still flows through for
 * untouched fields.
 */
(function (root) {
  'use strict';
  var SCALE_FIELDS = ['energy', 'brightness', 'motion']; // 1..5, step 0.5
  function clamp(v, lo, hi) { return Math.max(lo, Math.min(hi, v)); }
  function num(v) {
    var n = typeof v === 'number' ? v : parseFloat(v);
    return isFinite(n) ? n : null;
  }
  function roundHalf(v) { return Math.round(v * 2) / 2; }

  // Validate/clamp one edited override. validTags: array of allowed tags
  // (VJTimetable.TAGS); unknown tags are dropped, duplicates removed.
  // Returns a clean object (possibly {}), never throws on junk input.
  function sanitizeOverride(input, validTags) {
    var out = {};
    if (!input || typeof input !== 'object') return out;
    if (Array.isArray(input.tags)) {
      var seen = {}, tags = [];
      input.tags.forEach(function (t) {
        if (typeof t !== 'string') return;
        if (validTags && validTags.indexOf(t) === -1) return;
        if (seen[t]) return;
        seen[t] = true; tags.push(t);
      });
      out.tags = tags;
    }
    SCALE_FIELDS.forEach(function (k) {
      var n = num(input[k]);
      if (n != null) out[k] = clamp(roundHalf(n), 1, 5);
    });
    var w = num(input.warmth);
    if (w != null) out.warmth = clamp(Math.round(w), -2, 2);
    if (Array.isArray(input.bpm) && input.bpm.length === 2) {
      var lo = num(input.bpm[0]), hi = num(input.bpm[1]);
      if (lo != null && hi != null) {
        lo = clamp(Math.round(lo), 60, 200);
        hi = clamp(Math.round(hi), 60, 200);
        if (lo > hi) { var tmp = lo; lo = hi; hi = tmp; }
        if (lo === hi) hi = clamp(lo + 1, 60, 200);
        out.bpm = [lo, hi];
      }
    }
    return out;
  }

  function sameTags(a, b) {
    if (!Array.isArray(a) || !Array.isArray(b) || a.length !== b.length) return false;
    var sa = a.slice().sort(), sb = b.slice().sort();
    for (var i = 0; i < sa.length; i++) if (sa[i] !== sb[i]) return false;
    return true;
  }

  // Keep only fields differing from baseMeta (auto-derived, no override).
  // Returns null when nothing differs (= delete the override entry).
  function diffOverride(baseMeta, edited, validTags) {
    var clean = sanitizeOverride(edited, validTags);
    var out = {};
    if (clean.tags && !(baseMeta && sameTags(clean.tags, baseMeta.tags))) out.tags = clean.tags;
    SCALE_FIELDS.concat(['warmth']).forEach(function (k) {
      if (clean[k] != null && (!baseMeta || clean[k] !== baseMeta[k])) out[k] = clean[k];
    });
    if (clean.bpm && (!baseMeta || !baseMeta.bpm ||
        clean.bpm[0] !== baseMeta.bpm[0] || clean.bpm[1] !== baseMeta.bpm[1])) {
      out.bpm = clean.bpm;
    }
    return Object.keys(out).length ? out : null;
  }

  // Set/remove one file's override. Returns a new overrides object.
  function setOverride(overrides, file, diff) {
    var next = {};
    Object.keys(overrides || {}).forEach(function (k) { next[k] = overrides[k]; });
    if (diff) next[file] = diff; else delete next[file];
    return next;
  }

  // Drop overrides for files no longer in the catalog. Returns
  // { overrides, removed:[file...] } so the UI can report the count.
  function pruneOverrides(overrides, existingFiles) {
    var keep = {}, removed = [], out = {};
    (existingFiles || []).forEach(function (f) { keep[f] = true; });
    Object.keys(overrides || {}).forEach(function (f) {
      if (keep[f]) out[f] = overrides[f]; else removed.push(f);
    });
    return { overrides: out, removed: removed };
  }

  // Parse an imported JSON text. Only .html file keys with object values
  // survive; each value is sanitized. Returns null on unparseable input.
  function parseOverridesJSON(text, validTags) {
    var data;
    try { data = JSON.parse(text); } catch (e) { return null; }
    if (!data || typeof data !== 'object' || Array.isArray(data)) return null;
    var out = {};
    Object.keys(data).forEach(function (f) {
      if (!/\.html$/i.test(f)) return;
      var clean = sanitizeOverride(data[f], validTags);
      if (Object.keys(clean).length) out[f] = clean;
    });
    return out;
  }

  var api = {
    SCALE_FIELDS: SCALE_FIELDS,
    sanitizeOverride: sanitizeOverride,
    diffOverride: diffOverride,
    setOverride: setOverride,
    pruneOverrides: pruneOverrides,
    parseOverridesJSON: parseOverridesJSON
  };
  root.VjMetaOverride = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
