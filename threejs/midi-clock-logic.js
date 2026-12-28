// WebMIDI MIDI clock + MTC (approved backlog #7) - pure logic.
// No DOM / no navigator.requestMIDIAccess here: the control.html wiring
// feeds raw MIDIMessageEvent bytes + event.timeStamp into MidiClockTracker
// and applies the result through the existing BPM path
// (window.__vjControl.setBpm), respecting the existing manual lock.
// CC mapping is explicitly out of scope (needs separate approval).
(function (root) {
  'use strict';

  var CLOCK = 0xF8, START = 0xFA, CONTINUE = 0xFB, STOP = 0xFC;
  var SONG_POSITION = 0xF2, QUARTER_FRAME = 0xF1;
  var PPQN = 24;                 // MIDI clock pulses per quarter note
  var BPM_MIN = 40, BPM_MAX = 300;
  // Intervals outside this range cannot be a 40..300 BPM clock tick.
  var INTERVAL_MIN_MS = 60000 / (BPM_MAX * PPQN);  // ~8.33ms
  var INTERVAL_MAX_MS = 60000 / (BPM_MIN * PPQN);  // 62.5ms
  var WINDOW = 48;               // intervals kept (2 beats) for median BPM
  var GAP_FACTOR = 3;            // interval > 3x median = stream gap / stop

  function clamp(v, lo, hi) { return Math.max(lo, Math.min(hi, v)); }
  function isNum(v) { return typeof v === 'number' && isFinite(v); }
  function median(arr) {
    if (!arr.length) return null;
    var s = arr.slice().sort(function (a, b) { return a - b; });
    var m = s.length >> 1;
    return s.length % 2 ? s[m] : (s[m - 1] + s[m]) / 2;
  }
  function bpmFromInterval(ms) { return 60000 / (ms * PPQN); }

  // MTC rate bits (hours high nibble bits 1-2): 0=24, 1=25, 2=29.97df, 3=30
  var MTC_RATES = [24, 25, 29.97, 30];
  function formatMtc(mtc) {
    if (!mtc) return null;
    function p(v) { return (v < 10 ? '0' : '') + v; }
    return p(mtc.hours) + ':' + p(mtc.minutes) + ':' + p(mtc.seconds) +
           ':' + p(mtc.frames);
  }

  function MidiClockTracker() {
    this.running = false;        // Start/Continue seen, no Stop since
    this.clockCount = 0;         // F8 count since Start / SPP (beat phase)
    this.lastClockAt = null;     // timestamp (ms) of previous F8
    this.intervals = [];         // recent accepted F8 intervals (ms)
    this.bpm = null;             // smoothed BPM (1 decimal) or null
    this.confidence = 0;         // 0..1 from count + interval spread
    this.mtc = null;             // {hours,minutes,seconds,frames,rate,dropFrame}
    this._qf = {};               // quarter-frame pieces by index 0..7
    this._qfSeen = 0;            // bitmask of pieces in current assembly
  }

  MidiClockTracker.prototype._recompute = function () {
    if (this.intervals.length < PPQN / 2) { // need >= half a beat of ticks
      this.bpm = null; this.confidence = 0; return;
    }
    var med = median(this.intervals);
    this.bpm = Math.round(bpmFromInterval(med) * 10) / 10;
    // Spread: median absolute deviation relative to the median interval.
    var devs = this.intervals.map(function (v) { return Math.abs(v - med); });
    var rel = median(devs) / med;              // 0 = metronome-perfect
    var countScore = clamp(this.intervals.length / WINDOW, 0, 1);
    // +-1ms timestamp jitter at 140 BPM already gives ~11% interval MAD
    // while the median BPM stays accurate, so the scale is generous:
    // >=25% MAD (garbage / non-clock stream) -> 0.
    var spreadScore = clamp(1 - rel / 0.25, 0, 1);
    this.confidence = Math.round(countScore * spreadScore * 100) / 100;
  };

  MidiClockTracker.prototype._onClock = function (now) {
    this.clockCount++;
    if (isNum(this.lastClockAt) && isNum(now)) {
      var dt = now - this.lastClockAt;
      var med = this.intervals.length >= 8 ? median(this.intervals) : null;
      if (dt < INTERVAL_MIN_MS || dt > INTERVAL_MAX_MS ||
          (med !== null && dt > med * GAP_FACTOR)) {
        // Gap / implausible tick: the stream stopped or jumped. Drop the
        // history so a stale tempo is never reported after a restart.
        // (A real tempo change ramps tick by tick and stays in range.)
        this.intervals = [];
        this.bpm = null; this.confidence = 0;
      } else {
        this.intervals.push(dt);
        if (this.intervals.length > WINDOW) this.intervals.shift();
        this._recompute();
      }
    }
    this.lastClockAt = now;
  };

  MidiClockTracker.prototype._onQuarterFrame = function (data) {
    var idx = (data >> 4) & 0x07, val = data & 0x0F;
    if (idx === 0 && this._qfSeen === 0xFF) this._qfSeen = 0; // new cycle
    this._qf[idx] = val;
    this._qfSeen |= (1 << idx);
    if (this._qfSeen !== 0xFF) return;
    this._qfSeen = 0;
    var q = this._qf;
    var rateBits = (q[7] >> 1) & 0x03;
    this.mtc = {
      frames: q[0] | (q[1] << 4),
      seconds: q[2] | (q[3] << 4),
      minutes: q[4] | (q[5] << 4),
      hours: q[6] | ((q[7] & 0x01) << 4),
      rate: MTC_RATES[rateBits],
      dropFrame: rateBits === 2
    };
  };

  MidiClockTracker.prototype._onFullFrame = function (b) {
    // F0 7F 7F 01 01 hr mn sc fr F7 ; hr bits 5-6 = rate
    if (b.length < 10 || b[1] !== 0x7F || b[3] !== 0x01 || b[4] !== 0x01) return;
    var rateBits = (b[5] >> 5) & 0x03;
    this.mtc = {
      hours: b[5] & 0x1F, minutes: b[6] & 0x3F,
      seconds: b[7] & 0x3F, frames: b[8] & 0x1F,
      rate: MTC_RATES[rateBits], dropFrame: rateBits === 2
    };
  };

  // Feed one MIDI message. bytes: array-like of numbers, now: ms timestamp
  // (MIDIMessageEvent.timeStamp). Returns an event tag or null:
  // 'clock' | 'start' | 'continue' | 'stop' | 'position' | 'mtc' | null
  MidiClockTracker.prototype.feed = function (bytes, now) {
    if (!bytes || !bytes.length) return null;
    var status = bytes[0];
    if (status === CLOCK) { this._onClock(now); return 'clock'; }
    if (status === START) {
      this.running = true; this.clockCount = 0;
      this.intervals = []; this.bpm = null; this.confidence = 0;
      this.lastClockAt = null;
      return 'start';
    }
    if (status === CONTINUE) { this.running = true; return 'continue'; }
    if (status === STOP) {
      this.running = false;
      this.intervals = []; this.bpm = null; this.confidence = 0;
      this.lastClockAt = null;
      return 'stop';
    }
    if (status === SONG_POSITION && bytes.length >= 3) {
      // 14-bit count of 16th notes (6 clocks each) from song start.
      var sixteenths = (bytes[1] & 0x7F) | ((bytes[2] & 0x7F) << 7);
      this.clockCount = sixteenths * (PPQN / 4);
      return 'position';
    }
    if (status === QUARTER_FRAME && bytes.length >= 2) {
      var before = this.mtc;
      this._onQuarterFrame(bytes[1]);
      return this.mtc !== before ? 'mtc' : null;
    }
    if (status === 0xF0) {
      var before2 = this.mtc;
      this._onFullFrame(bytes);
      return this.mtc !== before2 ? 'mtc' : null;
    }
    return null; // notes / CC etc.: out of scope, ignored
  };

  // True when no clock tick has arrived for a while (sender stopped
  // without sending Stop, cable pulled, ...). Caller polls this.
  MidiClockTracker.prototype.isStale = function (now, timeoutMs) {
    if (this.lastClockAt === null || !isNum(now)) return true;
    return now - this.lastClockAt > (timeoutMs || 1000);
  };

  MidiClockTracker.prototype.state = function () {
    return {
      running: this.running,
      bpm: this.bpm,
      confidence: this.confidence,
      // Phase within the current beat (0..1) and bar (4/4 assumed).
      beatPhase: (this.clockCount % PPQN) / PPQN,
      barPhase: (this.clockCount % (PPQN * 4)) / (PPQN * 4),
      beat: Math.floor(this.clockCount / PPQN),
      mtc: this.mtc,
      mtcText: formatMtc(this.mtc)
    };
  };

  // Decide whether the wiring may push tracker BPM into the existing BPM
  // path. Mirrors the audio auto-follow guards: manual lock always wins,
  // low confidence never auto-applies, small deltas and rapid repeats are
  // suppressed. Clock is far steadier than audio estimation, so the
  // confidence floor and delta are tighter than the audio path's.
  function shouldApply(opts) {
    if (!opts || opts.locked || !opts.autoFollow) return false;
    if (!isNum(opts.bpm) || opts.bpm < BPM_MIN || opts.bpm > BPM_MAX) return false;
    if (!isNum(opts.confidence) || opts.confidence < 0.5) return false;
    if (isNum(opts.now) && isNum(opts.lastAppliedAt) &&
        opts.now - opts.lastAppliedAt < 500) return false;
    if (isNum(opts.currentBpm) && Math.abs(opts.currentBpm - opts.bpm) < 0.2) {
      return false;
    }
    return true;
  }

  function isDownbeat(barPhase, tolerance) {
    if (!isNum(barPhase)) return false;
    var tol = isNum(tolerance) ? tolerance : 0.08;
    return barPhase < tol || barPhase > (1 - tol);
  }

  var api = {
    MidiClockTracker: MidiClockTracker,
    shouldApply: shouldApply,
    isDownbeat: isDownbeat,
    formatMtc: formatMtc,
    bpmFromInterval: bpmFromInterval,
    PPQN: PPQN
  };
  root.VJMidiClock = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
