// AudioWorkletProcessor for off-main-thread audio frame extraction (Backlog #19).
// Computes lightweight band/RMS frame values in the audio rendering thread and
// posts compact frames (~30Hz) to control.html. Falls back to AnalyserNode
// when AudioWorklet is unavailable (e.g. file:// or restricted contexts).
class VJBpmAudioProcessor extends AudioWorkletProcessor {
  constructor() {
    super();
    this._accSq = 0;
    this._lowLp = 0;
    this._midLp = 0;
    this._samples = 0;
    this._lowSq = 0;
    this._midSq = 0;
    this._highSq = 0;
    this._emitEvery = Math.max(256, Math.round(sampleRate / 30));
  }

  process(inputs) {
    const input = inputs[0];
    if (!input || !input[0]) return true;
    const ch = input[0];
    // Simple 1-pole crossover approximations at audio rate
    const lpAlpha = 0.025; // ~170Hz @ 44.1kHz
    const midAlpha = 0.25; // ~1.7kHz @ 44.1kHz
    for (let i = 0; i < ch.length; i++) {
      const s = ch[i];
      this._lowLp += lpAlpha * (s - this._lowLp);
      this._midLp += midAlpha * (s - this._midLp);
      const low = this._lowLp;
      const mid = this._midLp - low;
      const high = s - this._midLp;
      this._accSq += s * s;
      this._lowSq += low * low;
      this._midSq += mid * mid;
      this._highSq += high * high;
      this._samples++;
    }
    if (this._samples >= this._emitEvery) {
      const n = this._samples;
      const scale = 3.2;
      this.port.postMessage({
        low: Math.min(1, Math.sqrt(this._lowSq / n) * scale),
        mid: Math.min(1, Math.sqrt(this._midSq / n) * scale),
        high: Math.min(1, Math.sqrt(this._highSq / n) * scale),
        rms: Math.min(1, Math.sqrt(this._accSq / n) * scale)
      });
      this._accSq = 0;
      this._lowSq = 0;
      this._midSq = 0;
      this._highSq = 0;
      this._samples = 0;
    }
    return true;
  }
}

registerProcessor('vj-bpm-audio-processor', VJBpmAudioProcessor);
