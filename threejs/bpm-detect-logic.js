/*
* VJ BPM detection logic (v1).
* Pure logic only: no DOM, no audio devices, no network. Loaded by
* control.html in the browser and by unit tests under Node (UMD export
* at the bottom). Audio never leaves the browser; control.html feeds
* low-band energy values into OnsetDetector and onset timestamps into
* estimateBpm().
*/
(function (root) {
'use strict';

var BPM_MIN = 70;
var BPM_MAX = 180;

// Fold a BPM into [BPM_MIN, BPM_MAX] by doubling/halving.
function normalizeBpm(bpm) {
  if (!isFinite(bpm) || bpm <= 0) return null;
  var b = bpm;
  while (b < BPM_MIN) b *= 2;
  while (b > BPM_MAX) b /= 2;
  return b;
}

// Adaptive-threshold onset detector over a scalar energy stream
// (e.g. mean magnitude of low frequency bins). Feed one value per
// animation frame with a millisecond timestamp; returns true on the
// frame an onset is detected.
function OnsetDetector(opts) {
  opts = opts || {};
  this.refractoryMs = opts.refractoryMs || 180; // min gap between onsets
  this.historyMs = opts.historyMs || 1500;     // adaptive threshold window
  this.k = opts.k || 1.6;                      // threshold = mean + k*std
  this.minEnergy = opts.minEnergy || 0.02;     // silence floor (0..1 scale)
  this.samples = [];                           // [{t, e}]
  this.lastOnset = -Infinity;
  this.above = false;
}
OnsetDetector.prototype.push = function (energy, tMs) {
  var e = Math.max(0, energy || 0);
  this.samples.push({ t: tMs, e: e });
  while (this.samples.length && this.samples[0].t < tMs - this.historyMs) {
    this.samples.shift();
  }
  var n = this.samples.length;
  if (n < 8) return false;
  var mean = 0, i, s;
  for (i = 0; i < n; i++) mean += this.samples[i].e;
  mean /= n;
  var varSum = 0;
  for (i = 0; i < n; i++) { s = this.samples[i].e - mean; varSum += s * s; }
  var std = Math.sqrt(varSum / n);
  var threshold = Math.max(this.minEnergy, mean + this.k * std);
  var isAbove = e > threshold;
  var onset = false;
  if (isAbove && !this.above && tMs - this.lastOnset >= this.refractoryMs) {
    onset = true;
    this.lastOnset = tMs;
  }
  this.above = isAbove;
  return onset;
};
OnsetDetector.prototype.reset = function () {
  this.samples = [];
  this.lastOnset = -Infinity;
  this.above = false;
};

// Phase coherence of onset times against a period: 1 when every onset
// lands on the same phase, ~0 when phases are uniform.
function phaseCoherence(onsetsMs, periodMs) {
  if (!onsetsMs.length || !(periodMs > 0)) return 0;
  var sx = 0, sy = 0;
  for (var i = 0; i < onsetsMs.length; i++) {
    var a = 2 * Math.PI * ((onsetsMs[i] % periodMs) / periodMs);
    sx += Math.cos(a);
    sy += Math.sin(a);
  }
  return Math.sqrt(sx * sx + sy * sy) / onsetsMs.length;
}

// Estimate BPM from onset timestamps (ms, ascending).
// Scores a BPM grid by how well inter-onset intervals match integer
// multiples of the beat period, then refines around the peak.
// Returns {bpm, confidence (0..1), half, double, onsetCount} or null
// when there is not enough evidence. bpm is normalized to 70..180;
// half/double are the raw octave neighbours for display.
function estimateBpm(onsetsMs, opts) {
  opts = opts || {};
  var minOnsets = opts.minOnsets || 8;
  if (!onsetsMs || onsetsMs.length < minOnsets) return null;
  var onsets = onsetsMs.slice().sort(function (a, b) { return a - b; });

  // Inter-onset intervals up to 4 beats apart (skip long gaps).
  var intervals = [];
  for (var i = 0; i < onsets.length; i++) {
    for (var j = i + 1; j < onsets.length && j <= i + 4; j++) {
      var d = onsets[j] - onsets[i];
      if (d >= 250 && d <= 4000) intervals.push({ d: d, beats: j - i });
    }
  }
  if (intervals.length < minOnsets) return null;

  function score(bpm) {
    var period = 60000 / bpm;
    var total = 0;
    for (var k = 0; k < intervals.length; k++) {
      var iv = intervals[k];
      var expected = period * iv.beats;
      var err = Math.abs(iv.d - expected) / expected;
      // Gaussian-ish falloff; 3% timing error still scores well.
      total += Math.exp(-(err * err) / (2 * 0.03 * 0.03)) / iv.beats;
    }
    return total;
  }

  var best = null, bestScore = -1, scoreSum = 0, scoreCount = 0;
  for (var bpm = 50; bpm <= 220; bpm += 0.5) {
    var s = score(bpm);
    scoreSum += s; scoreCount++;
    if (s > bestScore) { bestScore = s; best = bpm; }
  }
  // Refine around the peak at 0.1 BPM resolution.
  for (var r = best - 0.5; r <= best + 0.5; r += 0.1) {
    var rs = score(r);
    if (rs > bestScore) { bestScore = rs; best = r; }
  }

  var periodMs = 60000 / best;
  var coherence = phaseCoherence(onsets, periodMs);
  var meanScore = scoreSum / scoreCount;
  var peakRatio = meanScore > 0 ? bestScore / meanScore : 0;
  // Confidence: phase regularity dominates; peak sharpness and onset
  // count support it. Random onsets keep coherence low.
  var countFactor = Math.min(1, onsets.length / 24);
  var confidence = Math.max(0, Math.min(1,
    0.65 * coherence + 0.2 * Math.min(1, peakRatio / 6) + 0.15 * countFactor));
  // A perfectly periodic grid also coheres at half tempo; prefer the
  // normalized octave for display but keep neighbours available.
  var normalized = normalizeBpm(best);
  return {
    bpm: Math.round(normalized * 10) / 10,
    rawBpm: Math.round(best * 10) / 10,
    confidence: Math.round(confidence * 100) / 100,
    half: Math.round(normalized * 5) / 10,
    double: Math.round(normalized * 20) / 10,
    onsetCount: onsets.length
  };
}

var api = {
  BPM_MIN: BPM_MIN,
  BPM_MAX: BPM_MAX,
  normalizeBpm: normalizeBpm,
  OnsetDetector: OnsetDetector,
  phaseCoherence: phaseCoherence,
  estimateBpm: estimateBpm
};
root.VJBpmDetect = api;
if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
