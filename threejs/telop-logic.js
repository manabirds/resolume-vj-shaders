/*
 * DJ name telop shown during timetable set-off (intro / cooldown).
 * Pure logic only: no DOM, no network. Loaded by control.html in the
 * browser and by unit tests under Node (UMD export at the bottom).
 *
 * During a slot's intro the incoming DJ is announced ("NOW PLAYING");
 * during cooldown the next DJ is announced ("NEXT DJ") when another
 * slot follows, so the audience can read the changeover while the
 * visuals are calm. The main phase never shows a telop.
 */
(function (root) {
  'use strict';

  var MAX_NAME = 40;

  function normalizeSettings(raw) {
    raw = raw && typeof raw === 'object' ? raw : {};
    return { enabled: raw.enabled !== false };
  }

  // DJ / recipe names come from user-edited timetable rows: strip
  // control characters, collapse whitespace and cap the length so a
  // pasted timetable cannot blow up the overlay.
  function sanitizeName(name) {
    var s = String(name == null ? '' : name)
      .replace(/[\u0000-\u001f\u007f]/g, ' ')
      .replace(/\s+/g, ' ')
      .trim();
    if (s.length > MAX_NAME) s = s.slice(0, MAX_NAME).trim();
    return s;
  }

  function hidden() {
    return { visible: false, label: '', dj: '', recipeName: '', phase: '' };
  }

  // seg / nextSeg: timetable plan segments ({dj, recipeName, phase,
  // slotIndex, startMin, endMin}). Returns the telop state to send to
  // the player shell; visible=false outside set-off.
  function telopForSegment(seg, nextSeg, settings) {
    if (!normalizeSettings(settings).enabled) return hidden();
    if (!seg || (seg.phase !== 'intro' && seg.phase !== 'cooldown')) {
      return hidden();
    }
    var target = seg;
    var label = 'NOW PLAYING';
    if (seg.phase === 'cooldown' && nextSeg &&
        nextSeg.slotIndex !== seg.slotIndex) {
      target = nextSeg;
      label = 'NEXT DJ';
    }
    var dj = sanitizeName(target.dj);
    if (!dj) return hidden();
    return {
      visible: true,
      label: label,
      dj: dj,
      recipeName: sanitizeName(target.recipeName),
      phase: seg.phase
    };
  }

  var api = {
    MAX_NAME: MAX_NAME,
    normalizeSettings: normalizeSettings,
    sanitizeName: sanitizeName,
    telopForSegment: telopForSegment
  };
  root.VjDjTelop = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
