/**
 * Kiwami VJ-Deck (極・VJ-Deck) — Live Multi-Media Sources, Minimal Audio Visualizers,
 * DJ Logo Overlay Renderer, and 4-Corner Homography Projection Mapping Math.
 */
window.VJMediaKit = (function () {
  'use strict';

  /**
   * 1. Minimal Audio Visualizer Renderer (Canvas2D -> WebGL Texture Source)
   * Modes: 'viz-radial' (Geo Ring) | 'viz-bars' (Minimal Spectrum) | 'viz-scope' (Thin Waveform)
   */
  class AudioVisualizer {
    constructor(width = 1280, height = 720) {
      this.canvas = document.createElement('canvas');
      this.canvas.width = width;
      this.canvas.height = height;
      this.ctx = this.canvas.getContext('2d');
      this.peaks = new Float32Array(96);
      this.mode = 'viz-radial';
    }

    clear() {
      this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
    }

    draw(mode, freqBins, audio, bpm, timeSec) {
      this.mode = mode || this.mode;
      const ctx = this.ctx;
      const W = this.canvas.width;
      const H = this.canvas.height;
      const cx = W * 0.5;
      const cy = H * 0.5;
      const bass = audio ? audio.bass : 0;
      const mid = audio ? audio.mid : 0;
      const high = audio ? audio.high : 0;

      ctx.clearRect(0, 0, W, H);

      const bins = freqBins && freqBins.length >= 32 ? freqBins : null;
      const getBin = (i, total) => {
        if (bins) {
          const idx = Math.min(bins.length - 1, Math.floor((i / total) * (bins.length * 0.72)));
          return bins[idx] / 255;
        }
        const f = i / total;
        const w = Math.sin(f * 14 - timeSec * 5.2) * 0.5 + 0.5;
        const v = (1 - f) * bass * 0.9 + Math.sin(f * Math.PI) * mid * 0.7 + f * high * 0.75 + w * 0.12;
        return Math.max(0.02, Math.min(1.0, v));
      };

      ctx.save();
      if (this.mode === 'viz-radial') {
        // Geo Ring: Delicate minimal geometric rings scaling with audio
        const N = 72;
        const baseR = Math.min(W, H) * (0.24 + bass * 0.045);

        // Outer thin geometric polygon ring
        ctx.strokeStyle = 'rgba(0, 229, 255, 0.85)';
        ctx.lineWidth = 1.5;
        ctx.beginPath();
        for (let i = 0; i <= N; i++) {
          const idx = i % N;
          const v = getBin(idx, N);
          const ang = (idx / N) * Math.PI * 2 - Math.PI * 0.5 + timeSec * 0.15;
          const r = baseR + v * Math.min(W, H) * 0.14;
          const x = cx + Math.cos(ang) * r;
          const y = cy + Math.sin(ang) * r;
          if (i === 0) ctx.moveTo(x, y);
          else ctx.lineTo(x, y);
        }
        ctx.closePath();
        ctx.stroke();

        // Inner crisp monochrome reference ring
        ctx.strokeStyle = 'rgba(255, 255, 255, 0.6)';
        ctx.lineWidth = 1.0;
        ctx.beginPath();
        ctx.arc(cx, cy, baseR * 0.86, 0, Math.PI * 2);
        ctx.stroke();

        // Subtle cardinal ticks
        ctx.strokeStyle = 'rgba(0, 229, 255, 0.45)';
        for (let k = 0; k < 8; k++) {
          const a = (k / 8) * Math.PI * 2 + timeSec * 0.08;
          ctx.beginPath();
          ctx.moveTo(cx + Math.cos(a) * (baseR * 0.78), cy + Math.sin(a) * (baseR * 0.78));
          ctx.lineTo(cx + Math.cos(a) * (baseR * 0.94), cy + Math.sin(a) * (baseR * 0.94));
          ctx.stroke();
        }
      } else if (this.mode === 'viz-bars') {
        // Minimal Spectrum: Thin 1-2px lines, monochrome/cyan, sharp peak hold
        const N = 80;
        const padX = W * 0.08;
        const usableW = W - padX * 2;
        const step = usableW / N;
        const maxH = H * 0.62;
        const baseY = H * 0.82;

        // Baseline
        ctx.strokeStyle = 'rgba(255, 255, 255, 0.25)';
        ctx.lineWidth = 1;
        ctx.beginPath();
        ctx.moveTo(padX, baseY);
        ctx.lineTo(W - padX, baseY);
        ctx.stroke();

        for (let i = 0; i < N; i++) {
          const v = getBin(i, N);
          this.peaks[i] = Math.max(v, this.peaks[i] - 0.012);
          const h = v * maxH;
          const x = Math.round(padX + i * step + step * 0.5) + 0.5;

          // Thin 1.5px vertical line
          ctx.strokeStyle = i % 4 === 0 ? 'rgba(0, 229, 255, 0.9)' : 'rgba(226, 232, 240, 0.75)';
          ctx.lineWidth = 1.5;
          ctx.beginPath();
          ctx.moveTo(x, baseY);
          ctx.lineTo(x, baseY - h);
          ctx.stroke();

          // Sharp 2px peak-hold tick
          const py = baseY - this.peaks[i] * maxH - 4;
          ctx.fillStyle = '#00e5ff';
          ctx.fillRect(x - 1, py, 2, 2);
        }
      } else {
        // Thin Waveform: Clean 1px oscilloscope waveform without excessive glow
        const N = 160;
        ctx.strokeStyle = 'rgba(0, 229, 255, 0.92)';
        ctx.lineWidth = 1.25;
        ctx.beginPath();
        for (let i = 0; i < N; i++) {
          const x = (i / (N - 1)) * W;
          const v = getBin(i % 64, 64);
          const wave = Math.sin(i * 0.22 + timeSec * 9.0) * (0.15 + v * 0.85);
          const y = cy + wave * H * 0.24;
          if (i === 0) ctx.moveTo(x, y);
          else ctx.lineTo(x, y);
        }
        ctx.stroke();

        // Subtle center reference hairline
        ctx.strokeStyle = 'rgba(255, 255, 255, 0.18)';
        ctx.lineWidth = 1;
        ctx.beginPath();
        ctx.moveTo(0, cy);
        ctx.lineTo(W, cy);
        ctx.stroke();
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

  return { AudioVisualizer, computeCornerPinMatrix3d, OUTPUT_MASKS, makeBuiltInLogoDataUrl };
})();
