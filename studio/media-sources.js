/**
 * Kiwami VJ-Deck (極・VJ-Deck) — Live Multi-Media Sources, Minimal Audio Visualizers,
 * DJ Logo Overlay Renderer, and 4-Corner Homography Projection Mapping Math.
 *
 * Copyright (c) DJ/VJ Manabirds. All rights reserved.
 * Unauthorized reproduction, redistribution, AI/ML training, scraping, or reverse engineering is prohibited.
 */
window.VJMediaKit = (function () {
  'use strict';

  const DEFAULT_VIZ_PARAMS = {
    // Common
    bpmSync: true,
    beatPulse: 0.60,
    gain: 1.00,
    smoothing: 0.30,
    fftSize: 2048,
    scale: 1.00,
    rotSpeed: 0.25,
    lineWidth: 1.75,
    anchor: 'center',
    glow: 0.35,
    opacity: 0.95,
    colorMode: 'cyan',
    hueShift: 0,
    // FFT Ring
    ringBars: 72,
    innerRadius: 0.24,
    barHeight: 0.14,
    ringMirror: true,
    // EQ Bars
    eqCount: 64,
    eqGap: 0.25,
    eqPeakHold: true,
    eqLayout: 'bottom',
    // Scope
    scopeLineWidth: 1.50,
    scopeAmp: 0.85,
    scopeMode: 'wave',
    scopeTrigger: true,
    // Radar
    radarSweepSpeed: 1.00,
    radarRings: 4,
    radarTrailDecay: 0.88,
    radarBlipThresh: 0.45,
  };

  let sharedVizParams = Object.assign({}, DEFAULT_VIZ_PARAMS);

  function setVizParams(next) {
    if (!next || typeof next !== 'object') return sharedVizParams;
    sharedVizParams = Object.assign({}, sharedVizParams, next);
    return sharedVizParams;
  }

  function getVizParams() {
    return sharedVizParams;
  }

  /**
   * 1. High-Precision Audio Visualizer Renderer (Canvas2D -> WebGL Texture Source)
   * Modes: 'viz-radial' (FFT Ring) | 'viz-bars' (EQ Bars) | 'viz-scope' (Scope) | 'viz-radar' (Radar)
   */
  class AudioVisualizer {
    constructor(width = 1280, height = 720) {
      this.canvas = document.createElement('canvas');
      this.canvas.width = width;
      this.canvas.height = height;
      this.ctx = this.canvas.getContext('2d');
      this.trailCanvas = document.createElement('canvas');
      this.trailCanvas.width = width;
      this.trailCanvas.height = height;
      this.trailCtx = this.trailCanvas.getContext('2d');
      this.peaks = new Float32Array(128);
      this.peakHoldUntil = new Float32Array(128);
      this.smoothBins = new Float32Array(128);
      this.radarBlips = [];
      this.mode = 'viz-radial';
      this.lastTimeSec = 0;
    }

    clear() {
      this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
      this.trailCtx.clearRect(0, 0, this.trailCanvas.width, this.trailCanvas.height);
      this.peaks.fill(0);
      this.peakHoldUntil.fill(0);
      this.smoothBins.fill(0);
      this.radarBlips.length = 0;
    }

    _resolveColor(p, t, indexNorm, alpha = 1) {
      const shift = Number(p.hueShift) || 0;
      const a = Math.max(0, Math.min(1, alpha));
      if (p.colorMode === 'magenta') {
        return `hsla(${(328 + shift + 360) % 360}, 95%, 58%, ${a})`;
      }
      if (p.colorMode === 'rainbow') {
        const h = (indexNorm * 360 + t * 45 + shift + 360) % 360;
        return `hsla(${h}, 92%, 60%, ${a})`;
      }
      if (p.colorMode === 'spectrum') {
        const h = (200 - indexNorm * 190 + shift + 360) % 360;
        return `hsla(${h}, 95%, 58%, ${a})`;
      }
      if (p.colorMode === 'deck') {
        const h = (indexNorm < 0.5 ? 188 : 326) + shift;
        return `hsla(${(h + 360) % 360}, 95%, 58%, ${a})`;
      }
      return `hsla(${(188 + shift + 360) % 360}, 98%, 54%, ${a})`;
    }

    draw(mode, freqBins, audio, bpm, timeSec, overrideParams, timeDomain, sampleRate) {
      this.mode = mode || this.mode;
      const p = overrideParams ? Object.assign({}, sharedVizParams, overrideParams) : sharedVizParams;
      const ctx = this.ctx;
      const W = this.canvas.width;
      const H = this.canvas.height;
      const dt = this.lastTimeSec > 0 ? Math.max(0.001, Math.min(0.1, timeSec - this.lastTimeSec)) : (1 / 60);
      this.lastTimeSec = timeSec;
      const anchor = p.anchor || 'center';
      const cx = W * 0.5;
      const cy = anchor === 'bottom' ? H * 0.72 : H * 0.5;
      const bass = audio ? audio.bass : 0;
      const mid = audio ? audio.mid : 0;
      const high = audio ? audio.high : 0;
      const kick = audio ? (audio.kick || 0) : 0;

      const bpmVal = Math.max(40, Math.min(240, Number(bpm) || 128));
      const beatPhase = (timeSec * (bpmVal / 60)) % 1;
      const beatEnvelope = p.bpmSync ? Math.pow(1 - beatPhase, 2.2) * (0.4 + kick * 0.6) * p.beatPulse : 0;
      const pulseScale = 1 + beatEnvelope * 0.14;

      ctx.clearRect(0, 0, W, H);

      const bins = freqBins && freqBins.length >= 32 ? freqBins : null;
      const sr = Number(sampleRate) || 48000;
      const nyquist = sr * 0.5;
      const gain = Math.max(0.2, Number(p.gain) || 1.0);
      const smooth = Math.max(0, Math.min(0.98, Number(p.smoothing) ?? 0.30));
      const attackAlpha = Math.min(1, Math.max(0.15, 1.0 - smooth * 0.45) * dt * 60);
      const releaseAlpha = Math.min(1, Math.max(0.03, (1.0 - smooth) * 0.28) * dt * 60);

      // Logarithmic 20Hz..20kHz frequency bin sampler with gentle +2.5dB/oct tilt
      const sampleRaw = (i, total) => {
        let raw;
        const normPos = i / Math.max(1, total);
        if (bins) {
          const minF = 20;
          const maxF = Math.min(20000, nyquist);
          const fLow = minF * Math.pow(maxF / minF, i / total);
          const fHigh = minF * Math.pow(maxF / minF, (i + 1) / total);
          const bLow = (fLow / nyquist) * bins.length;
          const bHigh = (fHigh / nyquist) * bins.length;
          let mag = 0;
          if (bHigh - bLow < 1.0) {
            const center = Math.max(0, Math.min(bins.length - 1, (bLow + bHigh) * 0.5));
            const i0 = Math.floor(center);
            const i1 = Math.min(bins.length - 1, i0 + 1);
            const frac = center - i0;
            mag = (bins[i0] * (1 - frac) + bins[i1] * frac) / 255;
          } else {
            const start = Math.max(0, Math.floor(bLow));
            const end = Math.min(bins.length - 1, Math.ceil(bHigh));
            let sum = 0;
            let peak = 0;
            let count = 0;
            for (let k = start; k <= end; k++) {
              const v = bins[k] / 255;
              sum += v;
              if (v > peak) peak = v;
              count++;
            }
            const avg = count > 0 ? sum / count : 0;
            mag = peak * 0.6 + avg * 0.4;
          }
          const tilt = 1.0 + 0.30 * normPos;
          raw = Math.pow(mag, 1.12) * tilt * gain;
        } else {
          const f = normPos;
          const w = Math.sin(f * 14 - timeSec * 5.2) * 0.5 + 0.5;
          raw = ((1 - f) * bass * 0.9 + Math.sin(f * Math.PI) * mid * 0.7 + f * high * 0.75 + w * 0.12) * gain;
        }
        return Math.max(0.01, Math.min(1.0, raw));
      };

      const getBin = (i, total) => {
        const slot = Math.min(this.smoothBins.length - 1, i);
        const raw = sampleRaw(i, total);
        const prev = this.smoothBins[slot] || 0;
        const alpha = raw > prev ? attackAlpha : releaseAlpha;
        const next = prev + (raw - prev) * alpha;
        this.smoothBins[slot] = next;
        return Math.max(0.01, Math.min(1.0, next));
      };

      ctx.save();
      ctx.globalAlpha = Math.max(0, Math.min(1, Number(p.opacity) ?? 0.95));
      if (p.glow > 0.01) {
        ctx.shadowColor = this._resolveColor(p, timeSec, 0.25, 0.85);
        ctx.shadowBlur = Math.min(10, p.glow * 12);
      }

      const anchorScale = anchor === 'full' ? 1.28 : (anchor === 'bottom' ? 0.86 : 1.0);
      const masterScale = Math.max(0.3, Number(p.scale) || 1.0) * pulseScale * anchorScale;

      if (this.mode === 'viz-radial') {
        const N = Math.max(16, Math.min(128, Math.round(Number(p.ringBars) || 72)));
        const minDim = Math.min(W, H) * masterScale;
        const kickBreath = 1 + bass * 0.06 + kick * 0.04;
        const baseR = minDim * (Number(p.innerRadius) || 0.24) * kickBreath;
        const ampR = minDim * (Number(p.barHeight) || 0.14);
        const rot = timeSec * (Number(p.rotSpeed) || 0);
        const baseLw = Math.max(0.5, Number(p.lineWidth) || 1.75);
        const mirror = p.ringMirror !== false;
        const half = mirror ? Math.max(8, Math.floor(N / 2)) : N;
        const hiTransient = Math.min(1, Math.max(0, (high - 0.25) * 1.45));

        // Cap glow in radial mode to prevent whiteout
        if (p.glow > 0.01) {
          ctx.shadowBlur = Math.min(6, p.glow * 7);
        }

        // 1. Mirror-symmetric dual radial spectrum (20Hz at bottom -> 20kHz at top) + tapered lines + peak-hold dots
        const pts = new Array(N);
        for (let i = 0; i < N; i++) {
          let normPos;
          let ang;
          if (mirror) {
            const sideIdx = i < half ? i : (N - 1 - i);
            normPos = sideIdx / Math.max(1, half - 1);
            // Low-end (0) anchored at bottom (+PI/2), sweeping symmetrically left/right to top (-PI/2)
            const offset = ((sideIdx + 0.5) / half) * Math.PI;
            ang = Math.PI * 0.5 + (i < half ? offset : -offset) + rot;
          } else {
            normPos = i / Math.max(1, N - 1);
            ang = (i / N) * Math.PI * 2 - Math.PI * 0.5 + rot;
          }

          const binIdx = mirror ? Math.min(half - 1, i < half ? i : (N - 1 - i)) : i;
          const v = getBin(binIdx, half);
          const peakSlot = Math.min(this.peaks.length - 1, i);
          if (v >= this.peaks[peakSlot]) {
            this.peaks[peakSlot] = v;
            this.peakHoldUntil[peakSlot] = timeSec + 0.22;
          } else if (timeSec > this.peakHoldUntil[peakSlot]) {
            this.peaks[peakSlot] = Math.max(v, this.peaks[peakSlot] - dt * 0.85);
          }

          const cosA = Math.cos(ang);
          const sinA = Math.sin(ang);
          const rIn = baseR - v * ampR * 0.26;
          const rOut = baseR + v * ampR;
          const rPeak = baseR + this.peaks[peakSlot] * ampR + 3.0;
          pts[i] = {
            xIn: cx + cosA * rIn,
            yIn: cy + sinA * rIn,
            xOut: cx + cosA * rOut,
            yOut: cy + sinA * rOut,
            xPeak: cx + cosA * rPeak,
            yPeak: cy + sinA * rPeak,
            normPos,
            v,
          };

          // Delicate tapered radial spoke (inward + outward)
          ctx.strokeStyle = this._resolveColor(p, timeSec, normPos, 0.45 + v * 0.5);
          ctx.lineWidth = Math.max(0.65, baseLw * (0.55 + v * 0.55));
          ctx.beginPath();
          ctx.moveTo(pts[i].xIn, pts[i].yIn);
          ctx.lineTo(pts[i].xOut, pts[i].yOut);
          ctx.stroke();

          // Peak-hold tip dot with crisp hi-hat transient flash on upper bands
          const isHiFlash = normPos > 0.55 && hiTransient > 0.15;
          ctx.fillStyle = isHiFlash
            ? `rgba(255, 255, 255, ${(0.55 + hiTransient * 0.45).toFixed(2)})`
            : this._resolveColor(p, timeSec, normPos, 0.72 + v * 0.25);
          const dotR = isHiFlash ? 1.7 : 1.15;
          ctx.beginPath();
          ctx.arc(pts[i].xPeak, pts[i].yPeak, dotR, 0, Math.PI * 2);
          ctx.fill();
        }

        // Subtle outer silhouette contour
        ctx.shadowBlur = 0;
        ctx.strokeStyle = this._resolveColor(p, timeSec, 0.25, 0.36);
        ctx.lineWidth = Math.max(0.6, baseLw * 0.48);
        ctx.beginPath();
        for (let i = 0; i <= N; i++) {
          const pt = pts[i % N];
          if (i === 0) ctx.moveTo(pt.xOut, pt.yOut);
          else ctx.lineTo(pt.xOut, pt.yOut);
        }
        ctx.closePath();
        ctx.stroke();

        // 2. Ultra-thin logo-safe core ring (subtle kick/bass breathing)
        const coreR = baseR * 0.82;
        ctx.strokeStyle = `rgba(226, 244, 255, ${(0.34 + bass * 0.22).toFixed(2)})`;
        ctx.lineWidth = Math.max(0.6, baseLw * (0.42 + bass * 0.24));
        ctx.beginPath();
        ctx.arc(cx, cy, coreR, 0, Math.PI * 2);
        ctx.stroke();

        // 3. Slowly counter-rotating inner reticle ticks
        const reticleRot = -rot * 0.45;
        const tickCount = 24;
        for (let k = 0; k < tickCount; k++) {
          const isMajor = (k % 6) === 0;
          const a = (k / tickCount) * Math.PI * 2 + reticleRot;
          const r0 = coreR * (isMajor ? 0.88 : 0.93);
          const r1 = coreR * 0.99;
          ctx.strokeStyle = isMajor
            ? this._resolveColor(p, timeSec, 0.5, 0.58)
            : 'rgba(200, 230, 255, 0.24)';
          ctx.lineWidth = isMajor ? 1.1 : 0.65;
          ctx.beginPath();
          ctx.moveTo(cx + Math.cos(a) * r0, cy + Math.sin(a) * r0);
          ctx.lineTo(cx + Math.cos(a) * r1, cy + Math.sin(a) * r1);
          ctx.stroke();
        }
      } else if (this.mode === 'viz-bars') {
        const N = Math.max(16, Math.min(128, Math.round(Number(p.eqCount) || 64)));
        const padX = anchor === 'full' ? W * 0.02 : W * 0.08;
        const usableW = (W - padX * 2) * Math.min(1.35, Math.max(0.4, (Number(p.scale) || 1) * (anchor === 'full' ? 1.08 : 1)));
        const startX = cx - usableW * 0.5;
        const step = usableW / N;
        const gapRatio = Math.max(0, Math.min(0.8, Number(p.eqGap) ?? 0.25));
        const barW = Math.max(1, step * (1 - gapRatio));
        const maxH = H * (anchor === 'bottom' ? 0.48 : (anchor === 'full' ? 0.78 : 0.62)) * Math.max(0.3, Number(p.scale) || 1.0) * pulseScale;
        const layout = p.eqLayout || 'bottom';
        const baseY = layout === 'mirror'
          ? (anchor === 'bottom' ? H * 0.74 : cy)
          : (anchor === 'bottom' ? H * 0.93 : (anchor === 'full' ? H * 0.90 : H * 0.82));

        ctx.strokeStyle = 'rgba(255, 255, 255, 0.25)';
        ctx.lineWidth = 1;
        ctx.beginPath();
        ctx.moveTo(startX, baseY);
        ctx.lineTo(startX + usableW, baseY);
        ctx.stroke();

        for (let i = 0; i < N; i++) {
          const binIdx = layout === 'stereo'
            ? (i < N / 2 ? Math.floor((N / 2 - 1 - i) * 2) : Math.floor((i - N / 2) * 2))
            : i;
          const v = getBin(binIdx % N, N);
          if (v >= this.peaks[i]) {
            this.peaks[i] = v;
            this.peakHoldUntil[i] = timeSec + 0.28;
          } else if (timeSec > this.peakHoldUntil[i]) {
            this.peaks[i] = Math.max(v, this.peaks[i] - dt * 0.55);
          }
          const h = v * (layout === 'mirror' ? maxH * 0.5 : maxH);
          const x = startX + i * step + (step - barW) * 0.5;

          ctx.fillStyle = this._resolveColor(p, timeSec, i / N, 0.88);
          if (layout === 'mirror') {
            ctx.fillRect(x, baseY - h, barW, h * 2);
          } else {
            ctx.fillRect(x, baseY - h, barW, h);
          }

          if (p.eqPeakHold) {
            const ph = this.peaks[i] * (layout === 'mirror' ? maxH * 0.5 : maxH);
            ctx.fillStyle = '#ffffff';
            ctx.fillRect(x, baseY - ph - 3, barW, 2);
            if (layout === 'mirror') {
              ctx.fillRect(x, baseY + ph + 1, barW, 2);
            }
          }
        }
      } else if (this.mode === 'viz-radar') {
        const minDim = Math.min(W, H) * masterScale;
        const maxR = minDim * 0.42;
        const rings = Math.max(2, Math.min(8, Math.round(Number(p.radarRings) || 4)));
        const sweepSpeed = Number(p.radarSweepSpeed) || 1.0;
        const trailDecay = Math.max(0.5, Math.min(0.98, Number(p.radarTrailDecay) ?? 0.88));
        const blipThresh = Math.max(0.1, Math.min(0.95, Number(p.radarBlipThresh) ?? 0.45));
        const sweepAng = (timeSec * sweepSpeed * 1.8) % (Math.PI * 2);

        // Fade trail buffer
        const tCtx = this.trailCtx;
        tCtx.save();
        tCtx.globalCompositeOperation = 'destination-out';
        tCtx.fillStyle = `rgba(0, 0, 0, ${1 - trailDecay})`;
        tCtx.fillRect(0, 0, W, H);
        tCtx.restore();

        // Draw sweep wedge + live blips onto trail buffer
        tCtx.save();
        const grad = tCtx.createRadialGradient(cx, cy, 0, cx, cy, maxR);
        grad.addColorStop(0, this._resolveColor(p, timeSec, 0.1, 0.05));
        grad.addColorStop(1, this._resolveColor(p, timeSec, 0.3, 0.45));
        tCtx.fillStyle = grad;
        tCtx.beginPath();
        tCtx.moveTo(cx, cy);
        tCtx.arc(cx, cy, maxR, sweepAng - 0.32, sweepAng);
        tCtx.closePath();
        tCtx.fill();

        tCtx.strokeStyle = this._resolveColor(p, timeSec, 0.1, 0.95);
        tCtx.lineWidth = Math.max(1, Number(p.lineWidth) || 1.75);
        tCtx.beginPath();
        tCtx.moveTo(cx, cy);
        tCtx.lineTo(cx + Math.cos(sweepAng) * maxR, cy + Math.sin(sweepAng) * maxR);
        tCtx.stroke();

        // Spawn radar blips along sweep when audio energy exceeds threshold
        const energy = Math.max(bass, mid * 0.85, high * 0.7) * gain;
        if (energy >= blipThresh) {
          for (let rIdx = 0; rIdx < 3; rIdx++) {
            const v = getBin(rIdx * 12, 48);
            if (v >= blipThresh * 0.8) {
              const br = maxR * (0.2 + v * 0.75);
              const bx = cx + Math.cos(sweepAng) * br;
              const by = cy + Math.sin(sweepAng) * br;
              tCtx.fillStyle = '#ffffff';
              tCtx.beginPath();
              tCtx.arc(bx, by, 3 + v * 4, 0, Math.PI * 2);
              tCtx.fill();
            }
          }
        }
        tCtx.restore();

        // Composite trail + crisp concentric rings
        ctx.drawImage(this.trailCanvas, 0, 0);
        ctx.strokeStyle = this._resolveColor(p, timeSec, 0.5, 0.4);
        ctx.lineWidth = Math.max(0.75, (Number(p.lineWidth) || 1.5) * 0.65);
        for (let r = 1; r <= rings; r++) {
          ctx.beginPath();
          ctx.arc(cx, cy, (maxR / rings) * r, 0, Math.PI * 2);
          ctx.stroke();
        }
        // Crosshair
        ctx.beginPath();
        ctx.moveTo(cx - maxR, cy); ctx.lineTo(cx + maxR, cy);
        ctx.moveTo(cx, cy - maxR); ctx.lineTo(cx, cy + maxR);
        ctx.stroke();
      } else {
        // Scope (Wave / Mirror / XY) with Rising Zero-Crossing Trigger Lock
        const td = timeDomain && timeDomain.length >= 128 ? timeDomain : null;
        const N = td ? Math.min(512, Math.floor(td.length * 0.5)) : 160;
        const amp = Math.max(0.1, Number(p.scopeAmp) || 0.85) * masterScale;
        const sMode = p.scopeMode || 'wave';
        const rot = timeSec * (Number(p.rotSpeed) || 0);
        const trigOffset = p.scopeTrigger ? 0 : (timeSec * 3.5);

        let trigStart = 0;
        if (td && p.scopeTrigger) {
          const searchEnd = Math.max(1, td.length - N - 1);
          for (let k = 1; k < searchEnd; k++) {
            if (td[k - 1] <= 0 && td[k] > 0) {
              trigStart = k;
              break;
            }
          }
        }

        ctx.strokeStyle = this._resolveColor(p, timeSec, 0.25, 0.92);
        ctx.lineWidth = Math.max(0.5, Number(p.scopeLineWidth) || 1.5);

        if (sMode === 'xy') {
          ctx.beginPath();
          const quadShift = Math.max(1, Math.floor(N * 0.25));
          for (let i = 0; i < N; i++) {
            let rx, ry;
            if (td) {
              const s1 = Math.max(-1, Math.min(1, td[(trigStart + i) % td.length] * gain * 1.4));
              const s2 = Math.max(-1, Math.min(1, td[(trigStart + i + quadShift) % td.length] * gain * 1.4));
              rx = s1 * Math.min(W, H) * 0.34 * amp;
              ry = s2 * Math.min(W, H) * 0.34 * amp;
            } else {
              const t = (i / N) * Math.PI * 2;
              const v1 = getBin(i % 64, 64);
              const v2 = getBin((i + 16) % 64, 64);
              rx = Math.cos(t * 2 + rot) * (0.25 + v1 * 0.75) * Math.min(W, H) * 0.32 * amp;
              ry = Math.sin(t * 3 + timeSec * 2.4) * (0.25 + v2 * 0.75) * Math.min(W, H) * 0.32 * amp;
            }
            const x = cx + rx;
            const y = cy + ry;
            if (i === 0) ctx.moveTo(x, y);
            else ctx.lineTo(x, y);
          }
          if (!td) ctx.closePath();
          ctx.stroke();
        } else {
          const sampleScope = (i) => {
            if (td) {
              return Math.max(-1, Math.min(1, td[(trigStart + i) % td.length] * gain * 1.5));
            }
            const v = getBin(i % 64, 64);
            return Math.sin(i * 0.22 + trigOffset + (p.scopeTrigger ? 0 : timeSec * 9.0)) * (0.15 + v * 0.85);
          };

          ctx.beginPath();
          for (let i = 0; i < N; i++) {
            const x = (i / (N - 1)) * W;
            const wave = sampleScope(i);
            const y = cy - wave * H * 0.28 * amp;
            if (i === 0) ctx.moveTo(x, y);
            else ctx.lineTo(x, y);
          }
          ctx.stroke();

          if (sMode === 'mirror') {
            ctx.strokeStyle = this._resolveColor(p, timeSec, 0.75, 0.65);
            ctx.beginPath();
            for (let i = 0; i < N; i++) {
              const x = (i / (N - 1)) * W;
              const wave = sampleScope(i);
              const y = cy + wave * H * 0.28 * amp;
              if (i === 0) ctx.moveTo(x, y);
              else ctx.lineTo(x, y);
            }
            ctx.stroke();
          }

          ctx.strokeStyle = 'rgba(255, 255, 255, 0.18)';
          ctx.lineWidth = 1;
          ctx.beginPath();
          ctx.moveTo(0, cy);
          ctx.lineTo(W, cy);
          ctx.stroke();
        }
      }
      ctx.restore();
      return this.canvas;
    }
  }

  /**
   * 2. Exact 4-Corner Homography -> CSS matrix3d() for Projection Mapping
   */
  function solveLinear8(A, b) {
    const n = 8;
    const M = A.map((row, i) => row.concat([b[i]]));
    for (let col = 0; col < n; col++) {
      let maxRow = col;
      for (let r = col + 1; r < n; r++) {
        if (Math.abs(M[r][col]) > Math.abs(M[maxRow][col])) maxRow = r;
      }
      const tmp = M[col]; M[col] = M[maxRow]; M[maxRow] = tmp;
      const piv = M[col][col];
      if (Math.abs(piv) < 1e-10) return null;
      for (let j = col; j <= n; j++) M[col][j] /= piv;
      for (let r = 0; r < n; r++) {
        if (r === col) continue;
        const f = M[r][col];
        for (let j = col; j <= n; j++) M[r][j] -= f * M[col][j];
      }
    }
    return M.map((row) => row[n]);
  }

  function computeCornerPinMatrix3d(w, h, cornersNorm) {
    if (!cornersNorm || cornersNorm.length !== 4) return 'none';
    const src = [[0, 0], [w, 0], [w, h], [0, h]];
    const dst = cornersNorm.map((c) => [c.x * w, c.y * h]);
    const A = [];
    const b = [];
    for (let i = 0; i < 4; i++) {
      const [sx, sy] = src[i];
      const [dx, dy] = dst[i];
      A.push([sx, sy, 1, 0, 0, 0, -dx * sx, -dx * sy]);
      b.push(dx);
      A.push([0, 0, 0, sx, sy, 1, -dy * sx, -dy * sy]);
      b.push(dy);
    }
    const x = solveLinear8(A, b);
    if (!x) return 'none';
    const m = [
      x[0], x[3], 0, x[6],
      x[1], x[4], 0, x[7],
      0,    0,    1, 0,
      x[2], x[5], 0, 1,
    ];
    return `matrix3d(${m.map((v) => v.toFixed(6)).join(',')})`;
  }

  /**
   * 3. Geometric Projection Mapping Output Masks (CSS clip-path)
   */
  const OUTPUT_MASKS = {
    none:     { name: 'Full Frame', clip: 'none' },
    circle:   { name: 'Circle / Dome', clip: 'circle(46% at 50% 50%)' },
    hex:      { name: 'Hexagon Stage', clip: 'polygon(25% 5%, 75% 5%, 98% 50%, 75% 95%, 25% 95%, 2% 50%)' },
    diamond:  { name: 'Diamond LED', clip: 'polygon(50% 2%, 98% 50%, 50% 98%, 2% 50%)' },
    triangle: { name: 'Triangle DJ Booth', clip: 'polygon(50% 4%, 96% 94%, 4% 94%)' },
    wide:     { name: 'Cinema 21:9 Strip', clip: 'inset(14% 0% 14% 0%)' },
    pillar:   { name: 'Vertical Pillar 9:16', clip: 'inset(0% 34% 0% 34%)' },
    octa:     { name: 'Octagon Portal', clip: 'polygon(30% 4%, 70% 4%, 96% 30%, 96% 70%, 70% 96%, 30% 96%, 4% 70%, 4% 30%)' },
  };

  /**
   * 4. Procedural Built-in DJ Logo Generator
   */
  function makeBuiltInLogoDataUrl(style) {
    const c = document.createElement('canvas');
    c.width = 512; c.height = 512;
    const ctx = c.getContext('2d');
    ctx.translate(256, 256);
    if (style === 'cyber-ring') {
      ctx.strokeStyle = '#00e5ff'; ctx.lineWidth = 14;
      ctx.beginPath(); ctx.arc(0, 0, 185, 0, Math.PI * 2); ctx.stroke();
      ctx.strokeStyle = '#ff1f8e'; ctx.lineWidth = 8;
      ctx.beginPath(); ctx.arc(0, 0, 155, 0.3, Math.PI * 1.65); ctx.stroke();
      ctx.fillStyle = '#ffffff'; ctx.font = '900 72px system-ui, sans-serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      ctx.fillText('VJ.Manabirds', 0, -14);
      ctx.fillStyle = '#00e5ff'; ctx.font = '700 32px monospace';
      ctx.fillText('VJ極楽鳥', 0, 52);
    } else if (style === 'wa-crest') {
      ctx.strokeStyle = '#ffd75e'; ctx.lineWidth = 14;
      ctx.beginPath(); ctx.arc(0, 0, 190, 0, Math.PI * 2); ctx.stroke();
      ctx.lineWidth = 5;
      ctx.beginPath(); ctx.arc(0, 0, 165, 0, Math.PI * 2); ctx.stroke();
      ctx.fillStyle = '#ffd75e'; ctx.font = '900 120px system-ui, sans-serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      ctx.fillText('VJ', 0, 6);
    } else {
      ctx.strokeStyle = '#00e5ff'; ctx.lineWidth = 16;
      ctx.beginPath(); ctx.moveTo(0, -185); ctx.lineTo(185, 145); ctx.lineTo(-185, 145); ctx.closePath(); ctx.stroke();
      ctx.strokeStyle = '#ff1f8e'; ctx.lineWidth = 8;
      ctx.beginPath(); ctx.moveTo(0, -135); ctx.lineTo(135, 115); ctx.lineTo(-135, 115); ctx.closePath(); ctx.stroke();
      ctx.fillStyle = '#ffffff'; ctx.font = '900 54px system-ui, sans-serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      ctx.fillText('SOUND', 0, 42);
    }
    return c.toDataURL('image/png');
  }

  return {
    AudioVisualizer,
    DEFAULT_VIZ_PARAMS,
    getVizParams,
    setVizParams,
    computeCornerPinMatrix3d,
    OUTPUT_MASKS,
    makeBuiltInLogoDataUrl,
  };
})();
