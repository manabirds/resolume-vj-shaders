/*
 * VJ asset thumbnail logic.
 * Pure logic only: no DOM, no network. Intended to be loaded by
 * control.html and by unit tests under Node (UMD export at the bottom),
 * following the same pattern as audio-fx-logic.js / bpm-detect-logic.js.
 *
 * Thumbnails are pre-generated still images (see design-thumbnail-list.md):
 * headless capture -> threejs/thumbs/<asset basename>.webp, lazy-loaded
 * in the list, with a CSS placeholder fallback when the image is missing
 * (404). No extra WebGL contexts are created for previews.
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

var api = {
  THUMB_DIR: THUMB_DIR,
  THUMB_EXT: THUMB_EXT,
  thumbPath: thumbPath,
  placeholderHue: placeholderHue,
  thumbView: thumbView
};

if (typeof module !== 'undefined' && module.exports) {
  module.exports = api;
} else {
  root.VjThumbLogic = api;
}
})(typeof self !== 'undefined' ? self : this);
