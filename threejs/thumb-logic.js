/*
 * VJ asset thumbnail logic.
 * Pure logic only: no DOM, no network. Intended to be loaded by
 * control.html and by unit tests under Node (UMD export at the bottom),
 * following the same pattern as audio-fx-logic.js / bpm-detect-logic.js.
 *
 * Thumbnails are pre-generated still images (see design-thumbnail-list.md):
 * headless capture -> threejs/thumbs/<asset basename>.webp, lazy-loaded
 * in the list. control.html first fetches thumbs/index.json (the list of
 * generated stems, written by tools/gen-thumbs.mjs) and only requests
 * images that exist, so ungenerated assets show a CSS placeholder
 * without firing a 404 per row. No extra WebGL contexts are created
 * for previews.
 */
(function (root) {
'use strict';

var THUMB_DIR = 'thumbs/';
var THUMB_EXT = '.webp';
// Only plain asset filenames are accepted: no path separators, no "..",
// no query/fragment. Anything else yields null (caller shows placeholder).
var SAFE_FILE = /^[A-Za-z0-9][A-Za-z0-9._-]*\.html$/i;

function thumbPath(file) {
  if (typeof file !== 'string') return null;
  var name = file.trim();
  if (!SAFE_FILE.test(name)) return null;
  if (name.indexOf('..') !== -1) return null;
  var base = name.replace(/\.html$/i, '');
  if (!base) return null;
  return THUMB_DIR + encodeURIComponent(base) + THUMB_EXT;
}

// Deterministic placeholder hue from the theme name, so missing thumbs
// still read as distinct blocks per theme. Returns 0..359.
function placeholderHue(theme) {
  var s = typeof theme === 'string' ? theme : '';
  var h = 0;
  for (var i = 0; i < s.length; i++) {
    h = ((h << 5) - h + s.charCodeAt(i)) | 0;
  }
  return ((h % 360) + 360) % 360;
}

// Decide what a row should show. state: 'pending' | 'loaded' | 'error'.
// Unknown states fall back to placeholder so a broken image never leaves
// a blank/broken-icon row.
function thumbView(file, state) {
  var path = thumbPath(file);
  if (!path || state === 'error') return { kind: 'placeholder', src: null };
  return { kind: 'image', src: path };
}

// Validate a parsed thumbs/index.json payload. Returns an array of safe
// stems, or null when the payload is not a usable index (caller then
// shows placeholders for everything instead of guessing URLs).
var SAFE_STEM = /^[A-Za-z0-9][A-Za-z0-9._-]*$/;
function parseThumbIndex(data) {
  if (!Array.isArray(data)) return null;
  var out = [];
  for (var i = 0; i < data.length; i++) {
    var stem = data[i];
    if (typeof stem !== 'string') continue;
    stem = stem.trim();
    if (!SAFE_STEM.test(stem) || stem.indexOf('..') !== -1) continue;
    if (out.indexOf(stem) === -1) out.push(stem);
  }
  return out;
}

// Index-aware view: index is the parseThumbIndex result, or null while
// the index is still loading / failed to load. Only stems present in
// the index get an <img>; everything else is a placeholder, so the
// browser never requests a thumbnail that does not exist.
function thumbIndexView(file, index) {
  var path = thumbPath(file);
  if (!path || !Array.isArray(index)) return { kind: 'placeholder', src: null };
  var stem = file.trim().replace(/\.html$/i, '');
  if (index.indexOf(stem) === -1) return { kind: 'placeholder', src: null };
  return { kind: 'image', src: path };
}

var api = {
  THUMB_DIR: THUMB_DIR,
  THUMB_EXT: THUMB_EXT,
  THUMB_INDEX: THUMB_DIR + 'index.json',
  thumbPath: thumbPath,
  placeholderHue: placeholderHue,
  thumbView: thumbView,
  parseThumbIndex: parseThumbIndex,
  thumbIndexView: thumbIndexView
};

if (typeof module !== 'undefined' && module.exports) {
  module.exports = api;
} else {
  root.VjThumbLogic = api;
}
})(typeof self !== 'undefined' ? self : this);
