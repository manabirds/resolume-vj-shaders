/**
 * VJ Shader Studio — Live Multi-Media Sources, Pro Audio Visualizers,
 * DJ Logo Overlay Renderer, and 4-Corner Homography Projection Mapping Math.
 */
window.VJMediaKit = (function () {
  'use strict';

  /**
   * 1. Real-Time Audio Visualizer Renderer (Canvas2D -> WebGL Texture Source)
   * Modes: 'viz-radial' | 'viz-bars' | 'viz-scope' | 'viz-radar'
   */
  class AudioVisualizer {
    constructor(width = 1280, height = 720) {
      this.canvas = document.createElement('canvas');
      this.canvas.width = width;
      this.canvas.height = height;
      this.ctx = this.canvas.getContext('2d');
      this.peaks = new Float32Array(64);
      this.mode = 'viz-radial';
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

      // Slight persistence fade for pro phosphor trail
      ctx.fillStyle = 'rgba(0, 0, 0, 0.28)';
      ctx.fillRect(0, 0, W, H);

      const bins = freqBins && freqBins.length >= 32 ? freqBins : null;
      const getBin = (i, total) => {
        if (bins) {
          const idx = Math.min(bins.length - 1, Math.floor((i / total) * (bins.length * 0.72)));
          return bins[idx] / 255;
        }
        // Synthetic musical spectrum driven by beat sim
        const f = i / total;
        const w = Math.sin(f * 14 - timeSec * 5.2) * 0.5 + 0.5;
        const v = (1 - f) * bass * 0.95 + Math.sin(f * Math.PI) * mid * 0.75 + f * high * 0.8 + w * 0.14;
        return Math.max(0.03, Math.min(1.0, v));
      };

      ctx.save();
      if (this.mode === 'viz-radial') {
        const N = 64;
        const baseR = Math.min(W, H) * (0.21 + bass * 0.055);
        // Inner kick aura
        const grad = ctx.createRadialGradient(cx, cy, baseR * 0.2, cx, cy, baseR * 1.45);
        grad.addColorStop(0, `rgba(0, 229, 255, ${0.35 + bass * 0.45})`);
        grad.addColorStop(0.55, `rgba(255, 31, 142, ${0.15 + mid * 0.25})`);
        grad.addColorStop(1, 'rgba(0, 0, 0, 0)');
        ctx.fillStyle = grad;
        ctx.beginPath();
        ctx.arc(cx, cy, baseR * 1.45, 0, Math.PI * 2);
        ctx.fill();

        for (let i = 0; i < N; i++) {
          const v = getBin(i, N);
          const ang = (i / N) * Math.PI * 2 - Math.PI * 0.5 + timeSec * 0.22;
          const len = v * Math.min(W, H) * 0.26;
          const x0 = cx + Math.cos(ang) * baseR;
          const y0 = cy + Math.sin(ang) * baseR;
          const x1 = cx + Math.cos(ang) * (baseR + len);
          const y1 = cy + Math.sin(ang) * (baseR + len);
          const hue = (185 + (i / N) * 165 + timeSec * 35) % 360;
          ctx.strokeStyle = `hsl(${hue}, 100%, ${55 + v * 35}%)`;
          ctx.lineWidth = Math.max(3, (W / 240) * (0.7 + v));
          ctx.lineCap = 'round';
          ctx.beginPath();
          ctx.moveTo(x0, y0);
          ctx.lineTo(x1, y1);
          ctx.stroke();
        }
        // Crisp center ring
        ctx.strokeStyle = '#ffffff';
        ctx.lineWidth = 3 + bass * 5;
        ctx.beginPath();
        ctx.arc(cx, cy, baseR * 0.94, 0, Math.PI * 2);
        ctx.stroke();
      } else if (this.mode === 'viz-bars') {
        const N = 48;
        const padX = W * 0.06;
        const usableW = W - padX * 2;
        const gap = 6;
        const barW = Math.max(4, (usableW - gap * (N - 1)) / N);
        const maxH = H * 0.72;
        const baseY = H * 0.86;
        for (let i = 0; i < N; i++) {
          const v = getBin(i, N);
          this.peaks[i] = Math.max(v, this.peaks[i] - 0.015);
          const h = v * maxH;
          const x = padX + i * (barW + gap);
          const hue = (185 + (i / N) * 140 + timeSec * 20) % 360;
          const g = ctx.createLinearGradient(x, baseY, x, baseY - maxH);
          g.addColorStop(0, `hsl(${hue}, 100%, 48%)`);
          g.addColorStop(0.7, `hsl(${(hue + 50) % 360}, 100%, 60%)`);
          g.addColorStop(1, '#ffffff');
          ctx.fillStyle = g;
          ctx.fillRect(x, baseY - h, barW, h);
          // Peak hold cap
          ctx.fillStyle = '#ffffff';
          ctx.fillRect(x, baseY - this.peaks[i] * maxH - 6, barW, 4);
        }
      } else if (this.mode === 'viz-scope') {
        const N = 96;
        for (let ch = 0; ch < 2; ch++) {
          ctx.beginPath();
          for (let i = 0; i < N; i++) {
            const x = (i / (N - 1)) * W;
            const v = getBin(i % 48, 48);
            const wave = Math.sin(i * 0.25 + timeSec * (8 + ch * 3)) * (0.25 + v * 0.85);
            const y = cy + (ch === 0 ? -H * 0.14 : H * 0.14) + wave * H * 0.22;
            if (i === 0) ctx.moveTo(x, y);
            else ctx.lineTo(x, y);
          }
          ctx.strokeStyle = ch === 0 ? '#00e5ff' : '#ff1f8e';
          ctx.lineWidth = 4 + bass * 4;
          ctx.shadowBlur = 18;
          ctx.shadowColor = ch === 0 ? '#00e5ff' : '#ff1f8e';
          ctx.stroke();
        }
      } else {
        // viz-radar: Cyber BPM Pulse Radar & Telemetry
        const R = Math.min(W, H) * 0.42;
        const beatPhase = (timeSec * (bpm / 60)) % 1.0;
        ctx.strokeStyle = 'rgba(0, 229, 255, 0.35)';
        ctx.lineWidth = 2;
        for (let k = 1; k <= 4; k++) {
          ctx.beginPath();
          ctx.arc(cx, cy, (R * k) / 4, 0, Math.PI * 2);
          ctx.stroke();
        }
        // Expanding beat ring
        const br = beatPhase * R;
        ctx.strokeStyle = `rgba(255, 31, 142, ${1 - beatPhase})`;
        ctx.lineWidth = 5 + bass * 8;
        ctx.beginPath();
        ctx.arc(cx, cy, br, 0, Math.PI * 2);
        ctx.stroke();
        // Sweeping radar hand
        const ang = timeSec * (bpm / 60) * Math.PI * 0.5;
        ctx.strokeStyle = '#00e5ff';
        ctx.lineWidth = 4;
        ctx.beginPath();
        ctx.moveTo(cx, cy);
        ctx.lineTo(cx + Math.cos(ang) * R, cy + Math.sin(ang) * R);
        ctx.stroke();
        // BPM readout
        ctx.fillStyle = '#ffffff';
        ctx.font = 'bold 34px monospace';
        ctx.textAlign = 'center';
        ctx.fillText(`${Math.round(bpm)} BPM`, cx, cy + 12);
      }
      ctx.restore();
      return this.canvas;
    }
  }

  /**
   * 2. Exact 4-Corner Homography -> CSS matrix3d() for Projection Mapping
   * Maps unit square (0,0)-(W,0)-(W,H)-(0,H) to arbitrary quadrilateral corners.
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
    // cornersNorm: [{x,y}, ...] for TL, TR, BR, BL in normalized [0..1]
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
    // 4x4 column-major CSS matrix3d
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
    none:     { name: 'Full Frame (全画面)', clip: 'none' },
    circle:   { name: 'Circle / Dome (円形)', clip: 'circle(46% at 50% 50%)' },
    hex:      { name: 'Hexagon Stage (六角形)', clip: 'polygon(25% 5%, 75% 5%, 98% 50%, 75% 95%, 25% 95%, 2% 50%)' },
    diamond:  { name: 'Diamond LED (菱形)', clip: 'polygon(50% 2%, 98% 50%, 50% 98%, 2% 50%)' },
    triangle: { name: 'Triangle DJ Booth (三角)', clip: 'polygon(50% 4%, 96% 94%, 4% 94%)' },
    wide:     { name: 'Cinema 21:9 Strip', clip: 'inset(14% 0% 14% 0%)' },
    pillar:   { name: 'Vertical Pillar 9:16', clip: 'inset(0% 34% 0% 34%)' },
    octa:     { name: 'Octagon Portal (八角形)', clip: 'polygon(30% 4%, 70% 4%, 96% 30%, 96% 70%, 70% 96%, 30% 96%, 4% 70%, 4% 30%)' },
  };

  /**
   * 4. Procedural Built-in DJ Logo Generator (when user hasn't uploaded PNG yet)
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
      ctx.fillText('VJ LIVE', 0, -14);
      ctx.fillStyle = '#00e5ff'; ctx.font = '700 32px monospace';
      ctx.fillText('MANABIRDS', 0, 52);
    } else if (style === 'wa-crest') {
      ctx.strokeStyle = '#ffd75e'; ctx.lineWidth = 14;
      ctx.beginPath(); ctx.arc(0, 0, 190, 0, Math.PI * 2); ctx.stroke();
      ctx.lineWidth = 5;
      ctx.beginPath(); ctx.arc(0, 0, 165, 0, Math.PI * 2); ctx.stroke();
      ctx.fillStyle = '#ffd75e'; ctx.font = '900 180px "Yu Mincho", serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      ctx.fillText('響', 0, 12);
    } else {
      // neon-triangle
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
