/*
 * Genre estimation (approved backlog #6) - pure logic.
 * Loaded by control.html; unit-tested under Node (UMD export below).
 */
// Estimates which timetable genre recipe the currently playing music is
// closest to, from features derived from the shared analyser:
//   bpm, energy (1..5), brightness (1..5), motion/density (1..5)
// Timetable recipe is a prior (boost), never a hard constraint.
// Display/suggestion only in v1: never auto-switches the timetable.
(function (root) {
  'use strict';
  function clamp(v, lo, hi) { return Math.max(lo, Math.min(hi, v)); }
  function isNum(v) { return typeof v === 'number' && isFinite(v); }

  // Derive 1..5 features from band-energy stats accumulated over a window.
  // stats: {low, mid, high (mean 0..1), onsetPerSec, levelVar (0..1)}
  function featuresFromStats(stats) {
    if (!stats) return null;
    var low = clamp(stats.low || 0, 0, 1), mid = clamp(stats.mid || 0, 0, 1),
        high = clamp(stats.high || 0, 0, 1);
    var total = low + mid + high;
    if (total < 0.03) return null; // silence / no signal: no estimate
    var brightRatio = (high + 0.5 * mid) / total;      // 0..1
    var density = clamp((stats.onsetPerSec || 0) / 4, 0, 1); // 4/s = max
    var level = clamp(total / 1.2, 0, 1);
    return {
      energy: 1 + 4 * clamp(0.6 * level + 0.4 * density, 0, 1),
      brightness: 1 + 4 * brightRatio,
      motion: 1 + 4 * clamp(0.7 * density + 0.3 * clamp(stats.levelVar || 0, 0, 1), 0, 1),
      lowRatio: low / total, highRatio: high / total
    };
  }

  // Score one recipe against features. Lower = closer. bpm may be null.
  function scoreRecipe(recipe, feat, bpm) {
    var d = 0;
    d += Math.pow((feat.energy - recipe.energy) / 2, 2);
    d += Math.pow((feat.brightness - recipe.brightness) / 2, 2);
    d += Math.pow((feat.motion - recipe.motion) / 2, 2);
    if (isNum(bpm) && recipe.bpm) {
      var lo = recipe.bpm[0], hi = recipe.bpm[1];
      var outside = bpm < lo ? lo - bpm : (bpm > hi ? bpm - hi : 0);
      // Half/double-time tolerance: 174 DnB heard as 87 should not be
      // punished as far as a truly out-of-range tempo.
      [bpm * 2, bpm / 2].forEach(function (alt) {
        var o = alt < lo ? lo - alt : (alt > hi ? alt - hi : 0);
        if (o < outside) outside = o + 6; // small penalty for folded match
      });
      d += Math.pow(outside / 18, 2);
    }
    return d;
  }

  // Rank recipes. opts: {bpm, priorRecipeId, priorBoost (default 0.35)}
  // Returns {best, second, confidence 0..1, ranked:[{id,name,score}]}
  function estimateGenre(recipes, feat, opts) {
    opts = opts || {};
    if (!recipes || !recipes.length || !feat) return null;
    var boost = isNum(opts.priorBoost) ? opts.priorBoost : 0.35;
    var ranked = recipes.map(function (r) {
      var s = scoreRecipe(r, feat, opts.bpm);
      if (opts.priorRecipeId && r.id === opts.priorRecipeId) s -= boost;
      return { id: r.id, name: r.name, score: s };
    }).sort(function (a, b) { return a.score - b.score; });
    var margin = ranked.length > 1 ? ranked[1].score - ranked[0].score : 1;
    return {
      best: ranked[0], second: ranked[1] || null,
      confidence: clamp(margin / (margin + 0.5), 0, 1),
      ranked: ranked
    };
  }

  // Hysteresis: only adopt a new genre after `need` consecutive estimates
  // agree, so the display does not flicker between close recipes.
  function GenreTracker(need) {
    this.need = need || 3; this.current = null;
    this.candidate = null; this.streak = 0;
  }
  GenreTracker.prototype.push = function (estimate) {
    if (!estimate || !estimate.best) return this.current;
    var id = estimate.best.id;
    if (id === this.current) { this.candidate = null; this.streak = 0; return this.current; }
    if (id === this.candidate) this.streak++; else { this.candidate = id; this.streak = 1; }
    if (this.streak >= this.need) {
      this.current = id; this.candidate = null; this.streak = 0;
    }
    return this.current;
  };


  // Same band split as audio-fx-logic.js so both read the music alike.
  var BANDS = { low: [40, 160], mid: [160, 2000], high: [2000, 8000] };
  function bandEnergy(bins, sampleRate, loHz, hiHz) {
    if (!bins || !bins.length || !(sampleRate > 0)) return 0;
    var nyquist = sampleRate / 2;
    var lo = Math.max(0, Math.floor(loHz / nyquist * bins.length));
    var hi = Math.min(bins.length - 1, Math.ceil(hiHz / nyquist * bins.length));
    if (hi < lo) return 0;
    var sum = 0;
    for (var i = lo; i <= hi; i++) sum += bins[i];
    return clamp((sum / (hi - lo + 1)) / 255, 0, 1);
  }
  function bandEnergies(bins, sampleRate) {
    return {
      low: bandEnergy(bins, sampleRate, BANDS.low[0], BANDS.low[1]),
      mid: bandEnergy(bins, sampleRate, BANDS.mid[0], BANDS.mid[1]),
      high: bandEnergy(bins, sampleRate, BANDS.high[0], BANDS.high[1])
    };
  }

  // Rolling window of band-level samples + onset counts.
  // push(levels, onsetCount, nowMs); stats(nowMs) -> aggregate for
  // featuresFromStats, or null until minSpanMs of samples exist.
  function StatsWindow(windowMs, minSpanMs) {
    this.windowMs = windowMs || 20000;
    this.minSpanMs = minSpanMs != null ? minSpanMs : 4000;
    this.samples = []; // {t, low, mid, high, onsets}
  }
  StatsWindow.prototype.reset = function () { this.samples = []; };
  StatsWindow.prototype.push = function (levels, onsetCount, now) {
    if (!levels || !isNum(now)) return;
    this.samples.push({ t: now,
      low: clamp(levels.low || 0, 0, 1), mid: clamp(levels.mid || 0, 0, 1),
      high: clamp(levels.high || 0, 0, 1),
      onsets: Math.max(0, onsetCount || 0) });
    this.prune(now);
  };
  StatsWindow.prototype.prune = function (now) {
    var cut = now - this.windowMs;
    while (this.samples.length && this.samples[0].t < cut) this.samples.shift();
  };
  StatsWindow.prototype.stats = function (now) {
    this.prune(now);
    var s = this.samples;
    if (s.length < 2) return null;
    var spanMs = s[s.length - 1].t - s[0].t;
    if (spanMs < this.minSpanMs) return null;
    var low = 0, mid = 0, high = 0, onsets = 0, levelMean = 0;
    s.forEach(function (x) {
      low += x.low; mid += x.mid; high += x.high; onsets += x.onsets;
      levelMean += x.low + x.mid + x.high;
    });
    levelMean /= s.length;
    var variance = 0;
    s.forEach(function (x) {
      var d = (x.low + x.mid + x.high) - levelMean;
      variance += d * d;
    });
    variance /= s.length;
    return {
      low: low / s.length, mid: mid / s.length, high: high / s.length,
      onsetPerSec: onsets / (spanMs / 1000),
      // std of total level, scaled so typical club dynamics land ~0..1
      levelVar: clamp(Math.sqrt(variance) * 2, 0, 1),
      spanMs: spanMs, sampleCount: s.length
    };
  };

  var api = { featuresFromStats: featuresFromStats, scoreRecipe: scoreRecipe,
              estimateGenre: estimateGenre, GenreTracker: GenreTracker,
              BANDS: BANDS, bandEnergies: bandEnergies,
              StatsWindow: StatsWindow };
  root.VJGenre = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
