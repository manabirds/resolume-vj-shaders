/* Lightweight offline QR Code generator (Byte mode, ECC Level L, Versions 1-8). */
(function (global) {
  'use strict';

  const EXP = new Uint8Array(512);
  const LOG = new Uint8Array(256);
  {
    let x = 1;
    for (let i = 0; i < 255; i++) {
      EXP[i] = x;
      LOG[x] = i;
      x <<= 1;
      if (x & 0x100) x ^= 0x11d;
    }
    for (let i = 255; i < 512; i++) EXP[i] = EXP[i - 255];
  }

  function gfMul(a, b) {
    return a === 0 || b === 0 ? 0 : EXP[LOG[a] + LOG[b]];
  }

  function rsGenerator(degree) {
    let poly = [1];
    for (let i = 0; i < degree; i++) {
      const next = new Array(poly.length + 1).fill(0);
      const factor = EXP[i];
      for (let j = 0; j < poly.length; j++) {
        next[j] ^= poly[j];
        next[j + 1] ^= gfMul(poly[j], factor);
      }
      poly = next;
    }
    return poly;
  }

  function rsEncode(data, ecLen) {
    const gen = rsGenerator(ecLen);
    const res = new Uint8Array(data.length + ecLen);
    res.set(data);
    for (let i = 0; i < data.length; i++) {
      const coef = res[i];
      if (coef !== 0) {
        for (let j = 0; j < gen.length; j++) {
          res[i + j] ^= gfMul(gen[j], coef);
        }
      }
    }
    return res.slice(data.length);
  }

  // [version, dataCodewordsTotal, ecPerBlock, numBlocks, alignmentCenters]
  const VERSIONS = [
    null,
    [1, 19, 7, 1, []],
    [2, 34, 10, 1, [6, 18]],
    [3, 55, 15, 1, [6, 22]],
    [4, 80, 20, 1, [6, 26]],
    [5, 108, 26, 1, [6, 30]],
    [6, 136, 18, 2, [6, 34]],
    [7, 156, 20, 2, [6, 22, 38]],
    [8, 194, 24, 2, [6, 24, 42]],
  ];

  function encodeBits(bytes) {
    let ver = 0;
    for (let v = 1; v < VERSIONS.length; v++) {
      const cap = VERSIONS[v][1];
      const headerBytes = 2; // 4-bit mode + 8-bit length + 4-bit terminator = 16 bits
      if (bytes.length + headerBytes <= cap) { ver = v; break; }
    }
    if (!ver) throw new Error('QR payload too long');

    const totalData = VERSIONS[ver][1];
    const bits = [];
    const pushBits = (val, len) => {
      for (let i = len - 1; i >= 0; i--) bits.push((val >> i) & 1);
    };

    pushBits(0b0100, 4); // Byte mode
    pushBits(bytes.length, 8);
    for (let i = 0; i < bytes.length; i++) pushBits(bytes[i], 8);
    const maxBits = totalData * 8;
    const termLen = Math.min(4, maxBits - bits.length);
    pushBits(0, termLen);
    while (bits.length % 8 !== 0) bits.push(0);

    const data = [];
    for (let i = 0; i < bits.length; i += 8) {
      let b = 0;
      for (let j = 0; j < 8; j++) b = (b << 1) | bits[i + j];
      data.push(b);
    }
    const pads = [0xec, 0x11];
    let p = 0;
    while (data.length < totalData) {
      data.push(pads[p++ & 1]);
    }
    return { ver, data: Uint8Array.from(data) };
  }

  function interleaveBlocks(ver, rawData) {
    const [, totalData, ecLen, numBlocks] = VERSIONS[ver];
    const blockLen = Math.floor(totalData / numBlocks);
    const dataBlocks = [];
    const ecBlocks = [];
    for (let b = 0; b < numBlocks; b++) {
      const slice = rawData.slice(b * blockLen, (b + 1) * blockLen);
      dataBlocks.push(slice);
      ecBlocks.push(rsEncode(slice, ecLen));
    }
    const out = [];
    for (let i = 0; i < blockLen; i++) {
      for (let b = 0; b < numBlocks; b++) out.push(dataBlocks[b][i]);
    }
    for (let i = 0; i < ecLen; i++) {
      for (let b = 0; b < numBlocks; b++) out.push(ecBlocks[b][i]);
    }
    return out;
  }

  function createEmptyGrid(size) {
    return Array.from({ length: size }, () => new Int8Array(size).fill(-1));
  }

  function placeFinder(grid, r0, c0) {
    const size = grid.length;
    for (let dr = -1; dr <= 7; dr++) {
      for (let dc = -1; dc <= 7; dc++) {
        const r = r0 + dr, c = c0 + dc;
        if (r < 0 || r >= size || c < 0 || c >= size) continue;
        if (dr === -1 || dr === 7 || dc === -1 || dc === 7) {
          grid[r][c] = 0;
        } else if (dr === 0 || dr === 6 || dc === 0 || dc === 6 || (dr >= 2 && dr <= 4 && dc >= 2 && dc <= 4)) {
          grid[r][c] = 1;
        } else {
          grid[r][c] = 0;
        }
      }
    }
  }

  function placeAlignment(grid, r0, c0) {
    for (let dr = -2; dr <= 2; dr++) {
      for (let dc = -2; dc <= 2; dc++) {
        const on = Math.abs(dr) === 2 || Math.abs(dc) === 2 || (dr === 0 && dc === 0);
        grid[r0 + dr][c0 + dc] = on ? 1 : 0;
      }
    }
  }

  function formatBits(mask) {
    const data = (1 << 3) | mask; // ECC L = 01
    let rem = data << 10;
    for (let i = 4; i >= 0; i--) {
      if ((rem >> (i + 10)) & 1) rem ^= 0x537 << i;
    }
    return ((data << 10) | rem) ^ 0x5412;
  }

  function versionBits(ver) {
    let rem = ver << 12;
    for (let i = 5; i >= 0; i--) {
      if ((rem >> (i + 12)) & 1) rem ^= 0x1f25 << i;
    }
    return (ver << 12) | rem;
  }

  function applyFormatAndVersion(grid, ver, mask) {
    const size = grid.length;
    const fmt = formatBits(mask);
    for (let i = 0; i < 15; i++) {
      const bit = (fmt >> i) & 1;
      if (i < 6) grid[8][i] = bit;
      else if (i < 8) grid[8][i + 1] = bit;
      else grid[8][size - 15 + i] = bit;

      if (i < 8) grid[size - 1 - i][8] = bit;
      else if (i < 9) grid[15 - i][8] = bit;
      else grid[14 - i][8] = bit;
    }
    grid[size - 8][8] = 1; // Dark module

    if (ver >= 7) {
      const vbits = versionBits(ver);
      for (let i = 0; i < 18; i++) {
        const bit = (vbits >> i) & 1;
        const a = Math.floor(i / 3), b = i % 3;
        grid[size - 11 + b][a] = bit;
        grid[a][size - 11 + b] = bit;
      }
    }
  }

  function maskFn(mask, r, c) {
    switch (mask) {
      case 0: return (r + c) % 2 === 0;
      case 1: return r % 2 === 0;
      case 2: return c % 3 === 0;
      case 3: return (r + c) % 3 === 0;
      case 4: return (Math.floor(r / 2) + Math.floor(c / 3)) % 2 === 0;
      case 5: return ((r * c) % 2) + ((r * c) % 3) === 0;
      case 6: return (((r * c) % 2) + ((r * c) % 3)) % 2 === 0;
      default: return (((r + c) % 2) + ((r * c) % 3)) % 2 === 0;
    }
  }

  function penaltyScore(grid) {
    const n = grid.length;
    let score = 0;
    for (let r = 0; r < n; r++) {
      let run = 1;
      for (let c = 1; c < n; c++) {
        if (grid[r][c] === grid[r][c - 1]) {
          run++;
          if (run === 5) score += 3;
          else if (run > 5) score += 1;
        } else run = 1;
      }
    }
    for (let c = 0; c < n; c++) {
      let run = 1;
      for (let r = 1; r < n; r++) {
        if (grid[r][c] === grid[r - 1][c]) {
          run++;
          if (run === 5) score += 3;
          else if (run > 5) score += 1;
        } else run = 1;
      }
    }
    for (let r = 0; r < n - 1; r++) {
      for (let c = 0; c < n - 1; c++) {
        const v = grid[r][c];
        if (v === grid[r][c + 1] && v === grid[r + 1][c] && v === grid[r + 1][c + 1]) score += 3;
      }
    }
    return score;
  }

  function generateMatrix(text) {
    const bytes = new TextEncoder().encode(String(text));
    const { ver, data } = encodeBits(bytes);
    const codewords = interleaveBlocks(ver, data);
    const size = ver * 4 + 17;

    const base = createEmptyGrid(size);
    placeFinder(base, 0, 0);
    placeFinder(base, 0, size - 7);
    placeFinder(base, size - 7, 0);

    for (let i = 8; i < size - 8; i++) {
      if (base[6][i] === -1) base[6][i] = i % 2 === 0 ? 1 : 0;
      if (base[i][6] === -1) base[i][6] = i % 2 === 0 ? 1 : 0;
    }

    const centers = VERSIONS[ver][4];
    for (const r of centers) {
      for (const c of centers) {
        if (base[r][c] === -1) placeAlignment(base, r, c);
      }
    }

    // Reserve format & version areas
    for (let i = 0; i < 9; i++) {
      if (base[8][i] === -1) base[8][i] = 0;
      if (base[i][8] === -1) base[i][8] = 0;
    }
    for (let i = 0; i < 8; i++) {
      if (base[8][size - 8 + i] === -1) base[8][size - 8 + i] = 0;
      if (base[size - 8 + i][8] === -1) base[size - 8 + i][8] = 0;
    }
    if (ver >= 7) {
      for (let a = 0; a < 6; a++) {
        for (let b = 0; b < 3; b++) {
          base[size - 11 + b][a] = 0;
          base[a][size - 11 + b] = 0;
        }
      }
    }

    const isFunc = base.map((row) => row.map((v) => v !== -1));
    let bitIdx = 0;
    const totalBits = codewords.length * 8;
    let up = true;
    for (let col = size - 1; col > 0; col -= 2) {
      if (col === 6) col--;
      for (let step = 0; step < size; step++) {
        const r = up ? size - 1 - step : step;
        for (let dx = 0; dx < 2; dx++) {
          const c = col - dx;
          if (isFunc[r][c]) continue;
          let bit = 0;
          if (bitIdx < totalBits) {
            bit = (codewords[bitIdx >> 3] >> (7 - (bitIdx & 7))) & 1;
            bitIdx++;
          }
          base[r][c] = bit;
        }
      }
      up = !up;
    }

    let bestGrid = null;
    let bestScore = Infinity;
    for (let mask = 0; mask < 8; mask++) {
      const g = base.map((row) => Int8Array.from(row));
      for (let r = 0; r < size; r++) {
        for (let c = 0; c < size; c++) {
          if (!isFunc[r][c] && maskFn(mask, r, c)) g[r][c] ^= 1;
        }
      }
      applyFormatAndVersion(g, ver, mask);
      const sc = penaltyScore(g);
      if (sc < bestScore) { bestScore = sc; bestGrid = g; }
    }
    return bestGrid;
  }

  function drawToCanvas(canvas, text, sizePx) {
    const grid = generateMatrix(text);
    const n = grid.length;
    const quiet = 4;
    const total = n + quiet * 2;
    const px = sizePx || 220;
    canvas.width = px;
    canvas.height = px;
    const ctx = canvas.getContext('2d');
    ctx.fillStyle = '#ffffff';
    ctx.fillRect(0, 0, px, px);
    const cell = px / total;
    ctx.fillStyle = '#07090f';
    for (let r = 0; r < n; r++) {
      for (let c = 0; c < n; c++) {
        if (grid[r][c]) {
          const x = Math.floor((c + quiet) * cell);
          const y = Math.floor((r + quiet) * cell);
          const w = Math.ceil((c + quiet + 1) * cell) - x;
          const h = Math.ceil((r + quiet + 1) * cell) - y;
          ctx.fillRect(x, y, w, h);
        }
      }
    }
  }

  global.VJQR = { generateMatrix, drawToCanvas };
})(typeof window !== 'undefined' ? window : globalThis);
