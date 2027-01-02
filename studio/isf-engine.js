/**
 * Kiwami VJ-Deck (極・VJ-Deck) — WebGL2 Multi-Layer Composite ISF 2.0 + 52-Style Hyper Text Engine
 * Runs at 60fps in both Control Preview and Fullscreen/Spout Output (RGBA transparent supported).
 *
 * Copyright (c) DJ/VJ Manabirds. All rights reserved.
 * Unauthorized reproduction, redistribution, AI/ML training, scraping, or reverse engineering is prohibited.
 */
window.VJShaderEngine = (function () {
  'use strict';

  const FULLSCREEN_VS = `#version 300 es
    precision highp float;
    const vec2 POS[3] = vec2[3](vec2(-1.0, -1.0), vec2(3.0, -1.0), vec2(-1.0, 3.0));
    out vec2 v_uv;
    void main() {
      vec2 p = POS[gl_VertexID];
      gl_Position = vec4(p, 0.0, 1.0);
      v_uv = p * 0.5 + 0.5;
    }
  `;

  const FALLBACK_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;
    uniform float u_time;
    uniform vec2 u_resolution;
    void main() {
      vec2 uv = (gl_FragCoord.xy - 0.5 * u_resolution) / min(u_resolution.x, u_resolution.y);
      float r = length(uv);
      float g = exp(-abs(sin(r * 14.0 - u_time * 3.0)) * 12.0);
      fragColor = vec4(vec3(0.05, 0.7, 1.0) * g * 0.4, 1.0);
    }
  `;

  const DEFAULT_FX_ORDER = Object.freeze(['transform', 'kaleido', 'polKaleido', 'wall', 'glitch', 'glow']);
  const FX_ORDER_ID_MAP = Object.freeze({
    transform: 0,
    kaleido: 1,
    polKaleido: 2,
    wall: 3,
    glitch: 4,
    glow: 5,
  });

  function normalizeFxOrder(rawOrder) {
    const out = [];
    const seen = new Set();
    if (Array.isArray(rawOrder)) {
      for (const k of rawOrder) {
        if (typeof k === 'string' && Object.prototype.hasOwnProperty.call(FX_ORDER_ID_MAP, k) && !seen.has(k)) {
          seen.add(k);
          out.push(k);
        }
      }
    }
    for (const k of DEFAULT_FX_ORDER) {
      if (!seen.has(k)) {
        seen.add(k);
        out.push(k);
      }
    }
    return out;
  }

  function isFxOrderDefault(order) {
    if (!Array.isArray(order) || order.length !== DEFAULT_FX_ORDER.length) return false;
    for (let i = 0; i < DEFAULT_FX_ORDER.length; i++) {
      if (order[i] !== DEFAULT_FX_ORDER[i]) return false;
    }
    return true;
  }

  function fxOrderToIntArray(order) {
    const norm = normalizeFxOrder(order);
    return new Int32Array(norm.map((k) => FX_ORDER_ID_MAP[k] ?? 0));
  }

  const DEFAULT_LAYER_FX = Object.freeze({
    scale: 1.0,
    rotate: 0.0,
    posX: 0.0,
    posY: 0.0,
    mirrorX: false,
    mirrorY: false,
    kaleido: 0,
    kaleidoAngle: 0.0,
    polKaleido: 0.0,
    polSplits: 6,
    videoWall: 1,
    wallCols: 1,
    wallRows: 1,
    wallFlip: false,
    glitch: 0.0,
    glitchBlock: 0.5,
    glitchRate: 0.5,
    glitchColor: 0.5,
    glow: 0.0,
    fxOrder: DEFAULT_FX_ORDER,
  });

  function createDefaultLayerFx() {
    return { ...DEFAULT_LAYER_FX, fxOrder: [...DEFAULT_FX_ORDER] };
  }

  function normalizeLayerFx(raw) {
    const d = createDefaultLayerFx();
    if (!raw || typeof raw !== 'object') return d;
    if (Number.isFinite(Number(raw.scale))) d.scale = Math.max(0.25, Math.min(4.0, Number(raw.scale)));
    if (Number.isFinite(Number(raw.rotate))) d.rotate = Math.max(-180.0, Math.min(180.0, Number(raw.rotate)));
    if (Number.isFinite(Number(raw.posX))) d.posX = Math.max(-1.0, Math.min(1.0, Number(raw.posX)));
    if (Number.isFinite(Number(raw.posY))) d.posY = Math.max(-1.0, Math.min(1.0, Number(raw.posY)));
    d.mirrorX = Boolean(raw.mirrorX);
    d.mirrorY = Boolean(raw.mirrorY);
    const kal = Math.round(Number(raw.kaleido));
    if ([0, 2, 3, 4, 6, 8, 12].includes(kal)) d.kaleido = kal;
    if (Number.isFinite(Number(raw.kaleidoAngle))) d.kaleidoAngle = Math.max(-180.0, Math.min(180.0, Number(raw.kaleidoAngle)));
    if (Number.isFinite(Number(raw.polKaleido))) d.polKaleido = Math.max(0.0, Math.min(1.0, Number(raw.polKaleido)));
    const ps = Math.round(Number(raw.polSplits));
    if ([4, 6, 8].includes(ps)) d.polSplits = ps;
    const vw = Math.round(Number(raw.videoWall));
    if (vw >= 1 && vw <= 6) d.videoWall = vw;
    const wc = raw.wallCols !== undefined ? Math.round(Number(raw.wallCols)) : d.videoWall;
    const wr = raw.wallRows !== undefined ? Math.round(Number(raw.wallRows)) : d.videoWall;
    d.wallCols = (Number.isFinite(wc) && wc >= 1 && wc <= 6) ? wc : d.videoWall;
    d.wallRows = (Number.isFinite(wr) && wr >= 1 && wr <= 6) ? wr : d.videoWall;
    if (d.wallCols === d.wallRows) d.videoWall = d.wallCols;
    else d.videoWall = Math.max(d.wallCols, d.wallRows);
    d.wallFlip = Boolean(raw.wallFlip);
    if (Number.isFinite(Number(raw.glitch))) d.glitch = Math.max(0.0, Math.min(1.0, Number(raw.glitch)));
    if (Number.isFinite(Number(raw.glitchBlock))) d.glitchBlock = Math.max(0.0, Math.min(1.0, Number(raw.glitchBlock)));
    if (Number.isFinite(Number(raw.glitchRate))) d.glitchRate = Math.max(0.0, Math.min(1.0, Number(raw.glitchRate)));
    if (Number.isFinite(Number(raw.glitchColor))) d.glitchColor = Math.max(0.0, Math.min(1.0, Number(raw.glitchColor)));
    if (Number.isFinite(Number(raw.glow))) d.glow = Math.max(0.0, Math.min(1.0, Number(raw.glow)));
    d.fxOrder = normalizeFxOrder(raw.fxOrder);
    return d;
  }

  function isLayerFxActive(fx) {
    if (!fx) return false;
    return (
      Math.abs((fx.scale ?? 1.0) - 1.0) > 0.002 ||
      Math.abs(fx.rotate ?? 0.0) > 0.1 ||
      Math.abs(fx.posX ?? 0.0) > 0.002 ||
      Math.abs(fx.posY ?? 0.0) > 0.002 ||
      Boolean(fx.mirrorX) ||
      Boolean(fx.mirrorY) ||
      (fx.kaleido ?? 0) >= 2 ||
      (fx.polKaleido ?? 0.0) > 0.002 ||
      (fx.wallCols ?? fx.videoWall ?? 1) >= 2 ||
      (fx.wallRows ?? fx.videoWall ?? 1) >= 2 ||
      (fx.glitch ?? 0.0) > 0.005 ||
      (fx.glow ?? 0.0) > 0.005
    );
  }

  const LAYER_FX_GLSL = `
    mat2 _lfxRot2(float a) {
      float c = cos(a), s = sin(a);
      return mat2(c, -s, s, c);
    }
    float _lfxHash21(vec2 p) {
      p = fract(p * vec2(123.34, 456.21));
      p += dot(p, p + 45.32);
      return fract(p.x * p.y);
    }
    vec4 _sampleLayerFx(
      sampler2D tex, vec2 baseUv, float t, float isActive,
      float scale, float rotDeg, vec2 pos, vec2 mirror,
      vec2 kaleidoCfg, float polKal, float polSplits,
      vec2 wallCfg, float wallFlip, float glitch, vec3 glitchCfg, float glow,
      int fxOrder[6]
    ) {
      if (isActive < 0.5) {
        return texture(tex, baseUv);
      }
      vec2 uv = baseUv;
      vec4 col = vec4(0.0);
      bool hasSampled = false;
      bool hasTrans = abs(scale - 1.0) > 0.002 || abs(rotDeg) > 0.1 || abs(pos.x) > 0.002 || abs(pos.y) > 0.002 || mirror.x > 0.5 || mirror.y > 0.5;
      float kalCount = kaleidoCfg.x;
      float kalAngleRad = kaleidoCfg.y * 0.0174532925;
      float wallX = wallCfg.x;
      float wallY = wallCfg.y;

      // Pass 1: Geometric UV transforms applied in reverse UI order so the top/earlier module
      // shapes the image before subsequent modules (e.g. Kaleido -> VideoWALL tiles each kaleido).
      for (int i = 5; i >= 0; i--) {
        int op = fxOrder[i];
        if (op == 0) {
          if (hasTrans) {
            vec2 p = (uv - 0.5 - pos * 0.5) / max(0.05, scale);
            if (abs(rotDeg) > 0.1) {
              p = _lfxRot2(-rotDeg * 0.0174532925) * p;
            }
            if (mirror.x > 0.5) p.x = abs(p.x);
            if (mirror.y > 0.5) p.y = abs(p.y);
            uv = p + 0.5;
          }
        } else if (op == 1) {
          if (kalCount >= 2.0) {
            vec2 kp = uv - 0.5;
            float a = atan(kp.y, kp.x) - kalAngleRad;
            float r = length(kp);
            float sec = 6.2831853 / floor(kalCount + 0.5);
            a = abs(mod(a, sec) - sec * 0.5) + kalAngleRad;
            uv = vec2(cos(a), sin(a)) * r + 0.5;
          }
        } else if (op == 2) {
          if (polKal > 0.002) {
            vec2 pp = uv - 0.5;
            float r = length(pp);
            float theta = atan(pp.y, pp.x);
            float sec = 6.2831853 / max(2.0, polSplits);
            float foldedTheta = abs(mod(theta, sec) - sec * 0.5);
            float radLoop = fract(r * (1.0 + polKal * 2.5));
            vec2 polUv = vec2(cos(foldedTheta), sin(foldedTheta)) * (radLoop * 0.7071) + 0.5;
            uv = mix(uv, polUv, polKal);
          }
        } else if (op == 3) {
          if (wallX >= 2.0 || wallY >= 2.0) {
            vec2 wuv = uv * max(vec2(1.0), floor(vec2(wallX, wallY) + 0.5));
            vec2 fuv = fract(wuv);
            if (wallFlip > 0.5) {
              vec2 tid = floor(wuv);
              if (mod(tid.x, 2.0) > 0.5) fuv.x = 1.0 - fuv.x;
              if (mod(tid.y, 2.0) > 0.5) fuv.y = 1.0 - fuv.y;
            }
            uv = fuv;
          }
        }
      }

      // Pass 2: Pixel sampling & post-effects (Glitch, Glow) applied in forward UI order.
      for (int i = 0; i < 6; i++) {
        int op = fxOrder[i];
        if (op == 4) {
          if (glitch > 0.005) {
            if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
              return vec4(0.0);
            }
            float gBlock = clamp(glitchCfg.x, 0.0, 1.0);
            float gRate = clamp(glitchCfg.y, 0.0, 1.0);
            float gCol = clamp(glitchCfg.z, 0.0, 1.0);
            // 1. Quantized time + sparse burst envelope
            float rateHz = mix(4.0, 28.0, gRate);
            float tStep = floor(t * rateHz);
            float burstSeed = _lfxHash21(vec2(tStep, 3.17));
            float burstGate = step(1.0 - mix(0.28, 0.92, glitch * (0.35 + 0.65 * gRate)), burstSeed);
            float env = glitch * (0.25 + 0.75 * burstGate);
            // 2. Multi-scale breakup (coarse blocks + fine scanline slices)
            vec2 blockGrid = vec2(mix(18.0, 4.0, gBlock), mix(14.0, 3.0, gBlock));
            vec2 blockId = floor(uv * blockGrid);
            float blockRnd = _lfxHash21(blockId + vec2(tStep * 0.37, 1.7));
            float blockHit = step(1.0 - min(0.85, env * (0.45 + 0.40 * gBlock)), blockRnd);
            float sliceScale = mix(96.0, 22.0, gBlock);
            float sliceId = floor(uv.y * sliceScale);
            float sliceRnd = _lfxHash21(vec2(sliceId, tStep + 11.3));
            float sliceHit = step(1.0 - min(0.90, env * (0.65 - 0.20 * gBlock)), sliceRnd);
            // 3. Shift + stretch (clamp vs fract digital freeze)
            float shiftAmt = ((_lfxHash21(vec2(sliceId, tStep + 7.13)) - 0.5) * 0.22 * sliceHit
                            + (_lfxHash21(blockId + vec2(tStep, 5.9)) - 0.5) * 0.26 * blockHit) * env;
            float freezeMask = blockHit * step(0.55, _lfxHash21(blockId + vec2(19.1, tStep)));
            vec2 gUv = vec2(
              mix(fract(uv.x + shiftAmt), clamp(uv.x + shiftAmt, 0.0, 1.0), freezeMask),
              clamp(uv.y + (_lfxHash21(blockId + vec2(23.4, tStep)) - 0.5) * 0.06 * blockHit * env, 0.0, 1.0)
            );
            // 4. Asymmetric RGB separation
            float rgbAmt = (0.004 + 0.032 * gCol) * env * (0.4 + 0.6 * max(blockHit, sliceHit));
            vec2 rOff = vec2(rgbAmt * (1.15 + 0.5 * burstGate), rgbAmt * 0.25 * blockHit);
            vec2 bOff = vec2(-rgbAmt * 0.85, -rgbAmt * 0.30 * sliceHit);
            col.r = texture(tex, clamp(gUv + rOff, 0.0, 1.0)).r;
            vec4 cMid = texture(tex, clamp(gUv, 0.0, 1.0));
            col.g = cMid.g;
            col.a = cMid.a;
            col.b = texture(tex, clamp(gUv + bOff, 0.0, 1.0)).b;
            // 5. Local color invert / posterize / luminance flash on big block hits
            if (blockHit > 0.5 && gCol > 0.05) {
              float fxPick = _lfxHash21(blockId + vec2(41.2, tStep));
              float fxStrength = clamp(env * gCol, 0.0, 1.0);
              if (fxPick > 0.72) {
                col.rgb = mix(col.rgb, 1.0 - col.rgb, fxStrength * 0.85);
              } else if (fxPick > 0.44) {
                float lv = mix(8.0, 3.0, fxStrength);
                col.rgb = mix(col.rgb, floor(col.rgb * lv + 0.5) / lv, fxStrength);
              } else if (fxPick < 0.20) {
                col.rgb += vec3(0.35, 0.42, 0.50) * fxStrength;
              }
            }
            uv = gUv;
            hasSampled = true;
          }
        } else if (op == 5) {
          if (glow > 0.005) {
            if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
              return vec4(0.0);
            }
            if (!hasSampled) {
              col = texture(tex, uv);
              hasSampled = true;
            }
            vec2 go = vec2(0.005 + glow * 0.012);
            vec3 g1 = texture(tex, clamp(uv + vec2( go.x,  go.y), 0.0, 1.0)).rgb;
            vec3 g2 = texture(tex, clamp(uv + vec2(-go.x,  go.y), 0.0, 1.0)).rgb;
            vec3 g3 = texture(tex, clamp(uv + vec2( go.x, -go.y), 0.0, 1.0)).rgb;
            vec3 g4 = texture(tex, clamp(uv + vec2(-go.x, -go.y), 0.0, 1.0)).rgb;
            vec3 gAvg = (g1 + g2 + g3 + g4) * 0.25;
            float gLuma = dot(gAvg, vec3(0.2126, 0.7152, 0.0722));
            float gMask = smoothstep(0.35, 0.90, gLuma);
            col.rgb += gAvg * gMask * glow * 1.4;
            float pk = max(col.r, max(col.g, col.b));
            col.rgb = col.rgb / (1.0 + pk * 0.35 * glow);
          }
        }
      }
      if (!hasSampled) {
        if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
          return vec4(0.0);
        }
        col = texture(tex, uv);
      }
      return col;
    }
  `;

  // Multi-layer composite shader (Deck A + Deck B + 10 blend/warp/mask modes)
  const COMPOSITE_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;
    uniform sampler2D u_texA;
    uniform sampler2D u_texB;
    uniform float u_hasA;
    uniform float u_hasB;
    uniform float u_opacityA;
    uniform float u_opacityB;
    uniform float u_mix;       // Crossfader / Blend strength 0..1
    uniform int   u_blendMode; // 0..9
    uniform float u_lumaKeyB;
    uniform float u_transparent;
    uniform float u_audioBass;
    uniform float u_audioHigh;
    uniform float u_time;

    uniform float u_fxA_active, u_fxA_scale, u_fxA_rotate, u_fxA_polKaleido, u_fxA_polSplits, u_fxA_wallFlip, u_fxA_glitch, u_fxA_glow;
    uniform vec2  u_fxA_pos, u_fxA_mirror, u_fxA_kaleidoCfg, u_fxA_wallCfg;
    uniform vec3  u_fxA_glitchCfg;
    uniform int   u_fxA_order[6];
    uniform float u_fxB_active, u_fxB_scale, u_fxB_rotate, u_fxB_polKaleido, u_fxB_polSplits, u_fxB_wallFlip, u_fxB_glitch, u_fxB_glow;
    uniform vec2  u_fxB_pos, u_fxB_mirror, u_fxB_kaleidoCfg, u_fxB_wallCfg;
    uniform vec3  u_fxB_glitchCfg;
    uniform int   u_fxB_order[6];

    ${LAYER_FX_GLSL}

    void main() {
      vec4 a = (u_hasA > 0.5) ? _sampleLayerFx(u_texA, v_uv, u_time, u_fxA_active, u_fxA_scale, u_fxA_rotate, u_fxA_pos, u_fxA_mirror, u_fxA_kaleidoCfg, u_fxA_polKaleido, u_fxA_polSplits, u_fxA_wallCfg, u_fxA_wallFlip, u_fxA_glitch, u_fxA_glitchCfg, u_fxA_glow, u_fxA_order) : vec4(0.0);
      vec4 b = (u_hasB > 0.5) ? _sampleLayerFx(u_texB, v_uv, u_time, u_fxB_active, u_fxB_scale, u_fxB_rotate, u_fxB_pos, u_fxB_mirror, u_fxB_kaleidoCfg, u_fxB_polKaleido, u_fxB_polSplits, u_fxB_wallCfg, u_fxB_wallFlip, u_fxB_glitch, u_fxB_glitchCfg, u_fxB_glow, u_fxB_order) : vec4(0.0);

      a.rgb *= u_opacityA;
      b.rgb *= u_opacityB;
      float bLuma = max(b.r, max(b.g, b.b));
      float bKey = (u_lumaKeyB > 0.5) ? smoothstep(0.03, 0.16, bLuma) : 1.0;
      float bEff = bKey * u_opacityB;

      vec3 col = a.rgb;
      float alpha = (u_transparent > 0.5) ? clamp(max(a.a * u_opacityA, max(a.r, max(a.g, a.b))), 0.0, 1.0) : 1.0;

      if (u_hasB > 0.5 && u_opacityB > 0.001) {
        if (u_hasA < 0.5) {
          col = b.rgb * bKey;
          alpha = (u_transparent > 0.5) ? clamp(bLuma * bKey, 0.0, 1.0) : 1.0;
        } else if (u_blendMode == 0) {
          // Crossfade A <-> B
          col = mix(a.rgb, b.rgb, u_mix);
          alpha = (u_transparent > 0.5) ? mix(alpha, clamp(bLuma * bKey, 0.0, 1.0), u_mix) : 1.0;
        } else if (u_blendMode == 1) {
          // Add Glow (LED)
          col = a.rgb + b.rgb * bKey * u_mix;
          alpha = (u_transparent > 0.5) ? clamp(max(alpha, bLuma * bKey * u_mix), 0.0, 1.0) : 1.0;
        } else if (u_blendMode == 2) {
          // Screen
          vec3 bs = b.rgb * bKey * u_mix;
          col = 1.0 - (1.0 - clamp(a.rgb, 0.0, 1.0)) * (1.0 - clamp(bs, 0.0, 1.0));
          alpha = (u_transparent > 0.5) ? clamp(max(alpha, bLuma * bKey * u_mix), 0.0, 1.0) : 1.0;
        } else if (u_blendMode == 3) {
          // Luma Key Overlay
          float k = smoothstep(0.04, 0.22, bLuma) * u_mix * u_opacityB;
          col = mix(a.rgb, b.rgb, k);
          alpha = (u_transparent > 0.5) ? clamp(max(alpha, k), 0.0, 1.0) : 1.0;
        } else if (u_blendMode == 4) {
          // Lighten
          col = max(a.rgb, b.rgb * bKey * u_mix);
        } else if (u_blendMode == 5) {
          // Multiply
          col = mix(a.rgb, a.rgb * b.rgb, u_mix);
        } else if (u_blendMode == 6) {
          // Difference
          col = mix(a.rgb, abs(a.rgb - b.rgb), u_mix);
        } else if (u_blendMode == 7) {
          // Exclusion
          col = mix(a.rgb, a.rgb + b.rgb - 2.0 * a.rgb * b.rgb, u_mix);
        } else if (u_blendMode == 8) {
          // TRUE COMPOSITE: Domain Warp (Shader B refracts & warps Shader A!)
          vec2 warpOff = (b.rg - vec2(0.5)) * (0.14 * u_mix * (1.0 + u_audioBass * 1.4));
          vec3 warpedA = _sampleLayerFx(u_texA, fract(v_uv + warpOff), u_time, u_fxA_active, u_fxA_scale, u_fxA_rotate, u_fxA_pos, u_fxA_mirror, u_fxA_kaleidoCfg, u_fxA_polKaleido, u_fxA_polSplits, u_fxA_wallCfg, u_fxA_wallFlip, u_fxA_glitch, u_fxA_glitchCfg, u_fxA_glow, u_fxA_order).rgb * u_opacityA;
          col = warpedA + b.rgb * bKey * (0.45 * u_mix);
        } else {
          // TRUE COMPOSITE: Mask Cutout (Shader B carves out Shader A!)
          float mask = smoothstep(0.05, 0.35, bLuma);
          col = a.rgb * mix(1.0, mask * 1.5, u_mix) + b.rgb * mask * 0.25 * u_mix;
          alpha = (u_transparent > 0.5) ? clamp(mask, 0.0, 1.0) : 1.0;
        }
      }

      // Soft-knee anti-whiteout
      float peak = max(col.r, max(col.g, col.b));
      if (peak > 0.85) {
        float over = peak - 0.85;
        col *= (0.85 + over * 0.15 / (0.15 + over)) / peak;
      }
      fragColor = vec4(clamp(col, 0.0, 1.0), alpha);
    }
  `;

  const MEDIA_PASSTHROUGH_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;
    uniform sampler2D u_mediaTex;
    uniform float u_blackCut;
    uniform float u_gain;
    uniform float u_hueShift;
    uniform float u_audioBass;
    uniform float u_mediaFlipY;
    uniform float u_vizIsViz;
    uniform float u_vizHidden;
    uniform float u_vizFxAlpha;
    uniform float u_vizFxScale;
    uniform vec2  u_vizFxOffset;
    uniform float u_vizFxFlash;
    uniform float u_vizFxGlitch;
    uniform float u_vizFxBlur;

    vec3 _vjHueRot(vec3 col, float shift) {
      if (abs(shift) < 0.001) return col;
      float a = shift * 6.2831853;
      float c = cos(a), s = sin(a);
      vec3 k = vec3(0.57735);
      return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
    }

    void main() {
      if (u_vizIsViz > 0.5 && (u_vizHidden > 0.5 || u_vizFxAlpha <= 0.005)) {
        fragColor = vec4(0.0);
        return;
      }
      vec2 p = v_uv - 0.5;
      p *= (1.0 - u_audioBass * 0.06);
      if (u_vizIsViz > 0.5) {
        p = (p - u_vizFxOffset) / max(0.05, u_vizFxScale);
      }
      vec2 uv = p + 0.5;
      if (u_mediaFlipY > 0.5) uv.y = 1.0 - uv.y;
      if (u_vizIsViz > 0.5 && u_vizFxGlitch > 0.01) {
        float sl = floor(uv.y * 28.0);
        float gt = step(0.62, fract(sin(sl * 127.1 + u_vizFxGlitch * 43.0) * 43758.5453));
        uv.x += (fract(sin(sl * 269.5 + u_vizFxGlitch * 91.0) * 19384.21) - 0.5) * 0.16 * u_vizFxGlitch * gt;
      }
      vec4 tex = texture(u_mediaTex, clamp(uv, 0.0, 1.0));
      if (u_vizIsViz > 0.5 && u_vizFxBlur > 0.005) {
        vec2 bo = vec2(0.012 * u_vizFxBlur);
        tex = (tex + texture(u_mediaTex, clamp(uv + vec2(bo.x, 0.0), 0.0, 1.0))
                   + texture(u_mediaTex, clamp(uv - vec2(bo.x, 0.0), 0.0, 1.0))
                   + texture(u_mediaTex, clamp(uv + vec2(0.0, bo.y), 0.0, 1.0))
                   + texture(u_mediaTex, clamp(uv - vec2(0.0, bo.y), 0.0, 1.0))) * 0.2;
      }
      vec3 c = max(tex.rgb - vec3(u_blackCut), vec3(0.0)) / max(1.0 - u_blackCut, 0.001);
      c = _vjHueRot(c, u_hueShift) * u_gain;
      if (u_vizIsViz > 0.5) {
        if (u_vizFxFlash > 0.005) c = c * (1.0 + u_vizFxFlash * 1.35) + vec3(u_vizFxFlash * 0.5);
        tex.a *= u_vizFxAlpha;
        c *= u_vizFxAlpha;
      }
      fragColor = vec4(clamp(c, 0.0, 1.0), tex.a);
    }
  `;

  // Ping-pong optical feedback trail pass
  const FEEDBACK_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;
    uniform sampler2D u_curTex;
    uniform sampler2D u_prevTex;
    uniform float u_feedback;
    uniform float u_fbZoom;
    uniform float u_fbRot;

    void main() {
      vec4 cur = texture(u_curTex, v_uv);
      if (u_feedback < 0.005) { fragColor = cur; return; }
      vec2 p = v_uv - 0.5;
      float c = cos(u_fbRot), s = sin(u_fbRot);
      p = mat2(c, -s, s, c) * p * (1.0 - u_fbZoom);
      vec2 prevUV = p + 0.5;
      vec4 prev = (prevUV.x >= 0.0 && prevUV.x <= 1.0 && prevUV.y >= 0.0 && prevUV.y <= 1.0)
        ? texture(u_prevTex, prevUV) : vec4(0.0);
      vec3 col = max(cur.rgb, prev.rgb * u_feedback);
      float a = max(cur.a, prev.a * u_feedback);
      fragColor = vec4(clamp(col, 0.0, 1.0), a);
    }
  `;

  // Final Master + Post-FX Rack + DJ Logo + Ultra-Flashy 52-Style Hyper Typography Compositor
  const MASTER_TEXT_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;

    uniform sampler2D u_bgTex;
    uniform sampler2D u_fxTex;
    uniform sampler2D u_textTex; // Canvas2D alpha mask (RGBA white on transparent)
    uniform sampler2D u_logoTex; // DJ Logo / Flyer RGBA texture
    uniform sampler2D u_overlayTex; // Topmost External Source / Audio Viz Overlay
    uniform float u_overlayEnabled;
    uniform float u_overlayOpacity;
    uniform float u_overlayIsViz;
    uniform float u_overlayIsText;
    uniform float u_overlayFlipY;
    uniform float u_vizFxAlpha;
    uniform float u_vizFxScale;
    uniform vec2  u_vizFxOffset;
    uniform float u_vizFxFlash;
    uniform float u_vizFxGlitch;
    uniform float u_vizFxBlur;
    uniform float u_tonemap;
    uniform vec2  u_resolution;
    uniform float u_time;
    uniform float u_useFx;
    uniform float u_fxMix;
    uniform float u_transparent;
    uniform float u_audioBass;
    uniform float u_audioHigh;

    // Master Post-FX Rack & Color Calibration
    uniform float u_kaleido;
    uniform float u_mirrorX;
    uniform float u_mirrorY;
    uniform float u_pixelate;
    uniform float u_scanlines;
    uniform float u_vignette;
    uniform float u_brightness;
    uniform float u_contrast;
    uniform float u_saturation;
    uniform float u_masterHue;
    uniform float u_mfxScopeKaleido;
    uniform float u_mfxScopePixelate;
    uniform float u_mfxScopeScanlines;
    uniform float u_mfxScopeVignette;

    // Per-Layer Lightweight FX for FL (FX) and OVL (OVERLAY)
    uniform float u_fxFL_active, u_fxFL_scale, u_fxFL_rotate, u_fxFL_polKaleido, u_fxFL_polSplits, u_fxFL_wallFlip, u_fxFL_glitch, u_fxFL_glow;
    uniform vec2  u_fxFL_pos, u_fxFL_mirror, u_fxFL_kaleidoCfg, u_fxFL_wallCfg;
    uniform vec3  u_fxFL_glitchCfg;
    uniform int   u_fxFL_order[6];
    uniform float u_fxOVL_active, u_fxOVL_scale, u_fxOVL_rotate, u_fxOVL_polKaleido, u_fxOVL_polSplits, u_fxOVL_wallFlip, u_fxOVL_glitch, u_fxOVL_glow;
    uniform vec2  u_fxOVL_pos, u_fxOVL_mirror, u_fxOVL_kaleidoCfg, u_fxOVL_wallCfg;
    uniform vec3  u_fxOVL_glitchCfg;
    uniform int   u_fxOVL_order[6];
    ${LAYER_FX_GLSL}

    // DJ Logo Overlay Layer (Layer L)
    uniform float u_logoEnabled;
    uniform float u_logoOpacity;
    uniform float u_logoScale;
    uniform float u_logoX;
    uniform float u_logoY;
    uniform int   u_logoMotion; // 0: Static, 1: Beat Pump, 2: 3D Coin Spin, 3: Float Sway, 4: Neon Pulse
    uniform float u_logoGlow;
    uniform float u_logoAdd;
    uniform int   u_logoFit;    // 0: FIT (Contain), 1: FILL (Cover), 2: FIT W, 3: FIT H, 4: FREE
    uniform vec2  u_logoSize;   // Natural image width, height in px
    uniform int   u_logoKeyMode;      // 0: NONE, 1: BLACK, 2: WHITE, 3: GREEN, 4: COLOR
    uniform vec3  u_logoKeyColor;     // Target chroma key color (RGB 0..1)
    uniform float u_logoKeyThreshold; // 0.0..1.0
    uniform float u_logoKeySoftness;  // 0.01..0.50
    uniform float u_logoFxAlpha;
    uniform float u_logoFxScale;
    uniform vec2  u_logoFxOffset;
    uniform float u_logoFxFlash;
    uniform float u_logoFxGlitch;
    uniform float u_logoFxBlur;

    // Performance Triggers
    uniform float u_blackout;
    uniform float u_flash;
    uniform float u_strobe;
    uniform float u_invert;
    uniform float u_masterGlitch;
    uniform float u_masterChroma;

    // Typography Engine Uniforms
    uniform float u_textEnabled;
    uniform float u_textOpacity;
    uniform int   u_textStyle;   // 0..51
    uniform int   u_textMotion;  // 0..11
    uniform vec3  u_textMain;
    uniform vec3  u_textAccent;
    uniform float u_textExtrude;
    uniform float u_textGodRays;
    uniform float u_textChroma;
    uniform float u_textBloom;
    uniform float u_textGlitch;
    uniform float u_textTiltX;
    uniform float u_textTiltY;
    uniform float u_textSpeed;
    uniform float u_textAmp;
    uniform float u_textOutline;
    uniform float u_textAudio;
    uniform float u_textFxAlpha;
    uniform float u_textFxScale;
    uniform vec2  u_textFxOffset;
    uniform float u_textFxFlash;
    uniform float u_textFxGlitch;
    uniform float u_textFxBlur;
    uniform float u_commonGlitch;

    mat2 rot2(float a) {
      float c = cos(a), s = sin(a);
      return mat2(c, -s, s, c);
    }
    vec3 cosPal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
      return a + b * cos(6.28318 * (c * t + d));
    }
    vec3 acesTone(vec3 x) {
      return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
    }
    float hash21(vec2 p) {
      p = fract(p * vec2(123.34, 456.21));
      p += dot(p, p + 45.32);
      return fract(p.x * p.y);
    }
    float noise2D(vec2 p) {
      vec2 i = floor(p), f = fract(p);
      vec2 u = f * f * (3.0 - 2.0 * f);
      return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
                 mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
    }
    float fbm(vec2 p) {
      float v = 0.0, a = 0.5;
      mat2 r = mat2(0.8, 0.6, -0.6, 0.8);
      for (int i = 0; i < 4; i++) { v += a * noise2D(p); p = r * p * 2.03; a *= 0.5; }
      return v;
    }
    float ridged(vec2 p) {
      float v = 0.0, a = 0.55;
      mat2 r = mat2(0.8, 0.6, -0.6, 0.8);
      for (int i = 0; i < 4; i++) {
        float n = 1.0 - abs(noise2D(p) * 2.0 - 1.0);
        v += a * n * n; p = r * p * 2.15; a *= 0.5;
      }
      return v;
    }

    float sampleText(vec2 uv) {
      if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) return 0.0;
      return texture(u_textTex, vec2(uv.x, 1.0 - uv.y)).a;
    }

    // Fast GPU edge + soft glow approximation from text alpha texture (normalized to 720p height)
    void sampleTextMetrics(vec2 uv, out float aa, out float glow, out float edge, out vec2 grad) {
      float resScale = max(1.0, u_resolution.y) / 720.0;
      vec2 px = resScale / max(u_resolution, vec2(1.0));
      aa = sampleText(uv);
      float r1 = 3.0, r2 = 10.0;
      float sL = sampleText(uv - vec2(px.x * r1, 0.0));
      float sR = sampleText(uv + vec2(px.x * r1, 0.0));
      float sD = sampleText(uv - vec2(0.0, px.y * r1));
      float sU = sampleText(uv + vec2(0.0, px.y * r1));
      float sDL = sampleText(uv + vec2(-px.x * r1, -px.y * r1));
      float sDR = sampleText(uv + vec2( px.x * r1, -px.y * r1));
      float sUL = sampleText(uv + vec2(-px.x * r1,  px.y * r1));
      float sUR = sampleText(uv + vec2( px.x * r1,  px.y * r1));
      grad = normalize(vec2((sL - sR) + 0.5 * (sDL + sUL - sDR - sUR), (sD - sU) + 0.5 * (sDL + sDR - sUL - sUR)) + vec2(1e-5));
      float ring1 = (sL + sR + sD + sU) * 0.16 + (sDL + sDR + sUL + sUR) * 0.09;
      float ring2 = (
        sampleText(uv + vec2( px.x * r2,  px.y * r2)) +
        sampleText(uv + vec2(-px.x * r2,  px.y * r2)) +
        sampleText(uv + vec2( px.x * r2, -px.y * r2)) +
        sampleText(uv + vec2(-px.x * r2, -px.y * r2))
      ) * 0.25;
      float ring3 = (
        sampleText(uv + vec2( px.x * 22.0, 0.0)) +
        sampleText(uv + vec2(-px.x * 22.0, 0.0)) +
        sampleText(uv + vec2(0.0,  px.y * 22.0)) +
        sampleText(uv + vec2(0.0, -px.y * 22.0))
      ) * 0.25;
      edge = smoothstep(0.03, 0.72, abs(ring1 - aa) * 2.4 + max(0.0, ring1 - aa) * 1.35);
      glow = clamp(ring1 * 0.55 + ring2 * 0.45 + ring3 * 0.35, 0.0, 1.0);
    }

    vec2 warpTextUV(vec2 uv, float t, float bass, float high) {
      vec2 p = (uv - u_textFxOffset) - 0.5;
      if (u_textMotion < 0) {
        return (p / max(0.05, u_textFxScale)) + 0.5;
      }
      float amp = u_textAmp;
      float tx = u_textTiltX, ty = u_textTiltY;
      if (u_textMotion == 1) { tx += sin(t * 1.4) * 0.45 * amp; ty += cos(t * 1.1) * 0.30 * amp; }
      float persp = 1.0 + p.x * tx * 0.85 + p.y * ty * 0.85;
      p /= max(0.35, persp);
      float zoom = 1.0 - bass * 0.16 * u_textAudio;

      if (u_textMotion == 0) { zoom -= sin(t * 6.28318) * 0.035 * amp; }
      else if (u_textMotion == 2) { float cyc = fract(t * 0.45); zoom *= mix(1.55, 0.88, smoothstep(0.0, 0.25, cyc)); }
      else if (u_textMotion == 3) { p.x += sin(p.y * 12.0 + t * 4.5) * 0.035 * amp; p.y += cos(p.x * 10.0 - t * 3.8) * 0.03 * amp; }
      else if (u_textMotion == 4) {
        float sl = floor((p.y + 0.5) * 28.0);
        float tr = step(0.68 - amp * 0.25 - high * 0.2, hash21(vec2(sl, floor(t * 15.0))));
        p.x += (hash21(vec2(sl, floor(t * 21.0) + 5.1)) - 0.5) * 0.12 * amp * tr;
      }
      else if (u_textMotion == 6) {
        float slam = pow(1.0 - fract(t * 0.8), 4.0);
        zoom *= (1.0 - slam * 0.28 * amp);
        p += (vec2(hash21(vec2(floor(t * 40.0), 1.0)), hash21(vec2(floor(t * 40.0), 2.0))) - 0.5) * slam * 0.04 * amp;
      }
      else if (u_textMotion == 7) { p = rot2(sin(t * 2.2) * 0.18 * amp) * p; }
      else if (u_textMotion == 8) { p.x = fract(p.x + 0.5 + t * 0.45 * amp) - 0.5; p.y += p.x * 0.15 * amp; }
      else if (u_textMotion == 9) { zoom *= mix(2.2, 0.55, fract(t * 0.35 * max(0.2, amp))); }
      else if (u_textMotion == 10) {
        float shk = (0.35 + bass * 1.6 * u_textAudio + high * 0.6) * amp;
        p += vec2(sin(t * 53.0), cos(t * 47.0)) * 0.018 * shk;
      }
      else if (u_textMotion == 11) {
        p = rot2(sin(t * 1.8) * 0.55 * amp * (1.0 - smoothstep(0.0, 0.65, length(p)))) * p;
      }

      if (u_textGlitch > 0.01 || u_textFxGlitch > 0.01) {
        float gAmt = clamp(u_textGlitch + u_textFxGlitch, 0.0, 1.5);
        float sl = floor((p.y + 0.5) * 36.0);
        float gT = step(1.0 - min(0.95, gAmt * 0.55), hash21(vec2(sl, floor(t * 16.0))));
        p.x += (hash21(vec2(sl, floor(t * 24.0) + 11.7)) - 0.5) * 0.14 * gAmt * gT;
      }
      return (p / max(0.05, u_textFxScale)) * zoom + 0.5;
    }

    vec3 computeStyleColor(int st, vec2 uv, vec2 aspectUV, vec2 centerUV, float t, float aa, float edge, vec2 grad, float bass) {
      vec3 N = normalize(vec3(grad * 0.75, 0.7));
      vec3 L = normalize(vec3(cos(t * 1.1) * 0.7, 0.65, 0.75));
      float spec = pow(max(dot(N, normalize(L + vec3(0.0, 0.0, 1.0))), 0.0), 32.0);
      float fres = pow(1.0 - max(N.z, 0.0), 2.2);
      vec3 M = u_textMain, A = u_textAccent;

      if (st == 0) return M;
      if (st == 1) return mix(M, vec3(1.0), 0.55 + 0.35 * edge) * (1.2 + 0.1 * sin(t * 24.0));
      if (st == 2) return mix(vec3(0.18, 0.24, 0.36), vec3(0.96, 0.98, 1.0), smoothstep(-0.3, 0.5, N.y + 0.15 * sin(t + aspectUV.x * 4.0))) * mix(vec3(0.85), M, 0.45) + vec3(1.0) * spec * 1.3;
      if (st == 3) {
        float w = fbm(aspectUV * 18.0);
        float sh = 0.8 + 0.35 * sin(aspectUV.x * 9.0 - t * 2.5 + w * 4.5);
        return mix(vec3(0.55, 0.34, 0.05), vec3(1.0, 0.90, 0.42), 0.45 + 0.55 * w) * sh + vec3(1.0, 0.96, 0.78) * spec * 1.4;
      }
      if (st == 4) {
        float gr = fbm(aspectUV * vec2(75.0, 18.0));
        return mix(A * 0.4, M, smoothstep(0.15, 0.75, gr));
      }
      if (st == 5) {
        float dust = step(0.86, hash21(floor(aspectUV * 240.0))) * fbm(aspectUV * 8.0);
        return mix(vec3(0.45, 0.02, 0.02), vec3(0.95, 0.12, 0.06), 0.5 + 0.5 * N.y) + vec3(1.0, 0.85, 0.35) * dust * 2.2 + vec3(1.0) * spec;
      }
      if (st == 6) return mix(vec3(0.95, 0.91, 0.83), M, 0.25) * (0.85 + 0.15 * fbm(aspectUV * vec2(90.0, 20.0)));
      if (st == 7) {
        float cr = pow(ridged(aspectUV * 10.0), 4.5);
        return mix(vec3(0.06, 0.07, 0.09), vec3(1.0, 0.84, 0.28) * 1.5, cr) + vec3(1.0, 0.8, 0.25) * edge;
      }
      if (st == 8) return mix(vec3(1.0, 0.45, 0.72), vec3(1.0, 0.9, 0.95), uv.y) + vec3(1.0) * pow(noise2D(aspectUV * 28.0 - vec2(t, -t)), 5.0) * 2.2;
      if (st == 9) return mix(vec3(0.08, 0.24, 0.55), vec3(0.92, 0.22, 0.14), smoothstep(0.3, 0.7, uv.y)) * (0.85 + 0.15 * noise2D(aspectUV * vec2(12.0, 120.0)));
      if (st == 10) return vec3(1.0, 0.15, 0.65) * 0.5 + vec3(0.0, 0.95, 1.0) * 0.7 + vec3(1.0) * (0.3 * sin(uv.y * 200.0 + t * 24.0));
      if (st == 11) return cosPal(aspectUV.x * 2.0 + aspectUV.y * 1.5 - t * 0.9, vec3(0.55), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67)) * (0.7 + 0.3 * sin(uv.y * 200.0 - t * 14.0));
      if (st == 12) return mix(M * 0.25, vec3(1.0) * 1.5 + A, edge) * (0.8 + 0.4 * sin(aspectUV.x * 16.0 - t * 8.0));
      if (st == 13) {
        vec2 c = floor(aspectUV * vec2(44.0, 22.0));
        float rn = pow(1.0 - fract(c.y * 0.09 + t * (1.2 + hash21(vec2(c.x, 3.0)) * 2.5)), 2.4);
        return mix(vec3(0.0, 0.65, 0.22), vec3(0.85, 1.0, 0.92), rn) * (0.35 + 1.4 * rn);
      }
      if (st == 14) {
        float resScale = max(1.0, u_resolution.y) / 720.0;
        float dm = smoothstep(0.46, 0.15, length(fract(uv * (u_resolution / max(1.0, resScale)) / 7.0) - 0.5));
        return mix(M, A, 0.5 + 0.5 * sin(aspectUV.x * 8.0 - t * 4.0)) * dm * 1.55;
      }
      if (st == 15) {
        float arc = pow(ridged(aspectUV * 12.0 + vec2(t * 2.0, -t * 1.4)), 2.8);
        return mix(vec3(0.2, 0.45, 1.0), vec3(0.92, 0.98, 1.0), clamp(arc * 1.6, 0.0, 1.0)) * 1.35;
      }
      if (st == 16) return mix(M, vec3(0.5, 1.0, 0.8), 0.4) * (0.65 + 0.35 * cos(uv.y * 720.0 * 1.6));
      if (st == 17) {
        float s = (uv.y - 0.48) * 5.0;
        vec3 sky = mix(vec3(1.0, 0.25, 0.68), vec3(0.05, 0.15, 0.65), clamp(s, 0.0, 1.0));
        vec3 gnd = mix(vec3(1.0, 0.92, 0.38), vec3(0.14, 0.02, 0.32), clamp(-s, 0.0, 1.0));
        return mix(gnd, sky, smoothstep(-0.04, 0.04, s)) + vec3(1.0) * exp(-abs(s) * 12.0);
      }
      if (st == 18) {
        vec2 g = abs(fract(aspectUV * 26.0 + vec2(0.0, t * 0.45)) - 0.5);
        float w = 1.0 - smoothstep(0.015, 0.048, min(g.x, g.y));
        vec3 baseGrad = mix(M, A, clamp(uv.y * 0.85 + 0.08, 0.0, 1.0));
        vec3 cellCol = baseGrad * 0.72 + vec3(0.02, 0.06, 0.03);
        return mix(cellCol, mix(M, vec3(0.92, 1.0, 0.78), 0.35), w * 0.78) + A * edge * 0.35;
      }
      if (st == 19) return mix(M, vec3(1.0), 0.65 + 0.35 * pow(0.5 + 0.5 * sin(t * 20.0), 4.0)) * 1.6;
      if (st == 20) {
        float h = ridged(aspectUV * 12.0 + vec2(0.0, -t * 3.0));
        return mix(vec3(0.8, 0.08, 0.01), vec3(1.0, 0.96, 0.48), clamp(h * 1.35, 0.0, 1.0)) * 1.35;
      }
      if (st == 21) return mix(vec3(0.04, 0.25, 1.0), vec3(0.6, 0.98, 1.0), fbm(aspectUV * 12.0 + vec2(0.0, -t * 3.0))) * 1.35;
      if (st == 22) return mix(vec3(0.25, 0.72, 1.0), vec3(0.95, 0.99, 1.0), ridged(aspectUV * 14.0)) + vec3(1.0) * spec * 1.5;
      if (st == 23) {
        float c1 = sin(aspectUV.x * 14.0 + t * 2.0 + sin(aspectUV.y * 16.0 - t * 1.5));
        float ca = pow(clamp(1.0 - abs(c1) * 0.85, 0.0, 1.0), 4.0);
        return mix(vec3(0.02, 0.34, 0.72), vec3(0.35, 0.98, 1.0), 0.4 + 0.6 * ca) + vec3(1.0) * ca;
      }
      if (st == 24) {
        float nb = fbm(aspectUV * 7.0 + vec2(t * 0.2, -t * 0.15));
        float star = step(0.955, hash21(floor(aspectUV * 140.0))) * (0.5 + 0.5 * sin(t * 7.0 + aspectUV.x * 80.0)) * 2.0;
        return cosPal(nb * 1.8 + t * 0.1, vec3(0.32, 0.18, 0.5), vec3(0.4, 0.3, 0.45), vec3(1.0), vec3(0.1, 0.35, 0.68)) * 1.3 + vec3(star);
      }
      if (st == 25) return cosPal(uv.y * 1.5 + fbm(vec2(aspectUV.x * 5.0 + t * 0.4, uv.y)) * 0.8, vec3(0.22, 0.55, 0.5), vec3(0.35, 0.45, 0.45), vec3(1.0, 1.0, 0.8), vec3(0.15, 0.0, 0.45)) * 1.3;
      if (st == 26) {
        float b = pow(ridged(aspectUV * vec2(14.0, 6.0) + vec2(0.0, t * 5.0)), 4.5);
        return mix(vec3(0.35, 0.6, 1.0), vec3(1.0), clamp(b * 2.4, 0.0, 1.0)) * 1.4;
      }
      if (st == 27) return mix(vec3(0.02, 0.22, 0.18), vec3(0.2, 1.0, 0.58), pow(ridged(aspectUV * 14.0 + t * 0.6), 2.2)) * 1.3;
      if (st == 28) return mix(vec3(1.0, 0.32, 0.62), vec3(1.0, 0.88, 0.94), fbm(aspectUV * 9.0 + vec2(-t * 1.4, t * 0.6))) + vec3(1.0) * pow(noise2D(aspectUV * 34.0 - t * 2.5), 6.0) * 3.0;
      if (st == 29) return vec3(0.03, 0.02, 0.05) + vec3(1.0, 0.55, 0.1) * fres * 1.6 + vec3(1.0, 0.9, 0.5) * edge * 1.8;
      if (st == 30) {
        float w = fbm(aspectUV * 9.0 + t * 0.6);
        return mix(vec3(0.82, 0.88, 0.96), cosPal(w + fres + t * 0.3, vec3(0.65), vec3(0.35), vec3(1.0), vec3(0.0, 0.33, 0.67)), 0.55) + vec3(1.0) * spec * 1.5;
      }
      if (st == 31) return mix(vec3(0.88, 0.96, 1.0), cosPal(ridged(aspectUV * 16.0) * 2.2 + t * 0.5, vec3(0.65), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67)), 0.65) + vec3(1.0) * spec * 1.8;
      if (st == 32) return mix(vec3(0.3, 0.33, 0.38), vec3(0.8, 0.84, 0.9), 0.45 + noise2D(aspectUV * vec2(10.0, 220.0)) * 0.35 + spec * 0.6);
      if (st == 33) return cosPal(fbm(aspectUV * 6.0 + t * 0.25) * 1.5 + fres, vec3(0.82), vec3(0.18), vec3(1.0), vec3(0.05, 0.38, 0.72)) + vec3(1.0) * spec * 0.7;
      if (st == 34) return mix(vec3(0.15, 0.17, 0.22), vec3(0.75, 0.8, 0.86), 0.5 + 0.5 * sin(aspectUV.x * 24.0 + aspectUV.y * 12.0 + fbm(aspectUV * 9.0) * 12.0));
      if (st == 35) return vec3(0.04, 0.03, 0.08) + vec3(0.65, 0.4, 1.0) * fres * 1.2 + vec3(1.0) * spec * 1.8 + A * edge;
      if (st == 36) return mix(vec3(0.55, 0.24, 0.22), vec3(1.0, 0.76, 0.68), 0.5 + 0.5 * N.y) + vec3(1.0, 0.92, 0.88) * spec * 1.2;
      if (st == 37) return mix(vec3(0.02, 0.35, 0.22), vec3(0.3, 0.98, 0.68), 0.45 + 0.55 * fbm(aspectUV * 10.0)) + vec3(0.9, 1.0, 0.95) * spec;
      if (st == 38) return mix(vec3(0.85, 0.45, 0.22), vec3(0.18, 0.76, 0.64), smoothstep(0.4, 0.72, fbm(aspectUV * 10.0))) + vec3(1.0, 0.8, 0.6) * spec * 0.7;
      if (st == 39) return mix(M, A, uv.y) * (0.7 + 0.35 * N.z) + vec3(1.0) * smoothstep(0.75, 0.95, spec) * 1.3;
      if (st == 40) {
        float dDot = smoothstep(0.36, 0.22, length(fract(rot2(0.785) * aspectUV * 48.0) - 0.5));
        return mix(M, A, dDot * uv.y);
      }
      if (st == 41) {
        float m = fbm(aspectUV * 6.0 + fbm(aspectUV * 12.0 + t * 0.2) * 1.6);
        return mix(vec3(0.95, 0.92, 0.98), vec3(0.05, 0.92, 0.96), pow(1.0 - abs(sin(aspectUV.x * 10.0 + m * 8.0)), 5.0)) + vec3(1.0, 0.3, 0.75) * smoothstep(0.55, 0.9, m) * 0.45;
      }
      if (st == 42) return mix(vec3(1.0, 0.9, 0.05), vec3(1.0, 0.1, 0.45), smoothstep(0.32, 0.22, length(fract(aspectUV * 40.0) - 0.5)) * uv.y);
      if (st == 43) {
        vec2 q = aspectUV * 4.5 + vec2(fbm(aspectUV * 5.0 + t * 0.6), fbm(aspectUV * 5.0 - t * 0.5)) * 1.5;
        return cosPal(fbm(q) * 2.6 - t * 0.5, vec3(0.55), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67)) * 1.3;
      }
      if (st == 44) return cosPal(fbm(aspectUV * 9.0 + t * 0.5) * 0.85, vec3(0.45, 0.25, 0.45), vec3(0.55, 0.48, 0.45), vec3(0.95, 0.85, 0.75), vec3(0.55, 0.72, 0.88)) * 1.35;
      if (st == 45) return mix(M, A, smoothstep(-0.15, 0.15, sin((aspectUV.x * 24.0 + aspectUV.y * 16.0 - t * 6.5) * 2.0)));
      if (st == 46) return mix(vec3(1.0), cosPal(uv.x - t * 0.6, vec3(0.6), vec3(0.4), vec3(1.0), vec3(0.0, 0.33, 0.67)), 0.5) * 1.25;
      if (st == 47) return mix(M, vec3(1.0), 0.45) + A * pow(max(0.0, sin(length(centerUV) * 28.0 - t * 10.0)), 5.0);
      if (st == 48) return mix(M, A, floor(uv.y * 8.0) / 8.0);
      if (st == 49) return mix(vec3(0.55, 0.75, 1.0), vec3(1.0), pow(ridged(aspectUV * 14.0), 3.0)) * 1.25;
      if (st == 50) return mix(cosPal(aspectUV.x - t * 0.8, vec3(0.65), vec3(0.35), vec3(1.0), vec3(0.0, 0.33, 0.67)), vec3(1.0), 0.45 + 0.4 * spec) * (1.3 + bass * 0.6);
      return mix(vec3(1.0), cosPal(length(centerUV) * 2.2 - t * 1.0, vec3(0.6), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67)), 0.55) * (1.4 + bass * 0.7);
    }

    vec3 masterHueRot(vec3 col, float shift) {
      if (abs(shift) < 0.001) return col;
      float a = shift * 6.2831853;
      float c = cos(a), s = sin(a);
      vec3 k = vec3(0.57735);
      return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
    }

    void main() {
      vec2 rawUV = v_uv;
      vec2 stageUV = rawUV;
      if (u_mfxScopeKaleido >= 0.5 && u_kaleido >= 2.0) {
        vec2 kp = stageUV - 0.5;
        float a = atan(kp.y, kp.x) + u_time * 0.12;
        float r = length(kp);
        float sec = 6.2831853 / floor(u_kaleido + 0.5);
        a = abs(mod(a, sec) - sec * 0.5);
        stageUV = clamp(vec2(cos(a), sin(a)) * r + 0.5, 0.0, 1.0);
      }
      if (u_mfxScopePixelate >= 0.5 && u_pixelate > 0.01) {
        float blocks = mix(240.0, 18.0, u_pixelate);
        vec2 bRes = vec2(blocks, blocks * (u_resolution.y / max(1.0, u_resolution.x)));
        stageUV = (floor(stageUV * bRes) + 0.5) / bRes;
      }

      // Master Symmetry / Mirror / Kaleidoscope / Pixelate on visual stage
      vec2 bgUV = stageUV;
      if (u_mirrorX > 0.5) bgUV.x = abs(bgUV.x - 0.5) + 0.5;
      if (u_mirrorY > 0.5) bgUV.y = abs(bgUV.y - 0.5) + 0.5;
      if (u_mfxScopeKaleido < 0.5 && u_kaleido >= 2.0) {
        vec2 kp = bgUV - 0.5;
        float a = atan(kp.y, kp.x) + u_time * 0.12;
        float r = length(kp);
        float sec = 6.2831853 / floor(u_kaleido + 0.5);
        a = abs(mod(a, sec) - sec * 0.5);
        bgUV = clamp(vec2(cos(a), sin(a)) * r + 0.5, 0.0, 1.0);
      }
      if (u_mfxScopePixelate < 0.5 && u_pixelate > 0.01) {
        float blocks = mix(240.0, 18.0, u_pixelate);
        vec2 bRes = vec2(blocks, blocks * (u_resolution.y / max(1.0, u_resolution.x)));
        bgUV = (floor(bgUV * bRes) + 0.5) / bRes;
      }
      vec2 uv = stageUV;
      float mBurstHit = 0.0;
      float mBlockHit = 0.0;
      if (u_masterGlitch > 0.01) {
        float mStep = floor(u_time * 18.0);
        float mBurst = step(0.45, hash21(vec2(mStep, 2.71)));
        mBurstHit = u_masterGlitch * (0.35 + 0.65 * mBurst);
        vec2 mBlk = floor(bgUV * vec2(8.0, 6.0));
        mBlockHit = step(1.0 - min(0.80, mBurstHit * 0.65), hash21(mBlk + vec2(mStep * 0.5, 4.1)));
        float sl = floor(bgUV.y * 56.0);
        float tr = step(0.55, hash21(vec2(sl, mStep)));
        float xSh = ((hash21(vec2(sl, mStep + 7.3)) - 0.5) * 0.16 * tr + (hash21(mBlk + vec2(mStep, 9.1)) - 0.5) * 0.22 * mBlockHit) * mBurstHit;
        float frz = mBlockHit * step(0.5, hash21(mBlk + vec2(13.7, mStep)));
        bgUV.x = mix(fract(bgUV.x + xSh), clamp(bgUV.x + xSh, 0.0, 1.0), frz);
      }

      vec4 bg = texture(u_bgTex, bgUV);
      if (u_useFx > 0.5 && u_fxMix > 0.001) {
        vec4 fx = _sampleLayerFx(u_fxTex, bgUV, u_time, u_fxFL_active, u_fxFL_scale, u_fxFL_rotate, u_fxFL_pos, u_fxFL_mirror, u_fxFL_kaleidoCfg, u_fxFL_polKaleido, u_fxFL_polSplits, u_fxFL_wallCfg, u_fxFL_wallFlip, u_fxFL_glitch, u_fxFL_glitchCfg, u_fxFL_glow, u_fxFL_order);
        bg = mix(bg, fx, u_fxMix);
      }

      if (u_masterGlitch > 0.01) {
        float mgChr = 0.018 * mBurstHit;
        bg.r = texture(u_bgTex, clamp(bgUV + vec2(mgChr, 0.0), 0.0, 1.0)).r;
        bg.b = texture(u_bgTex, clamp(bgUV - vec2(mgChr * 0.8, 0.004 * mBlockHit), 0.0, 1.0)).b;
        if (mBlockHit > 0.5) {
          float mp = hash21(floor(bgUV * vec2(8.0, 6.0)) + vec2(31.0, floor(u_time * 18.0)));
          if (mp > 0.68) bg.rgb = mix(bg.rgb, 1.0 - bg.rgb, 0.75 * mBurstHit);
          else if (mp < 0.25) bg.rgb += vec3(0.28, 0.35, 0.42) * mBurstHit;
        }
      }

      if (u_masterChroma > 0.005) {
        float off = 0.014 * u_masterChroma;
        bg.r = texture(u_bgTex, clamp(bgUV + vec2(off, 0.0), 0.0, 1.0)).r;
        bg.b = texture(u_bgTex, clamp(bgUV - vec2(off, 0.0), 0.0, 1.0)).b;
      }

      vec3 col = bg.rgb;
      float alpha = (u_transparent > 0.5) ? bg.a : 1.0;

      // BG-scoped Master Post-FX (before Logo / Text compositing)
      if (u_mfxScopeScanlines < 0.5 && u_scanlines > 0.01) {
        float scBg = 1.0 - u_scanlines * (0.45 * (0.5 + 0.5 * sin(uv.y * u_resolution.y * 1.4)));
        col *= scBg;
      }
      if (u_mfxScopeVignette < 0.5 && u_vignette > 0.01) {
        float vdBg = length((uv - 0.5) * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0));
        col *= smoothstep(1.25, 0.45, vdBg * (0.65 + u_vignette * 0.95));
      }

      // Render DJ Logo Overlay Layer (Layer L)
      if (u_logoEnabled > 0.5 && u_logoOpacity * u_logoFxAlpha > 0.005) {
        float asp = u_resolution.x / max(1.0, u_resolution.y);
        vec2 lp = (uv - u_logoFxOffset - vec2(0.5 + u_logoX * 0.45, 0.5 + u_logoY * 0.45));
        lp.x *= asp;
        if (u_logoMotion == 3) {
          lp.y += sin(u_time * 2.1) * 0.028;
          lp = rot2(sin(u_time * 1.4) * 0.14) * lp;
        }
        float logoW = max(1.0, u_logoSize.x);
        float logoH = max(1.0, u_logoSize.y);
        float logoAsp = logoW / logoH;
        float boxH = 1.0;
        if (u_logoFit == 0) {
          boxH = min(1.0, asp / logoAsp);
        } else if (u_logoFit == 1) {
          boxH = max(1.0, asp / logoAsp);
        } else if (u_logoFit == 2) {
          boxH = asp / logoAsp;
        } else if (u_logoFit == 3) {
          boxH = 1.0;
        } else {
          boxH = logoH / max(1.0, u_resolution.y);
        }
        float sc = max(0.05, u_logoScale * u_logoFxScale);
        if (u_logoMotion == 1 || u_logoMotion == 4) sc *= (1.0 + u_audioBass * 0.24);
        float boxW = boxH * logoAsp * sc;
        boxH *= sc;
        if (u_logoMotion == 2) {
          float spin = cos(u_time * 1.6);
          lp.x /= max(0.06, abs(spin)) * sign(spin == 0.0 ? 1.0 : spin);
        }
        vec2 luv = vec2(lp.x / max(0.001, boxW) + 0.5, 0.5 - lp.y / max(0.001, boxH));
        if (u_logoFxGlitch > 0.01) {
          float sl = floor(uv.y * 28.0);
          float gT = step(1.0 - min(0.95, u_logoFxGlitch * 0.65), hash21(vec2(sl, floor(u_time * 18.0))));
          luv.x += (hash21(vec2(sl, floor(u_time * 26.0) + 7.3)) - 0.5) * 0.16 * u_logoFxGlitch * gT;
        }
        if (luv.x >= 0.0 && luv.x <= 1.0 && luv.y >= 0.0 && luv.y <= 1.0) {
          vec4 lg = texture(u_logoTex, luv);
          if (u_logoFxBlur > 0.005) {
            float logoResScale = max(1.0, u_resolution.y) / 720.0;
            vec2 bpx = (min(10.0, u_logoFxBlur * 10.0) * logoResScale / max(u_resolution, vec2(1.0))) * vec2(asp / max(0.001, boxW), 1.0 / max(0.001, boxH));
            vec4 bSum = lg;
            bSum += texture(u_logoTex, clamp(luv + vec2( bpx.x,  bpx.y), 0.0, 1.0));
            bSum += texture(u_logoTex, clamp(luv + vec2(-bpx.x,  bpx.y), 0.0, 1.0));
            bSum += texture(u_logoTex, clamp(luv + vec2( bpx.x, -bpx.y), 0.0, 1.0));
            bSum += texture(u_logoTex, clamp(luv + vec2(-bpx.x, -bpx.y), 0.0, 1.0));
            lg = bSum * 0.2;
          }
          float rgbSplit = u_logoFxGlitch * 0.024 + u_logoFxBlur * 0.008;
          if (rgbSplit > 0.001) {
            lg.r = texture(u_logoTex, clamp(luv + vec2(rgbSplit, 0.0), 0.0, 1.0)).r;
            lg.b = texture(u_logoTex, clamp(luv - vec2(rgbSplit, 0.0), 0.0, 1.0)).b;
          }
          vec3 lCol = lg.rgb;
          float keyMask = 1.0;
          if (u_logoKeyMode == 1) {
            float luma = dot(lCol, vec3(0.299, 0.587, 0.114));
            keyMask = smoothstep(u_logoKeyThreshold, u_logoKeyThreshold + max(0.001, u_logoKeySoftness), luma);
          } else if (u_logoKeyMode == 2) {
            float luma = dot(lCol, vec3(0.299, 0.587, 0.114));
            keyMask = 1.0 - smoothstep(1.0 - u_logoKeyThreshold - max(0.001, u_logoKeySoftness), 1.0 - u_logoKeyThreshold, luma);
          } else if (u_logoKeyMode == 3) {
            float greenExcess = lCol.g - max(lCol.r, lCol.b);
            keyMask = 1.0 - smoothstep(u_logoKeyThreshold * 0.6, u_logoKeyThreshold * 0.6 + max(0.001, u_logoKeySoftness), greenExcess);
            if (greenExcess > 0.0) {
              lCol.g = mix(lCol.g, max(lCol.r, lCol.b), clamp(greenExcess * 1.5, 0.0, 0.85));
            }
          } else if (u_logoKeyMode == 4) {
            float dist = distance(lCol, u_logoKeyColor);
            keyMask = smoothstep(u_logoKeyThreshold, u_logoKeyThreshold + max(0.001, u_logoKeySoftness), dist);
          }
          float lA = lg.a * keyMask * u_logoOpacity * u_logoFxAlpha;
          if (u_logoGlow > 0.01 || u_logoMotion == 4) {
            float gBoost = 1.0 + (u_logoGlow * 0.65) + (u_logoMotion == 4 ? u_audioBass * 0.9 : 0.0);
            lCol *= gBoost;
          }
          if (u_logoFxFlash > 0.005) {
            lCol = lCol * (1.0 + u_logoFxFlash * 1.35) + vec3(u_logoFxFlash * 0.55);
          }
          if (u_logoAdd > 0.5) {
            col += lCol * lA;
            if (u_transparent > 0.5) alpha = clamp(max(alpha, lA), 0.0, 1.0);
          } else {
            if (u_transparent > 0.5) {
              float outA = clamp(alpha + lA * (1.0 - alpha), 0.0, 1.0);
              col = (outA > 0.001) ? (col * alpha * (1.0 - lA) + lCol * lA) / outA : vec3(0.0);
              alpha = outA;
            } else {
              col = mix(col, lCol, lA);
            }
          }
        }
      }

      // Render Hyper Typography Layer on top!
      if (u_textEnabled > 0.5 && u_textOpacity * u_textFxAlpha > 0.005) {
        float t = u_time * u_textSpeed;
        float bass = pow(clamp(u_audioBass, 0.0, 1.0), 2.0);
        float high = pow(clamp(u_audioHigh, 0.0, 1.0), 2.0);
        vec2 tUV = warpTextUV(uv, t, bass, high);
        vec2 aspectUV = tUV * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0);
        vec2 centerUV = (tUV - 0.5) * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0);

        float aa, glow, edge;
        vec2 grad;
        float cgShift = 0.0;
        if (u_commonGlitch > 0.001) {
          float cgSl = floor(uv.y * 32.0);
          float cgTr = step(1.0 - min(0.92, u_commonGlitch * 0.62), hash21(vec2(cgSl, floor(u_time * 16.0))));
          cgShift = (hash21(vec2(cgSl, floor(u_time * 24.0) + 19.3)) - 0.5) * 0.12 * u_commonGlitch * cgTr;
          tUV.x += cgShift;
        }
        sampleTextMetrics(tUV, aa, glow, edge, grad);
        if (u_textFxBlur > 0.005) {
          float txtResScale = max(1.0, u_resolution.y) / 720.0;
          vec2 bpx = min(8.0, u_textFxBlur * 8.0) * txtResScale / max(u_resolution, vec2(1.0));
          float bAa = (aa
            + sampleText(tUV + vec2( bpx.x,  bpx.y))
            + sampleText(tUV + vec2(-bpx.x,  bpx.y))
            + sampleText(tUV + vec2( bpx.x, -bpx.y))
            + sampleText(tUV + vec2(-bpx.x, -bpx.y))) * 0.2;
          aa = mix(aa, bAa, clamp(u_textFxBlur * 1.2, 0.0, 1.0));
          glow = max(glow, bAa * 0.75 * u_textFxBlur);
        }

        // 1. 3D Extruded Sidewalls (24-layer smooth GPU march)
        vec3 extCol = vec3(0.0);
        float extA = 0.0;
        if (u_textExtrude > 0.01) {
          vec2 extDir = (tUV - 0.5) * (0.06 * u_textExtrude) + vec2(0.012, -0.018) * u_textExtrude;
          float extJit = fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715))));
          for (int k = 1; k <= 24; k++) {
            float fk = (float(k) - extJit) / 24.0;
            float sm = sampleText(tUV + extDir * fk);
            if (sm > 0.01 && extA < 0.99) {
              vec3 sideC = mix(u_textAccent, u_textMain * 0.25, fk);
              if (u_textStyle == 50 || u_textStyle == 51 || u_textStyle == 11)
                sideC = cosPal(fk - t * 0.5, vec3(0.55), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67));
              float c = sm * (1.0 - extA);
              extCol += sideC * (0.55 + 0.65 * (1.0 - fk)) * c;
              extA += c;
            }
          }
        }

        // 2. Infinite Tunnel Echo (Motion 5 or Style 51)
        vec3 echoC = vec3(0.0);
        float echoA = 0.0;
        if (u_textMotion == 5 || u_textStyle == 51) {
          for (int e = 1; e <= 5; e++) {
            float fe = fract(float(e) / 5.0 - t * 0.5);
            float sc = mix(0.45, 1.85, fe);
            vec2 eUV = (tUV - 0.5) * sc + 0.5;
            float em = sampleText(eUV);
            float em2 = sampleText(eUV + vec2(0.004, 0.004));
            float ring = abs(em - em2) * 2.2 * sin(fe * 3.14159);
            echoC += cosPal(fe + t * 0.4, vec3(0.55), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67)) * ring;
            echoA = max(echoA, ring * 0.75);
          }
        }

        // 3. Volumetric Radial God-Rays (24 taps + interleaved gradient noise jitter to eliminate banding)
        vec3 rayC = vec3(0.0);
        float rayA = 0.0;
        if (u_textGodRays > 0.01) {
          vec2 rayVec = (tUV - 0.5) * (0.042 * (0.35 + u_textGodRays * 1.2 + bass * 0.8 * u_textAudio));
          float rayJit = fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715))));
          float rSum = 0.0;
          float rW = 0.0;
          for (int r = 1; r <= 24; r++) {
            float fr = (float(r) - 1.0 + rayJit) / 24.0;
            float w = pow(1.0 - fr, 1.35);
            rSum += sampleText(tUV - rayVec * fr * 3.4) * w;
            rW += w;
          }
          rSum /= max(1e-4, rW);
          rSum *= 1.32;
          vec3 tint = mix(u_textMain, u_textAccent, 0.5 + 0.5 * sin(atan(centerUV.y, centerUV.x) * 4.0 - t * 2.0));
          if (u_textStyle >= 50 || u_textStyle == 11 || u_textStyle == 43)
            tint = cosPal(length(centerUV) * 1.5 - t * 0.6, vec3(0.6), vec3(0.4), vec3(1.0), vec3(0.0, 0.33, 0.67));
          rayC = tint * rSum * (0.52 + u_textGodRays * 1.15 + bass * 0.72 * u_textAudio);
          rayA = clamp(rSum * u_textGodRays * 0.88, 0.0, 1.0);
        }

        // 4. Chromatic RGB Shockwave Blast
        vec3 chrC = vec3(0.0);
        float chrA = 0.0;
        float fxChr = u_textChroma + u_textFxGlitch * 0.85 + u_textFxBlur * 0.35 + u_commonGlitch * 0.75;
        float chrAmt = fxChr * 0.028 + bass * 0.016 * u_textAudio + high * 0.012 * u_textAudio;
        if (chrAmt > 0.0005 || u_textStyle == 10 || u_textStyle == 46) {
          float ca = max(chrAmt, (u_textStyle == 10 || u_textStyle == 46) ? 0.012 : 0.0);
          vec2 d = normalize(centerUV + vec2(1e-4)) * ca;
          float mR = sampleText(tUV + d);
          float mB = sampleText(tUV - d);
          chrC = vec3(mR, aa, mB);
          chrA = max(mR, max(aa, mB));
        }

        vec3 face = computeStyleColor(u_textStyle, tUV, aspectUV, centerUV, t, aa, edge, grad, bass);
        vec3 bloomC = mix(u_textAccent, u_textMain, 0.4) * glow * (0.28 + u_textBloom * 1.15 + bass * 0.68 * u_textAudio);
        vec3 outC = mix(u_textAccent, vec3(1.0), 0.45) * edge * (0.28 + u_textOutline * 1.25);

        vec3 tCol = echoC + rayC + bloomC;
        float tA = clamp(max(echoA, max(rayA, glow * u_textBloom * 0.9)), 0.0, 1.0);
        if (chrA > 0.01 && (fxChr > 0.01 || u_textStyle == 10 || u_textStyle == 46)) {
          tCol += chrC * (0.55 + fxChr * 0.9) * (1.0 - aa * 0.45);
          tA = max(tA, chrA * 0.85);
        }
        tCol = mix(tCol, extCol, extA * (1.0 - aa));
        tA = max(tA, extA);
        tCol = mix(tCol, face, aa) + outC;
        tA = clamp(max(tA, max(aa, edge * u_textOutline)), 0.0, 1.0);

        if (u_textFxFlash > 0.005) {
          tCol = tCol * (1.0 + u_textFxFlash * 1.35) + vec3(u_textFxFlash * 0.55 * max(aa, glow * 0.5));
        }
        tCol = acesTone(tCol);
        float taEff = tA * u_textOpacity * u_textFxAlpha;
        if (u_transparent > 0.5) {
          float outA = clamp(alpha + taEff * (1.0 - alpha), 0.0, 1.0);
          col = (outA > 0.001) ? (col * alpha * (1.0 - taEff) + tCol * taEff) / outA : vec3(0.0);
          alpha = outA;
        } else {
          col = col * (1.0 - taEff * aa) + tCol * taEff;
        }
      }

      // ALL-scoped Master Post-FX: Scanlines, Vignette (after Logo / Text)
      if (u_mfxScopeScanlines >= 0.5 && u_scanlines > 0.01) {
        float scLine = 1.0 - u_scanlines * (0.45 * (0.5 + 0.5 * sin(uv.y * u_resolution.y * 1.4)));
        col *= scLine;
      }
      if (u_mfxScopeVignette >= 0.5 && u_vignette > 0.01) {
        float vd = length((uv - 0.5) * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0));
        col *= smoothstep(1.25, 0.45, vd * (0.65 + u_vignette * 0.95));
      }

      // Topmost External Source / Audio Viz / Shader Overlay
      if (u_overlayEnabled > 0.5 && u_overlayOpacity > 0.005) {
        vec2 ovUv = (u_overlayFlipY > 0.5) ? vec2(uv.x, 1.0 - uv.y) : uv;
        float ovFxA = 1.0;
        if (u_overlayIsViz > 0.5) {
          ovUv = ((uv - u_vizFxOffset - 0.5) / max(0.05, u_vizFxScale)) + 0.5;
          if (u_overlayFlipY > 0.5) ovUv.y = 1.0 - ovUv.y;
          if (u_vizFxGlitch > 0.01) {
            float sl = floor(ovUv.y * 28.0);
            float gT = step(1.0 - min(0.95, u_vizFxGlitch * 0.65), hash21(vec2(sl, floor(u_time * 18.0))));
            ovUv.x += (hash21(vec2(sl, floor(u_time * 26.0) + 7.3)) - 0.5) * 0.16 * u_vizFxGlitch * gT;
          }
          ovFxA = u_vizFxAlpha;
        }
        if (ovFxA > 0.005 && ovUv.x >= 0.0 && ovUv.x <= 1.0 && ovUv.y >= 0.0 && ovUv.y <= 1.0) {
          vec4 ov = (u_overlayIsText > 0.5)
            ? texture(u_overlayTex, ovUv)
            : _sampleLayerFx(u_overlayTex, ovUv, u_time, u_fxOVL_active, u_fxOVL_scale, u_fxOVL_rotate, u_fxOVL_pos, u_fxOVL_mirror, u_fxOVL_kaleidoCfg, u_fxOVL_polKaleido, u_fxOVL_polSplits, u_fxOVL_wallCfg, u_fxOVL_wallFlip, u_fxOVL_glitch, u_fxOVL_glitchCfg, u_fxOVL_glow, u_fxOVL_order);
          if (u_overlayIsViz > 0.5 && u_vizFxBlur > 0.005) {
            vec2 bpx = (min(10.0, u_vizFxBlur * 10.0) / max(u_resolution, vec2(1.0)));
            ov = (ov + texture(u_overlayTex, clamp(ovUv + vec2(bpx.x, 0.0), 0.0, 1.0))
                     + texture(u_overlayTex, clamp(ovUv - vec2(bpx.x, 0.0), 0.0, 1.0))
                     + texture(u_overlayTex, clamp(ovUv + vec2(0.0, bpx.y), 0.0, 1.0))
                     + texture(u_overlayTex, clamp(ovUv - vec2(0.0, bpx.y), 0.0, 1.0))) * 0.2;
          }
          if (u_overlayIsViz > 0.5 && u_vizFxFlash > 0.005) {
            ov.rgb = ov.rgb * (1.0 + u_vizFxFlash * 1.35) + vec3(u_vizFxFlash * 0.5);
          }
          float ovA = (u_overlayIsText > 0.5)
            ? clamp(ov.a * u_overlayOpacity * ovFxA, 0.0, 1.0)
            : clamp(max(ov.a, max(ov.r, max(ov.g, ov.b))) * u_overlayOpacity * ovFxA, 0.0, 1.0);
          if (u_transparent > 0.5 || u_overlayIsText > 0.5) {
            if (u_transparent > 0.5) {
              float outA = clamp(alpha + ovA * (1.0 - alpha), 0.0, 1.0);
              col = (outA > 0.001) ? (col * alpha * (1.0 - ovA) + ov.rgb * ovA) / outA : vec3(0.0);
              alpha = outA;
            } else {
              col = mix(col, ov.rgb, ovA);
            }
          } else {
            col = mix(col, col + ov.rgb * ovFxA, ovA);
          }
        }
      }

      // Global Color Calibration (always applied to final output incl. Text & Viz)
      col = masterHueRot(col, u_masterHue);
      float lumC = dot(col, vec3(0.2126, 0.7152, 0.0722));
      col = mix(vec3(lumC), col, u_saturation);
      col = (col - 0.5) * u_contrast + 0.5;
      col *= u_brightness;

      if (u_tonemap > 0.5) {
        col = acesTone(col);
      }

      // Master Performance FX
      if (u_invert > 0.5) col = 1.0 - col;
      if (u_strobe > 0.5) {
        float st = step(0.5, fract(u_time * 16.0));
        col = mix(col, vec3(1.0), st * 0.88);
      }
      if (u_flash > 0.001) col = mix(col, vec3(1.0), u_flash);
      if (u_blackout > 0.5) { col = vec3(0.0); if (u_transparent > 0.5) alpha = 0.0; }

      fragColor = vec4(clamp(col, 0.0, 1.0), alpha);
    }
  `;

  // Single-pass GLSL Transition Compositor (u_texOld + u_texNew -> screen)
  // Modes: 0=Fade, 1=Dip, 2=Zoom, 3=LumaWipe, 4=Wipe(Iris), 5=Flash, 6=Glitch, 7=Twist
  const TRANSITION_FS = `#version 300 es
    precision highp float;
    in vec2 v_uv;
    out vec4 fragColor;

    uniform sampler2D u_texOld;
    uniform sampler2D u_texNew;
    uniform float u_progress;
    uniform int   u_mode;
    uniform vec2  u_resolution;
    uniform float u_time;

    mat2 transRot2(float a) {
      float c = cos(a), s = sin(a);
      return mat2(c, -s, s, c);
    }

    void main() {
      vec2 uv = clamp(v_uv, 0.0, 1.0);
      float p = clamp(u_progress, 0.0, 1.0);
      vec4 outCol = vec4(0.0);

      if (u_mode == 1) {
        // Dip to Black
        vec4 oldC = texture(u_texOld, uv);
        vec4 newC = texture(u_texNew, uv);
        float dip = (p < 0.5) ? (1.0 - p * 2.0) : ((p - 0.5) * 2.0);
        vec4 src = (p < 0.5) ? oldC : newC;
        outCol = vec4(src.rgb * clamp(dip, 0.0, 1.0), src.a);
      } else if (u_mode == 2) {
        // Zoom / Warp
        float oldScale = 1.0 + p * 0.6;
        float newScale = mix(0.625, 1.0, p);
        vec2 uvOld = clamp((uv - 0.5) / max(0.001, oldScale) + 0.5, 0.0, 1.0);
        vec2 uvNew = clamp((uv - 0.5) / max(0.001, newScale) + 0.5, 0.0, 1.0);
        outCol = mix(texture(u_texOld, uvOld), texture(u_texNew, uvNew), smoothstep(0.0, 1.0, p));
      } else if (u_mode == 3) {
        // LumaWipe
        vec4 oldC = texture(u_texOld, uv);
        vec4 newC = texture(u_texNew, uv);
        float luma = dot(newC.rgb, vec3(0.299, 0.587, 0.114));
        float edge = mix(-0.16, 1.16, p);
        float invEdge = 1.0 - edge;
        float m = smoothstep(invEdge - 0.15, invEdge + 0.15, luma);
        outCol = mix(oldC, newC, m);
      } else if (u_mode == 4) {
        // Wipe / Soft Iris
        float aspect = u_resolution.x / max(1.0, u_resolution.y);
        vec2 aspectUv = (uv - 0.5) * vec2(aspect, 1.0);
        float maxR = length(vec2(0.5 * aspect, 0.5)) + 0.08;
        float dist = length(aspectUv);
        float rad = mix(-0.08, maxR + 0.08, p);
        float m = 1.0 - smoothstep(rad - 0.08, rad + 0.08, dist);
        outCol = mix(texture(u_texOld, uv), texture(u_texNew, uv), m);
      } else if (u_mode == 5) {
        // Flash / Strobe (capped gain to prevent whiteout)
        float flashPeak = exp(-pow((p - 0.5) * 6.0, 2.0));
        vec4 base = mix(texture(u_texOld, uv), texture(u_texNew, uv), step(0.5, p));
        vec3 flashCol = vec3(0.78, 0.96, 1.0) * min(0.75, flashPeak * 0.75);
        outCol = vec4(clamp(base.rgb + flashCol, 0.0, 1.0), base.a);
      } else if (u_mode == 6) {
        // Glitch / RGB Slice
        float env = sin(p * 3.14159265);
        float sliceId = floor(uv.y * 24.0 + floor(p * 12.0));
        float rnd = fract(sin(sliceId * 127.1 + floor(u_time * 30.0) * 31.7) * 43758.5453) - 0.5;
        float sliceGate = step(0.65, fract(sin(sliceId * 73.1) * 19341.7));
        vec2 gUv = clamp(uv + vec2(rnd * 0.08 * env * sliceGate, 0.0), 0.0, 1.0);
        float sep = 0.015 * env;
        vec2 uvR = clamp(gUv + vec2(sep, 0.0), 0.0, 1.0);
        vec2 uvB = clamp(gUv - vec2(sep, 0.0), 0.0, 1.0);
        vec4 oldC = vec4(
          texture(u_texOld, uvR).r,
          texture(u_texOld, gUv).g,
          texture(u_texOld, uvB).b,
          texture(u_texOld, gUv).a
        );
        vec4 newC = vec4(
          texture(u_texNew, uvR).r,
          texture(u_texNew, gUv).g,
          texture(u_texNew, uvB).b,
          texture(u_texNew, gUv).a
        );
        outCol = mix(oldC, newC, smoothstep(0.35, 0.65, p));
      } else if (u_mode == 7) {
        // Twist / Radial Spin
        float env = sin(p * 3.14159265);
        vec2 d = uv - 0.5;
        float r = clamp(length(d) * 1.41421356, 0.0, 1.0);
        float angle = (1.0 - r) * env * 2.2;
        vec2 uvOld = clamp(transRot2(angle) * d + 0.5, 0.0, 1.0);
        vec2 uvNew = clamp(transRot2(-angle) * d + 0.5, 0.0, 1.0);
        outCol = mix(texture(u_texOld, uvOld), texture(u_texNew, uvNew), p);
      } else {
        // Default: Fade
        outCol = mix(texture(u_texOld, uv), texture(u_texNew, uv), p);
      }

      fragColor = vec4(clamp(outCol.rgb, 0.0, 1.0), clamp(outCol.a, 0.0, 1.0));
    }
  `;

  function hexToRgb01(hex) {
    const h = String(hex || '#ffffff').replace('#', '');
    if (h.length !== 6) return [1, 1, 1];
    return [
      parseInt(h.slice(0, 2), 16) / 255,
      parseInt(h.slice(2, 4), 16) / 255,
      parseInt(h.slice(4, 6), 16) / 255,
    ];
  }

  /** Parse ISF 2.0 source and transpile into WebGL2 GLSL ES 3.00 fragment shader */
  function transpileISF(rawSource, isEffectSlot) {
    let src = String(rawSource || '');
    if (!src.includes('\n') && src.includes('\\n')) {
      src = src.replace(/\\n/g, '\n');
    }
    let meta = {};
    let body = src;
    const m = src.match(/^\s*\/\*\s*(\{[\s\S]*?\})\s*\*\//);
    if (m) {
      try { meta = JSON.parse(m[1]); } catch (e) { meta = {}; }
      body = src.slice(m[0].length).trimStart();
    }

    const rawInputs = meta.INPUTS || meta.inputs || meta.parameters || [];
    const params = [];
    const uniformDecls = [];
    let isEffect = Boolean(isEffectSlot);
    const inputNames = [];

    // Names the host header below already declares; injecting an INPUT with
    // one of these names would be a duplicate-uniform compile error.
    const HOST_RESERVED = new Set([
      'u_resolution', 'u_time', 'u_deltaTime', 'u_frame', 'bpm', 'phase',
      'audioVolume', 'audioBass', 'audioMed', 'audioHigh',
      'u_blackCut', 'u_gain', 'u_hueShift', 'u_inputTex', 'fragColor', 'v_uv',
      'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
    ]);
    const seenInputNames = new Set();
    for (const inp of rawInputs) {
      const name = inp.NAME || inp.name;
      const type = String(inp.TYPE || inp.type || 'float').toLowerCase();
      if (!name || seenInputNames.has(name)) continue;
      seenInputNames.add(name);
      inputNames.push(name);
      if (HOST_RESERVED.has(name)) continue; // host value wins, no re-declare
      if (type === 'image') {
        isEffect = true;
        continue;
      }
      if (type === 'audiofft' || type === 'audio') continue;
      if (type === 'bool') {
        uniformDecls.push(`uniform bool ${name};`);
        const def = Boolean(inp.DEFAULT ?? inp.default ?? false);
        params.push({ name, type: 'bool', value: def, def });
      } else if (type === 'color') {
        uniformDecls.push(`uniform vec4 ${name};`);
        const d = inp.DEFAULT || inp.default || [0, 0.9, 1, 1];
        const def = Array.isArray(d) ? d.slice() : [0, 0.9, 1, 1];
        params.push({ name, type: 'color', value: def.slice(), def });
      } else {
        uniformDecls.push(`uniform float ${name};`);
        const min = Number(inp.MIN ?? inp.min ?? 0);
        const max = Number(inp.MAX ?? inp.max ?? 1);
        const def = Number(inp.DEFAULT ?? inp.default ?? (min + max) * 0.5);
        params.push({ name, type: 'float', min, max, value: def, def });
      }
    }

    // Remove duplicate uniform declarations & #version / precision directives
    const allStrip = inputNames.concat([
      'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
      'audioVolume', 'audioBass', 'audioMed', 'audioHigh', 'bpm', 'phase', 'inputImage', 'inputTexture',
      'u_resolution', 'u_time', 'u_deltaTime', 'u_frame', 'u_blackCut', 'u_gain', 'u_hueShift', 'u_inputTex',
    ]);
    for (const u of allStrip) {
      const esc = String(u).replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
      body = body.replace(new RegExp(`^\\s*uniform\\s+\\w+\\s+${esc}\\s*(\\[[^\\]]*\\])?\\s*;.*$`, 'gm'), '');
    }
    body = body.replace(/^\s*#version\s+.*$/gm, '');
    // WebGL2 / GLSL ES 3.00: fwidth/dFdx/dFdy are core, and a leftover
    // "#extension GL_OES_standard_derivatives" (written for WebGL1 hosts)
    // is not a valid ES 3.00 extension, so drop extension directives.
    body = body.replace(/^\s*#extension\s+.*$/gm, '');
    body = body.replace(/^\s*precision\s+(?:lowp|mediump|highp)\s+float\s*;.*$/gm, '');

    // --- Host-side rescue rewrites (2026-12-27 compile audit: 79/3048 ERR) ---
    const escRe = (n) => String(n).replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    // (a) Body defines a helper function with the same name as an injected
    //     INPUT uniform (e.g. vec3 hueShift(vec3,float) + INPUT hueShift):
    //     rename the function definition and its call sites.
    for (const name of inputNames) {
      const defRe = new RegExp(`\\b(?:float|vec[234]|mat[234]|int|bool|void)\\s+${escRe(name)}\\s*\\(`);
      if (defRe.test(body)) {
        body = body.replace(new RegExp(`\\b${escRe(name)}\\s*\\(`, 'g'), `_vjFn_${name}(`);
      }
    }
    // (b) GLSL ES 3.00 reserved words used as plain identifiers.
    for (const w of ['active', 'filter', 'sample', 'common', 'partition', 'namespace']) {
      const declRe = new RegExp(`\\b(?:float|vec[234]|int|bool)\\s+${w}\\b`);
      if (declRe.test(body)) body = body.replace(new RegExp(`\\b${w}\\b`, 'g'), `_vj_${w}`);
    }
    // (c) Audio alias names generators emit but the header does not declare.
    const aliasDefs = [];
    const audioAliases = {
      audioLow: 'audioBass', audioMid: 'audioMed', audioTreble: 'audioHigh',
      uAudioLow: 'audioBass', uAudioMid: 'audioMed', uAudioHigh: 'audioHigh',
      uAudioVolume: 'audioVolume',
    };
    for (const [alias, target] of Object.entries(audioAliases)) {
      if (inputNames.includes(alias)) continue;
      if (new RegExp(`\\buniform\\s+\\w+\\s+${alias}\\b`).test(body)) continue;
      if (new RegExp(`\\b${alias}\\b`).test(body)) aliasDefs.push(`#define ${alias} ${target}`);
    }
    // (d) Common helpers generators call without defining (rgb2hsv etc.).
    const polyfills = [];
    const helperDefs = {
      rgb2hsv: 'vec3 rgb2hsv(vec3 c){vec4 K=vec4(0.0,-1.0/3.0,2.0/3.0,-1.0);vec4 p=mix(vec4(c.bg,K.wz),vec4(c.gb,K.xy),step(c.b,c.g));vec4 q=mix(vec4(p.xyw,c.r),vec4(c.r,p.yzx),step(p.x,c.r));float d=q.x-min(q.w,q.y);float e=1.0e-10;return vec3(abs(q.z+(q.w-q.y)/(6.0*d+e)),d/(q.x+e),q.x);}',
      hsv2rgb: 'vec3 hsv2rgb(vec3 c){vec4 K=vec4(1.0,2.0/3.0,1.0/3.0,3.0);vec3 p=abs(fract(c.xxx+K.xyz)*6.0-K.www);return c.z*mix(K.xxx,clamp(p-K.xxx,0.0,1.0),c.y);}',
      saturate: 'float saturate(float x){return clamp(x,0.0,1.0);} vec2 saturate(vec2 x){return clamp(x,vec2(0.0),vec2(1.0));} vec3 saturate(vec3 x){return clamp(x,vec3(0.0),vec3(1.0));} vec4 saturate(vec4 x){return clamp(x,vec4(0.0),vec4(1.0));}',
    };
    for (const [fn, def] of Object.entries(helperDefs)) {
      const used = new RegExp(`\\b${fn}\\s*\\(`).test(body);
      const defined = new RegExp(`\\b(?:float|vec[234])\\s+${fn}\\s*\\(`).test(body);
      if (used && !defined) polyfills.push(def);
    }

    // GLSL 120 -> ES 300 compatibility rewrites
    body = body.replace(/\bsmoothStep\s*\(/g, 'smoothstep(');
    body = body.replace(/\btexture2D\s*\(/g, 'texture(');
    body = body.replace(/\bgl_FragColor\b/g, 'fragColor');

    // Wrap void main() for blackCut, outputGain, hueShift post-adjust
    let hasMain = /\bvoid\s+main\s*\(\s*(?:void\s*)?\)/.test(body);
    if (hasMain) {
      body = body.replace(/\bvoid\s+main\s*\(\s*(?:void\s*)?\)/, 'void _isf_main()');
    }

    const header = `#version 300 es
precision highp float;
in vec2 v_uv;
out vec4 fragColor;
uniform vec2  u_resolution;
uniform float u_time;
uniform float u_deltaTime;
uniform int   u_frame;
uniform float bpm;
uniform float phase;
uniform float audioVolume;
uniform float audioBass;
uniform float audioMed;
uniform float audioHigh;
uniform float u_blackCut;
uniform float u_gain;
uniform float u_hueShift;
uniform sampler2D u_inputTex;
#define RENDERSIZE u_resolution
#define TIME u_time
#define TIMEDELTA u_deltaTime
#define FRAMEINDEX u_frame
#define PASSINDEX 0
#define isf_FragNormCoord v_uv
#define vv_FragNormCoord v_uv
#define IMG_NORM_PIXEL(s, c) texture(u_inputTex, clamp((c), vec2(0.0), vec2(1.0)))
#define IMG_PIXEL(s, c) texture(u_inputTex, clamp((c) / max(u_resolution, vec2(1.0)), vec2(0.0), vec2(1.0)))
#define IMG_THIS_PIXEL(s) texture(u_inputTex, v_uv)
#define IMG_THIS_NORM_PIXEL(s) texture(u_inputTex, v_uv)
${aliasDefs.join('\n')}${aliasDefs.length ? '\n' : ''}${polyfills.join('\n')}${polyfills.length ? '\n' : ''}${uniformDecls.join('\n')}
`;

    const footer = hasMain ? `
vec3 _vjHueRot(vec3 col, float shift) {
  if (abs(shift) < 0.001) return col;
  float a = shift * 6.2831853;
  float c = cos(a), s = sin(a);
  vec3 k = vec3(0.57735);
  return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}
void main() {
  fragColor = vec4(0.0, 0.0, 0.0, 1.0);
  _isf_main();
  vec3 _c = max(fragColor.rgb, vec3(0.0));
  _c = max(_c - vec3(u_blackCut), vec3(0.0)) / max(1.0 - u_blackCut, 0.001);
  _c = _vjHueRot(_c, u_hueShift) * u_gain;
  float _pk = max(_c.r, max(_c.g, _c.b));
  if (_pk > 0.78) {
    float _ov = _pk - 0.78;
    _c *= (0.78 + _ov * 0.22 / (0.22 + _ov)) / _pk;
  }
  fragColor.rgb = clamp(_c, 0.0, 1.0);
}
` : '';

    return { glsl: header + body + footer, params, isEffect, meta };
  }

  class Engine {
    constructor(canvas) {
      this.canvas = canvas;
      const gl = canvas.getContext('webgl2', {
        alpha: true,
        premultipliedAlpha: false,
        antialias: false,
        preserveDrawingBuffer: true,
        powerPreference: 'high-performance',
      });
      if (!gl) throw new Error('WebGL2 is required');
      this.gl = gl;
      this.vao = gl.createVertexArray();
      gl.bindVertexArray(this.vao);

      this.progFallback = this._linkProgram(FULLSCREEN_VS, FALLBACK_FS);
      this.progMedia = this._linkProgram(FULLSCREEN_VS, MEDIA_PASSTHROUGH_FS);
      this.progFeedback = this._linkProgram(FULLSCREEN_VS, FEEDBACK_FS);
      this.progComposite = this._linkProgram(FULLSCREEN_VS, COMPOSITE_FS);
      this.progMaster = this._linkProgram(FULLSCREEN_VS, MASTER_TEXT_FS);
      this.progTransition = this._linkProgram(FULLSCREEN_VS, TRANSITION_FS);

      this.fboA = null;
      this.fboB = null;
      this.fboMix = null;
      this.fboFx = null;
      this.fboOverlay = null;
      this.fboFb = [null, null];
      this.fboTransOld = null;
      this.fboTransNew = null;
      this._fbIdx = 0;
      this.transition = { active: false, manual: false, mode: 0, startTime: 0, durationMs: 0, progress: 0 };
      this._textFx = { active: false, dir: 'in', preset: 'NONE', startMs: 0, durMs: 550, forceVisible: false };
      this._logoFx = { active: false, dir: 'in', preset: 'NONE', startMs: 0, durMs: 550, forceVisible: false };
      this._vizFx = { active: false, dir: 'in', preset: 'NONE', startMs: 0, durMs: 550, forceVisible: false };
      this._vizHidden = false;
      this.width = 0;
      this.height = 0;

      // Helper to create blank RGBA texture
      const makeTex = () => {
        const t = gl.createTexture();
        gl.bindTexture(gl.TEXTURE_2D, t);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE);
        gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, 1, 1, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array([0, 0, 0, 0]));
        return t;
      };

      // Offscreen Canvas2D for Crisp Japanese/English Typography -> GPU Texture
      this.textCanvas = document.createElement('canvas');
      this.textCanvas.width = 1920;
      this.textCanvas.height = 1080;
      this.textCtx = this.textCanvas.getContext('2d');
      this.textTex = makeTex();
      this._clearTex = makeTex();
      this._lastTextKey = '';
      this._textDirty = true;

      // DJ Logo Texture + Live Media Textures for Deck A, Deck B, and Topmost Overlay
      this.logoTex = makeTex();
      this._logoLoadedUrl = '';
      this._logoNaturalSize = { w: 1, h: 1 };
      this.mediaTex = { A: makeTex(), B: makeTex(), FX: makeTex(), OVERLAY: makeTex() };
      this._slotTextBuffers = {};
      this.audioViz = window.VJMediaKit ? {
        A: new window.VJMediaKit.AudioVisualizer(960, 540),
        B: new window.VJMediaKit.AudioVisualizer(960, 540),
        OVERLAY: new window.VJMediaKit.AudioVisualizer(960, 540),
      } : { A: null, B: null, OVERLAY: null };
      this.freqBins = null;

      this.slots = {
        A: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, opacity: 1.0, blackCut: 0.02, gain: 1.0, hueShift: 0.0, error: null },
        B: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, opacity: 0.9, blackCut: 0.02, gain: 1.0, hueShift: 0.0, error: null },
        FX: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, mix: 0.0, blackCut: 0.0, gain: 1.0, hueShift: 0.0, error: null },
        OVERLAY: { prog: null, params: [], id: null, file: null, rawSource: '', displayName: '', mediaType: null, mediaEl: null, vizMode: null, textData: null, _textCacheKey: '', time: 0, speed: 1.0, opacity: 0.85, blackCut: 0.0, gain: 1.0, hueShift: 0.0, error: null },
      };

      this.state = {
        blendMode: 0,
        mix: 0.85,
        lumaKeyB: true,
        transparent: false,
        tonemap: false,
        bpm: 138,
        audio: { volume: 0, bass: 0, mid: 0, high: 0 },
        perf: { blackout: false, flash: 0, strobe: false, invert: false, glitch: 0, chroma: 0 },
        masterFx: {
          kaleido: 0,
          mirrorX: false,
          mirrorY: false,
          pixelate: 0.0,
          scanlines: 0.0,
          vignette: 0.0,
          feedback: 0.0,
          fbZoom: 0.015,
          fbRot: 0.0,
          trailTarget: 'MASTER',
          brightness: 1.0,
          contrast: 1.0,
          saturation: 1.0,
          masterHue: 0.0,
          scopes: {
            kaleido: 'BG',
            feedback: 'ALL',
            fbZoom: 'ALL',
            fbRot: 'ALL',
            pixelate: 'BG',
            scanlines: 'ALL',
            vignette: 'ALL',
          },
          order: ['kaleido', 'feedback', 'fbZoom', 'fbRot', 'pixelate', 'scanlines', 'vignette'],
        },
        layerFx: {
          A: createDefaultLayerFx(),
          B: createDefaultLayerFx(),
          FL: createDefaultLayerFx(),
          OVL: createDefaultLayerFx(),
        },
        logo: {
          enabled: false,
          dataUrl: '',
          opacity: 0.95,
          scale: 1.0,
          x: 0.0,
          y: 0.0,
          motion: 1,
          glow: 0.35,
          addBlend: false,
          fit: 0, // 0: FIT, 1: FILL, 2: FIT W, 3: FIT H, 4: FREE
          keyMode: 0, // 0: NONE, 1: BLACK, 2: WHITE, 3: GREEN, 4: COLOR
          keyColor: '#00ff00',
          keyThreshold: 0.12,
          keySoftness: 0.10,
          bpmLoop: 'none',
        },
        mapping: {
          enabled: false,
          mask: 'none',
          grid: false,
          corners: [{ x: 0, y: 0 }, { x: 1, y: 0 }, { x: 1, y: 1 }, { x: 0, y: 1 }],
        },
        text: {
          enabled: false,
          text: 'VJ極楽鳥\nVJ.Manabirds',
          font: '"Yu Mincho", "Hiragino Mincho ProN", "Noto Serif JP", serif',
          weight: '900',
          size: 0.22,
          lineHeight: 1.15,
          letterSpacing: 4,
          vertical: false,
          posX: 0.0,
          posY: 0.0,
          opacity: 1.0,
          style: 3,
          motion: 1,
          mainColor: '#ffd75e',
          accentColor: '#ff1f8e',
          extrude: 0.55,
          godRays: 0.65,
          chroma: 0.3,
          bloom: 0.7,
          glitch: 0.0,
          tiltX: 0.0,
          tiltY: 0.0,
          speed: 1.0,
          amp: 0.65,
          outline: 0.25,
          audioReact: 0.85,
          unit: 'ALL',
          stagger: 0.25,
          offset: 0.25,
          offsetMode: 'ltr',
          bpmLoop: 'none',
          commonGlow: 0.0,
          commonShadow: 0.0,
          commonExtrude: 0.0,
          commonStroke: 0.0,
          commonGlitch: 0.0,
        },
      };

      this._shaderCache = new Map();
      this._programCache = new Map();
      this._programCacheMax = 32;
      this._prepareInFlight = new Map();
      this._compileQueue = Promise.resolve();
      this.deckScale = 1.0;
      this._cacheHits = 0;
      this._cacheMisses = 0;
      this._khrParallel = this.gl.getExtension('KHR_parallel_shader_compile');
      this._frame = 0;
      this._lastNow = performance.now();
      this._masterTime = 0;
      this.fps = 60;
      this._fpsFrames = 0;
      this._fpsLast = performance.now();
      this.resize(canvas.clientWidth || 1280, canvas.clientHeight || 720);
    }

    _compile(type, src) {
      const gl = this.gl;
      const sh = gl.createShader(type);
      gl.shaderSource(sh, src);
      gl.compileShader(sh);
      if (!gl.getShaderParameter(sh, gl.COMPILE_STATUS)) {
        const log = gl.getShaderInfoLog(sh) || 'Shader compile error';
        gl.deleteShader(sh);
        throw new Error(log);
      }
      return sh;
    }

    _linkProgram(vsSrc, fsSrc) {
      const gl = this.gl;
      const vs = this._compile(gl.VERTEX_SHADER, vsSrc);
      const fs = this._compile(gl.FRAGMENT_SHADER, fsSrc);
      const p = gl.createProgram();
      gl.attachShader(p, vs);
      gl.attachShader(p, fs);
      gl.linkProgram(p);
      gl.deleteShader(vs);
      gl.deleteShader(fs);
      if (!gl.getProgramParameter(p, gl.LINK_STATUS)) {
        const log = gl.getProgramInfoLog(p) || 'Program link error';
        gl.deleteProgram(p);
        throw new Error(log);
      }
      return p;
    }

    _makeFbo(w, h) {
      const gl = this.gl;
      const tex = gl.createTexture();
      gl.bindTexture(gl.TEXTURE_2D, tex);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, w, h, 0, gl.RGBA, gl.UNSIGNED_BYTE, null);
      gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR);
      gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
      gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE);
      gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE);
      const fbo = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, fbo);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, tex, 0);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
      return { fbo, tex, w, h };
    }

    setDeckScale(scale) {
      const s = Number(scale);
      const clamped = [0.5, 0.75, 1.0].includes(s) ? s : 1.0;
      if (this.deckScale === clamped) return;
      this.deckScale = clamped;
      const w = this.width || 640;
      const h = this.height || 360;
      const dw = Math.max(160, Math.round(w * this.deckScale));
      const dh = Math.max(90, Math.round(h * this.deckScale));
      this._freeFbo(this.fboA);
      this._freeFbo(this.fboB);
      this._freeFbo(this.fboFx);
      this._freeFbo(this.fboOverlay);
      this.fboA = this._makeFbo(dw, dh);
      this.fboB = this._makeFbo(dw, dh);
      this.fboFx = this._makeFbo(dw, dh);
      this.fboOverlay = this._makeFbo(dw, dh);
    }

    _freeFbo(obj) {
      if (!obj) return;
      this.gl.deleteFramebuffer(obj.fbo);
      this.gl.deleteTexture(obj.tex);
    }

    resize(w, h) {
      w = Math.max(160, Math.floor(w));
      h = Math.max(90, Math.floor(h));
      if (w === this.width && h === this.height) return;
      this.width = w;
      this.height = h;
      this.canvas.width = w;
      this.canvas.height = h;
      const dw = Math.max(160, Math.round(w * (this.deckScale || 1.0)));
      const dh = Math.max(90, Math.round(h * (this.deckScale || 1.0)));
      this._freeFbo(this.fboA);
      this._freeFbo(this.fboB);
      this._freeFbo(this.fboMix);
      this._freeFbo(this.fboFx);
      this._freeFbo(this.fboOverlay);
      this._freeFbo(this.fboFb[0]);
      this._freeFbo(this.fboFb[1]);
      this._freeFbo(this.fboTransOld);
      this._freeFbo(this.fboTransNew);
      this.fboA = this._makeFbo(dw, dh);
      this.fboB = this._makeFbo(dw, dh);
      this.fboMix = this._makeFbo(w, h);
      this.fboFx = this._makeFbo(dw, dh);
      this.fboOverlay = this._makeFbo(dw, dh);
      this.fboFb = [this._makeFbo(w, h), this._makeFbo(w, h)];
      this.fboTransOld = this._makeFbo(w, h);
      this.fboTransNew = this._makeFbo(w, h);
    }

    _resolveTransitionMode(typeStr) {
      const map = { fade: 0, dip: 1, zoom: 2, luma: 3, wipe: 4, flash: 5, glitch: 6, twist: 7 };
      return map[String(typeStr || 'fade').toLowerCase()] ?? 0;
    }

    captureTransitionSnapshot() {
      const gl = this.gl;
      if (!this.fboTransOld || !this.width || !this.height) return false;
      try {
        gl.bindFramebuffer(gl.READ_FRAMEBUFFER, null);
        gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, this.fboTransOld.fbo);
        gl.blitFramebuffer(0, 0, this.width, this.height, 0, 0, this.width, this.height, gl.COLOR_BUFFER_BIT, gl.NEAREST);
        gl.bindFramebuffer(gl.READ_FRAMEBUFFER, null);
        gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, null);
        return true;
      } catch (_) {
        gl.bindFramebuffer(gl.READ_FRAMEBUFFER, null);
        gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, null);
        return false;
      }
    }

    startTransition(typeStr, durationMs, { capture = true } = {}) {
      const t = String(typeStr || 'fade').toLowerCase();
      if (t === 'cut' || !(durationMs > 0) || this._frame < 2) {
        this.endTransition();
        return false;
      }
      if (capture || !this.transition.active) {
        if (!this.captureTransitionSnapshot()) return false;
      }
      this.transition.active = true;
      this.transition.manual = false;
      this.transition.mode = this._resolveTransitionMode(t);
      this.transition.startTime = performance.now();
      this.transition.durationMs = durationMs;
      this.transition.progress = 0;
      return true;
    }

    startManualTransition(typeStr) {
      const t = String(typeStr || 'fade').toLowerCase();
      if (!this.captureTransitionSnapshot()) return false;
      this.transition.active = true;
      this.transition.manual = true;
      this.transition.mode = this._resolveTransitionMode(t === 'cut' ? 'fade' : t);
      this.transition.progress = 0;
      return true;
    }

    setTransitionProgress(p) {
      if (!this.transition.active) return;
      this.transition.progress = Math.max(0, Math.min(1, Number(p) || 0));
    }

    endTransition() {
      this.transition.active = false;
      this.transition.manual = false;
      this.transition.progress = 0;
    }

    triggerLayerFx(which, dir, preset, durSec) {
      const fx = which === 'logo' ? this._logoFx : (which === 'viz' ? this._vizFx : this._textFx);
      if (!fx) return;
      const pName = String(preset || 'NONE').toUpperCase();
      const dMs = Math.max(0, Number(durSec) || 0) * 1000;
      if (pName === 'NONE' || dMs < 10) {
        fx.active = false;
        fx.forceVisible = false;
        return;
      }
      fx.active = true;
      fx.dir = dir === 'out' ? 'out' : 'in';
      fx.preset = pName;
      fx.startMs = performance.now();
      fx.durMs = Math.max(40, dMs);
      fx.forceVisible = (fx.dir === 'out');
    }

    clearLayerFx(which) {
      const fx = which === 'logo' ? this._logoFx : (which === 'viz' ? this._vizFx : this._textFx);
      if (!fx) return;
      fx.active = false;
      fx.forceVisible = false;
    }

    setVizHidden(hidden) {
      this._vizHidden = Boolean(hidden);
    }

    _evalLayerFx(fx, now) {
      const ident = { active: false, forceVisible: false, alpha: 1, scale: 1, offsetPxX: 0, offsetPxY: 0, flash: 0, glitch: 0, blur: 0 };
      if (!fx || !fx.active) return ident;
      const p = Math.max(0, Math.min(1, (now - fx.startMs) / Math.max(1, fx.durMs)));
      if (p >= 1) {
        const wasOut = fx.dir === 'out';
        fx.active = false;
        fx.forceVisible = false;
        if (wasOut) return { ...ident, alpha: 0 };
        return ident;
      }
      const isOut = fx.dir === 'out';
      const easeOutExpo = (x) => (x >= 1 ? 1 : 1 - Math.pow(2, -10 * x));
      const easeOutBack = (x, s = 1.15) => { const t = x - 1; return 1 + (s + 1) * t * t * t + s * t * t; };
      const easeInCubic = (x) => x * x * x;

      let alpha = 1, scale = 1, offsetPxX = 0, offsetPxY = 0, flash = 0, glitch = 0, blur = 0;
      const preset = fx.preset;

      if (!isOut) {
        const e = easeOutExpo(p);
        if (preset === 'FADE') {
          alpha = e;
        } else if (preset === 'ZOOM') {
          alpha = Math.min(1, e * 1.2);
          scale = 0.78 + 0.22 * easeOutBack(p, 1.15);
        } else if (preset === 'SLIDE') {
          alpha = Math.min(1, e * 1.25);
          offsetPxY = -36 * (1 - e);
        } else if (preset === 'FLASH') {
          alpha = Math.min(1, e * 1.35);
          scale = 1.0 + 0.14 * (1 - e);
          flash = Math.pow(1 - p, 1.8) * 1.25;
        } else if (preset === 'GLITCH') {
          const stepP = Math.floor(p * 6) / 6;
          const flick = (Math.floor(p * 18) % 2 === 0) ? 1.0 : 0.45;
          alpha = p > 0.88 ? 1.0 : Math.min(1, (stepP + 0.18) * flick);
          glitch = (1 - p) * (1 - 0.25 * p);
          offsetPxX = (1 - p) * Math.sin(p * 57.0) * 14.0;
        } else if (preset === 'BLUR') {
          alpha = e;
          scale = 1.14 - 0.14 * e;
          blur = 1 - e;
        }
      } else {
        const eOut = easeInCubic(p);
        if (preset === 'FADE') {
          alpha = 1 - eOut;
        } else if (preset === 'ZOOM') {
          alpha = 1 - eOut;
          scale = 1.0 + 0.28 * eOut;
        } else if (preset === 'SLIDE') {
          alpha = 1 - eOut;
          offsetPxY = 28 * eOut;
        } else if (preset === 'FLASH') {
          alpha = 1 - eOut;
          scale = 1.0 + 0.10 * eOut;
          flash = Math.sin(Math.min(1, p * 1.6) * Math.PI) * 1.35;
        } else if (preset === 'GLITCH') {
          const flick = (Math.floor(p * 16) % 2 === 0) ? 1.0 : 0.52;
          alpha = p > 0.92 ? 0 : (1 - eOut) * flick;
          glitch = Math.sin(p * Math.PI * 0.85);
          offsetPxX = p * Math.sin(p * 63.0) * 14.0;
        } else if (preset === 'BLUR') {
          alpha = 1 - eOut;
          scale = 1.0 + 0.14 * eOut;
          blur = eOut;
        }
      }

      return {
        active: true,
        forceVisible: fx.forceVisible,
        alpha: Math.max(0, Math.min(1, alpha)),
        scale,
        offsetPxX,
        offsetPxY,
        flash,
        glitch,
        blur,
      };
    }

    setMediaSource(slotName, opts) {
      const slot = this.slots[slotName];
      if (!slot) return;
      if (slotName === 'FX' && opts && opts.type !== 'text') return;
      if (slot.mediaEl && slot.mediaEl._vjStop) {
        try { slot.mediaEl._vjStop(); } catch (e) {}
      }
      slot.prog = null;
      slot.params = [];
      slot.error = null;
      slot.file = null;
      slot.rawSource = '';
      if (!opts) {
        slot.id = null;
        slot.displayName = '';
        slot.mediaType = null;
        slot.mediaEl = null;
        slot.vizMode = null;
        slot.textData = null;
        slot._textCacheKey = '';
        if (this.audioViz[slotName]) this.audioViz[slotName].clear();
        const gl = this.gl;
        if (this.mediaTex[slotName]) {
          gl.bindTexture(gl.TEXTURE_2D, this.mediaTex[slotName]);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, 1, 1, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array([0, 0, 0, 0]));
        }
        return;
      }
      slot.id = opts.id || ('MEDIA_' + opts.type.toUpperCase());
      slot.displayName = opts.displayName || '';
      slot.mediaType = opts.type; // 'video' | 'image' | 'viz' | 'text'
      slot.mediaEl = opts.element || null;
      slot.vizMode = opts.vizMode || null;
      slot.textData = opts.type === 'text' ? JSON.parse(JSON.stringify(opts.textData || {})) : null;
      slot._textCacheKey = '';
      if (opts.opacity !== undefined) slot.opacity = opts.opacity;
      if (opts.type === 'image' && opts.element) {
        const gl = this.gl;
        gl.bindTexture(gl.TEXTURE_2D, this.mediaTex[slotName]);
        gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, opts.element);
      }
    }

    clearAllSources() {
      for (const k of ['A', 'B', 'OVERLAY']) {
        const s = this.slots[k];
        if (s && s.mediaType) {
          this.setMediaSource(k, null);
        }
      }
    }

    setLogoDataUrl(dataUrl) {
      this.state.logo.dataUrl = dataUrl || '';
      if (!dataUrl || dataUrl === this._logoLoadedUrl) return;
      this._logoLoadedUrl = dataUrl;
      const img = new Image();
      img.onload = () => {
        this._logoNaturalSize = { w: img.naturalWidth || img.width || 1, h: img.naturalHeight || img.height || 1 };
        const gl = this.gl;
        gl.bindTexture(gl.TEXTURE_2D, this.logoTex);
        gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, img);
      };
      img.src = dataUrl;
    }

    setLogoBitmap(bitmap, cacheKey, dataUrl) {
      if (!bitmap) return;
      this._logoNaturalSize = { w: bitmap.width || 1, h: bitmap.height || 1 };
      if (cacheKey) this._logoLoadedUrl = cacheKey;
      if (dataUrl !== undefined) this.state.logo.dataUrl = dataUrl;
      const gl = this.gl;
      gl.bindTexture(gl.TEXTURE_2D, this.logoTex);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, bitmap);
    }

    compileCustomSource(slotName, rawCode, customId) {
      const slot = this.slots[slotName];
      if (!slot) throw new Error('Invalid slot');
      const parsed = transpileISF(rawCode, slotName === 'FX');
      const prog = this._linkProgram(FULLSCREEN_VS, parsed.glsl);
      if (slot.prog && slot.prog !== this.progFallback) this.gl.deleteProgram(slot.prog);
      slot.prog = prog;
      slot.mediaType = null;
      slot.mediaEl = null;
      slot.vizMode = null;
      slot.textData = null;
      slot._textCacheKey = '';
      slot.displayName = '';
      if (!Number.isFinite(slot.time)) slot.time = 0;
      slot.id = customId || slot.id || 'LIVE_CUSTOM';
      slot.rawSource = rawCode;
      slot.params = parsed.params;
      slot.error = null;
      return slot;
    }

    _programCacheKey(shaderItem, isFx) {
      if (!shaderItem) return '';
      const base = shaderItem.file || shaderItem.id || '';
      return base ? `${base}::${isFx ? 'fx' : 'layer'}` : '';
    }

    _cloneParams(params) {
      return (params || []).map((p) => (
        Array.isArray(p.value) ? { ...p, value: [...p.value] } : { ...p }
      ));
    }

    _isProgramCached(prog) {
      if (!prog || !this._programCache) return false;
      for (const entry of this._programCache.values()) {
        if (entry && entry.prog === prog) return true;
      }
      return false;
    }

    _isProgramBoundToSlot(prog) {
      if (!prog || !this.slots) return false;
      for (const k of Object.keys(this.slots)) {
        if (this.slots[k] && this.slots[k].prog === prog) return true;
      }
      return false;
    }

    _putProgramCache(key, entry) {
      if (!key || !entry || !entry.prog) return;
      entry.lastUsed = performance.now();
      if (this._programCache.has(key)) this._programCache.delete(key);
      this._programCache.set(key, entry);
      if (this._programCache.size <= this._programCacheMax) return;
      for (const oldestKey of Array.from(this._programCache.keys())) {
        if (this._programCache.size <= this._programCacheMax) break;
        const oldest = this._programCache.get(oldestKey);
        if (oldest && oldest.prog && this._isProgramBoundToSlot(oldest.prog)) {
          continue;
        }
        this._programCache.delete(oldestKey);
        if (oldest && oldest.prog && oldest.prog !== this.progFallback) {
          try { this.gl.deleteProgram(oldest.prog); } catch (_) {}
        }
      }
    }

    hasCachedProgram(shaderItem, isFx = false) {
      const key = this._programCacheKey(shaderItem, isFx);
      return Boolean(key && this._programCache && this._programCache.has(key));
    }

    async prepareShader(shaderItem, isFx = false) {
      if (!shaderItem || shaderItem.vizMode || shaderItem.mediaType) return { ready: true };
      const key = this._programCacheKey(shaderItem, isFx);
      if (key && this._programCache.has(key)) {
        const hit = this._programCache.get(key);
        hit.lastUsed = performance.now();
        this._programCache.delete(key);
        this._programCache.set(key, hit);
        return { ready: true, cached: true };
      }
      if (key && this._prepareInFlight.has(key)) {
        return this._prepareInFlight.get(key);
      }
      const run = this._compileQueue.then(async () => {
        if (key && this._programCache.has(key)) {
          return { ready: true, cached: true };
        }
        try {
          let src = shaderItem.rawSource || this._shaderCache.get(shaderItem.file);
          if (!src && shaderItem.file) {
            const resp = await fetch(shaderItem.file);
            if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
            src = await resp.text();
            this._shaderCache.set(shaderItem.file, src);
          }
          if (!src) return { ready: false };
          const parsed = transpileISF(src, isFx);
          const gl = this.gl;
          const nextRaf = () => new Promise((r) => requestAnimationFrame(r));
          const vs = gl.createShader(gl.VERTEX_SHADER);
          gl.shaderSource(vs, FULLSCREEN_VS);
          gl.compileShader(vs);
          const fs = gl.createShader(gl.FRAGMENT_SHADER);
          gl.shaderSource(fs, parsed.glsl);
          gl.compileShader(fs);
          const p = gl.createProgram();
          gl.attachShader(p, vs);
          gl.attachShader(p, fs);

          if (this._khrParallel) {
            gl.linkProgram(p);
            const ext = this._khrParallel;
            let tries = 0;
            // Do not query LINK_STATUS in the same frame; poll once per rAF
            do {
              await nextRaf();
              tries++;
            } while (!gl.getProgramParameter(p, ext.COMPLETION_STATUS_KHR) && tries < 180);
          } else {
            // Spread compile -> link -> status check across frames to avoid main-thread spikes
            await nextRaf();
            gl.linkProgram(p);
            await nextRaf();
          }

          const ok = gl.getProgramParameter(p, gl.LINK_STATUS);
          gl.deleteShader(vs);
          gl.deleteShader(fs);
          if (!ok) {
            const log = gl.getProgramInfoLog(p) || gl.getShaderInfoLog(fs) || 'Program link error';
            gl.deleteProgram(p);
            return { ready: false, error: log };
          }
          if (key) this._putProgramCache(key, { prog: p, params: parsed.params, rawSource: src });
          return { ready: true, parallel: Boolean(this._khrParallel) };
        } catch (err) {
          return { ready: false, error: String(err && err.message ? err.message : err) };
        } finally {
          if (key) this._prepareInFlight.delete(key);
        }
      });
      this._compileQueue = run.catch(() => {});
      if (key) this._prepareInFlight.set(key, run);
      return run;
    }

    async loadShader(slotName, shaderItem, overrideParams) {
      const slot = this.slots[slotName];
      if (!slot) return null;
      if (slot.mediaEl && slot.mediaEl._vjStop) {
        try { slot.mediaEl._vjStop(); } catch (e) {}
      }
      slot.mediaType = null;
      slot.mediaEl = null;
      slot.vizMode = null;
      slot.textData = null;
      slot._textCacheKey = '';
      slot.displayName = '';
      if (!Number.isFinite(slot.time)) slot.time = 0;

      if (!shaderItem) {
        slot.prog = null;
        slot.id = null;
        slot.file = null;
        slot.rawSource = '';
        slot.params = [];
        slot.error = null;
        return slot;
      }
      if (shaderItem.vizMode) {
        this.setMediaSource(slotName, { type: 'viz', id: shaderItem.id, vizMode: shaderItem.vizMode });
        return slot;
      }
      try {
        const isFx = slotName === 'FX';
        const cacheKey = (!shaderItem.rawSource) ? this._programCacheKey(shaderItem, isFx) : '';
        if (cacheKey && !this._programCache.has(cacheKey) && this._prepareInFlight.has(cacheKey)) {
          await this._prepareInFlight.get(cacheKey);
        }
        const cachedProg = cacheKey ? this._programCache.get(cacheKey) : null;
        if (cachedProg && cachedProg.prog) {
          this._cacheHits++;
          cachedProg.lastUsed = performance.now();
          this._programCache.delete(cacheKey);
          this._programCache.set(cacheKey, cachedProg);
          if (slot.prog && slot.prog !== this.progFallback && slot.prog !== cachedProg.prog && !this._isProgramCached(slot.prog)) {
            this.gl.deleteProgram(slot.prog);
          }
          slot.prog = cachedProg.prog;
          slot.id = shaderItem.id;
          slot.file = shaderItem.file || null;
          slot.rawSource = cachedProg.rawSource;
          slot.params = this._cloneParams(cachedProg.params);
          slot.error = null;
          if (overrideParams) {
            for (const p of slot.params) {
              if (Object.prototype.hasOwnProperty.call(overrideParams, p.name)) {
                p.value = overrideParams[p.name];
              }
            }
          }
          return slot;
        }
        let src = shaderItem.rawSource || this._shaderCache.get(shaderItem.file);
        if (!src && shaderItem.file) {
          const resp = await fetch(shaderItem.file);
          if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
          src = await resp.text();
          this._shaderCache.set(shaderItem.file, src);
        }
        const parsed = transpileISF(src, isFx);
        this._cacheMisses++;
        const prog = this._linkProgram(FULLSCREEN_VS, parsed.glsl);
        if (cacheKey) this._putProgramCache(cacheKey, { prog, params: parsed.params, rawSource: src });
        if (slot.prog && slot.prog !== this.progFallback && !this._isProgramCached(slot.prog)) {
          this.gl.deleteProgram(slot.prog);
        }
        slot.prog = prog;
        slot.id = shaderItem.id;
        slot.file = shaderItem.file || null;
        slot.rawSource = src;
        slot.params = this._cloneParams(parsed.params);
        slot.error = null;
        if (overrideParams) {
          for (const p of slot.params) {
            if (Object.prototype.hasOwnProperty.call(overrideParams, p.name)) {
              p.value = overrideParams[p.name];
            }
          }
        }
        return slot;
      } catch (err) {
        console.warn(`[Engine] Failed to compile ${shaderItem.id}:`, err);
        slot.prog = this.progFallback;
        slot.id = shaderItem.id;
        slot.error = String(err.message || err).slice(0, 4000);
        return slot;
      }
    }

    _drawStyledTextUnit(ctx, text, px, cg, cs, ce, ck) {
      if (ce > 0.001) {
        const steps = Math.max(2, Math.round(ce * 8));
        const maxOff = ce * px * 0.14;
        ctx.save();
        ctx.shadowBlur = 0;
        ctx.shadowOffsetX = 0;
        ctx.shadowOffsetY = 0;
        for (let k = steps; k >= 1; k--) {
          const f = k / steps;
          ctx.globalAlpha *= 0.92;
          ctx.fillStyle = `rgba(255,255,255,${(0.22 + 0.45 * (1 - f)).toFixed(2)})`;
          ctx.fillText(text, maxOff * f, maxOff * f);
        }
        ctx.restore();
      }
      if (cs > 0.001) {
        ctx.save();
        ctx.shadowColor = 'rgba(0,0,0,0.92)';
        ctx.shadowOffsetX = cs * px * 0.10;
        ctx.shadowOffsetY = cs * px * 0.12;
        ctx.shadowBlur = cs * px * 0.16;
        ctx.fillStyle = 'rgba(255,255,255,0.65)';
        ctx.fillText(text, 0, 0);
        ctx.restore();
      }
      if (ck > 0.001) {
        ctx.save();
        ctx.lineWidth = Math.max(1.5, ck * px * 0.14);
        ctx.lineJoin = 'round';
        ctx.strokeStyle = 'rgba(255,255,255,0.96)';
        ctx.strokeText(text, 0, 0);
        ctx.restore();
      }
      if (cg > 0.001) {
        ctx.save();
        ctx.shadowColor = 'rgba(255,255,255,0.95)';
        ctx.shadowOffsetX = 0;
        ctx.shadowOffsetY = 0;
        ctx.shadowBlur = cg * px * 0.36;
        ctx.fillStyle = '#ffffff';
        ctx.fillText(text, 0, 0);
        ctx.restore();
        return;
      }
      ctx.fillStyle = '#ffffff';
      ctx.fillText(text, 0, 0);
    }

    invalidateTextCache() {
      this._textDirty = true;
      this._lastTextKey = '';
    }

    _evalBpmMicroLoop(mode, beatTotal) {
      if (!mode || mode === 'none') return { scale: 1, alpha: 1, offsetY: 0, flash: 0 };
      const b = Math.max(0, Number(beatTotal) || 0);
      if (mode === 'pulse1') {
        const p = b % 1.0;
        const env = Math.pow(Math.max(0, 1.0 - p * 2.5), 2.0);
        return { scale: 1.0 + env * 0.09, alpha: 0.88 + env * 0.12, offsetY: -env * 4.0, flash: 0 };
      }
      if (mode === 'bounce4') {
        const p4 = b % 4.0;
        const env = p4 < 1.0 ? Math.sin(p4 * Math.PI) * (1.0 - p4 * 0.35) : 0.0;
        return { scale: 1.0 + env * 0.14, alpha: 1.0, offsetY: -env * 16.0, flash: 0 };
      }
      if (mode === 'flashDrop') {
        const p16 = b % 16.0;
        const env = p16 < 0.75 ? Math.pow(1.0 - p16 / 0.75, 2.0) : 0.0;
        return { scale: 1.0 + env * 0.18, alpha: 1.0, offsetY: 0, flash: env * 0.85 };
      }
      return { scale: 1, alpha: 1, offsetY: 0, flash: 0 };
    }

    _renderTextToCanvas(canvas, ctx, tc, isColored) {
      const unit = tc.unit || 'ALL';
      const stagger = Number.isFinite(Number(tc.stagger)) ? Number(tc.stagger) : 0.25;
      const offsetAmt = Number.isFinite(Number(tc.offset)) ? Math.max(0, Math.min(1, Number(tc.offset))) : 0.25;
      const offsetMode = tc.offsetMode || 'ltr';
      const cg = Math.max(0, Number(tc.commonGlow) || 0);
      const cs = Math.max(0, Number(tc.commonShadow) || 0);
      const ce = Math.max(0, Number(tc.commonExtrude) || 0);
      const ck = Math.max(0, Number(tc.commonStroke) || 0);
      const speed = Number.isFinite(Number(tc.speed)) ? Number(tc.speed) : 1.0;
      const amp = Number.isFinite(Number(tc.amp)) ? Number(tc.amp) : 0.65;
      const animateUnit = unit !== 'ALL' && (tc.motion | 0) >= 0;

      const W = canvas.width;
      const H = canvas.height;
      ctx.clearRect(0, 0, W, H);
      if (isColored) {
        const mainCol = tc.mainColor || '#ffd75e';
        const accentCol = tc.accentColor || '#ff1f8e';
        const grad = ctx.createLinearGradient(0, H * 0.25, W, H * 0.75);
        grad.addColorStop(0, mainCol);
        grad.addColorStop(1, accentCol);
        ctx.fillStyle = grad;
      } else {
        ctx.fillStyle = '#ffffff';
      }
      ctx.textAlign = 'center';
      ctx.textBaseline = 'middle';

      const sizeVal = Number.isFinite(Number(tc.size)) ? Number(tc.size) : 0.22;
      const px = Math.round(H * Math.max(0.015, Math.min(0.95, sizeVal)));
      ctx.font = `${tc.weight || '900'} ${px}px ${tc.font || '"Yu Mincho", serif'}`;
      const lines = String(tc.text || '').replace(/\\n/g, '\n').split('\n');
      const cx = W * (0.5 + (tc.posX || 0) * 0.45);
      const cy = H * (0.5 - (tc.posY || 0) * 0.45);
      const lh = px * (tc.lineHeight || 1.15);
      const ls = Number(tc.letterSpacing || 0);
      const tSec = this._masterTime || 0;
      const hasCommon = cg > 0.001 || cs > 0.001 || ce > 0.001 || ck > 0.001;
      const drawQueue = [];

      const queueUnit = (text, x, y, unitIdx) => {
        drawQueue.push({ text, x, y, unitIdx });
      };

      const renderQueuedUnits = () => {
        let maxIdx = 0;
        for (let i = 0; i < drawQueue.length; i++) {
          if (drawQueue[i].unitIdx > maxIdx) maxIdx = drawQueue[i].unitIdx;
        }
        const totalU = maxIdx + 1;
        const midU = (totalU - 1) * 0.5;
        const delayFactor = stagger * 1.2 + offsetAmt * 1.8;

        for (let i = 0; i < drawQueue.length; i++) {
          const { text, x, y, unitIdx } = drawQueue[i];
          if (animateUnit) {
            let effIdx = unitIdx;
            if (offsetMode === 'rtl') effIdx = Math.max(0, totalU - 1 - unitIdx);
            else if (offsetMode === 'center') effIdx = Math.abs(unitIdx - midU);
            else if (offsetMode === 'random') effIdx = ((((unitIdx + 1) * 2654435761) >>> 0) / 4294967296) * Math.max(1, totalU - 1);
            const phase = tSec * speed - effIdx * delayFactor;
            const dy = Math.sin(phase * 3.0) * px * 0.16 * amp;
            const rot = Math.sin(phase * 2.1) * 0.08 * amp;
            const sc = 1.0 + Math.sin(phase * 3.0 + 0.6) * 0.10 * amp;
            const a = Math.max(0.18, Math.min(1.0, 0.72 + 0.28 * Math.cos(phase * 2.4)));
            ctx.save();
            ctx.translate(x, y + dy);
            ctx.rotate(rot);
            ctx.scale(sc, sc);
            ctx.globalAlpha = a * (Number.isFinite(Number(tc.opacity)) ? Number(tc.opacity) : 1.0);
            if (hasCommon) this._drawStyledTextUnit(ctx, text, px, cg, cs, ce, ck);
            else ctx.fillText(text, 0, 0);
            ctx.restore();
          } else if (hasCommon) {
            ctx.save();
            ctx.translate(x, y);
            if (isColored && Number.isFinite(Number(tc.opacity))) ctx.globalAlpha = Number(tc.opacity);
            this._drawStyledTextUnit(ctx, text, px, cg, cs, ce, ck);
            ctx.restore();
          } else {
            if (isColored && Number.isFinite(Number(tc.opacity))) {
              ctx.save();
              ctx.globalAlpha = Number(tc.opacity);
              ctx.fillText(text, x, y);
              ctx.restore();
            } else {
              ctx.fillText(text, x, y);
            }
          }
        }
      };

      let uIdx = 0;
      if (tc.vertical) {
        const colStep = lh;
        const startX = cx + ((lines.length - 1) * colStep) * 0.5;
        lines.forEach((line) => {
          const colX = startX - lines.indexOf(line) * colStep;
          if (unit === 'LINE') {
            const chars = Array.from(line);
            const stepY = px * 1.04 + ls;
            const startY = cy - ((chars.length - 1) * stepY) * 0.5;
            const lineIdx = uIdx++;
            chars.forEach((ch, ci) => queueUnit(ch, colX, startY + ci * stepY, lineIdx));
          } else if (unit === 'WORD') {
            const chars = Array.from(line);
            const stepY = px * 1.04 + ls;
            const startY = cy - ((chars.length - 1) * stepY) * 0.5;
            let inWord = false;
            let wordIdx = uIdx;
            chars.forEach((ch, ci) => {
              if (/\s/.test(ch)) { inWord = false; return; }
              if (!inWord) { inWord = true; wordIdx = uIdx++; }
              queueUnit(ch, colX, startY + ci * stepY, wordIdx);
            });
          } else {
            const chars = Array.from(line);
            const stepY = px * 1.04 + ls;
            const startY = cy - ((chars.length - 1) * stepY) * 0.5;
            chars.forEach((ch, ci) => {
              queueUnit(ch, colX, startY + ci * stepY, unit === 'CHAR' ? uIdx++ : 0);
            });
          }
        });
      } else {
        const startY = cy - ((lines.length - 1) * lh) * 0.5;
        lines.forEach((line, li) => {
          const y = startY + li * lh;
          if (unit === 'WORD') {
            const tokens = line.split(/(\s+)/);
            const widths = tokens.map((tk) => ctx.measureText(tk).width);
            const totalW = widths.reduce((a, b) => a + b, 0);
            let x = cx - totalW * 0.5;
            tokens.forEach((tk, ti) => {
              if (tk.trim().length > 0) queueUnit(tk, x + widths[ti] * 0.5, y, uIdx++);
              x += widths[ti];
            });
          } else if (unit === 'CHAR' || Math.abs(ls) >= 0.5) {
            const chars = Array.from(line);
            const widths = chars.map((c) => ctx.measureText(c).width);
            const totalW = widths.reduce((a, b) => a + b, 0) + ls * Math.max(0, chars.length - 1);
            let x = cx - totalW * 0.5;
            chars.forEach((ch, ci) => {
              queueUnit(ch, x + widths[ci] * 0.5, y, unit === 'CHAR' ? uIdx++ : 0);
              x += widths[ci] + ls;
            });
          } else {
            queueUnit(line, cx, y, unit === 'LINE' ? uIdx++ : 0);
          }
        });
      }
      renderQueuedUnits();
    }

    _updateSlotTextTexture(slotName, slot, isMask = false) {
      const tc = slot.textData;
      if (!tc) return;
      const unit = tc.unit || 'ALL';
      const animateUnit = unit !== 'ALL' && ((tc.motion | 0) >= 0);
      const tQuant = animateUnit ? Math.floor((this._masterTime || 0) * 60) : 0;
      const key = `${isMask ? 'M' : 'C'}|${tc.text}|${tc.font}|${tc.weight}|${tc.size}|${tc.lineHeight}|${tc.letterSpacing}|${tc.vertical}|${tc.posX}|${tc.posY}|${tc.mainColor}|${tc.accentColor}|${tc.opacity}|${unit}|${tc.stagger}|${tc.offset}|${tc.offsetMode}|${tc.commonGlow}|${tc.commonShadow}|${tc.commonExtrude}|${tc.commonStroke}|${tQuant}`;
      if (slot._textCacheKey === key) return;
      slot._textCacheKey = key;

      if (!this._slotTextBuffers[slotName]) {
        const c = document.createElement('canvas');
        c.width = 1280;
        c.height = 720;
        this._slotTextBuffers[slotName] = { canvas: c, ctx: c.getContext('2d') };
      }
      const buf = this._slotTextBuffers[slotName];
      this._renderTextToCanvas(buf.canvas, buf.ctx, tc, !isMask);
      const gl = this.gl;
      gl.bindTexture(gl.TEXTURE_2D, this.mediaTex[slotName]);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, buf.canvas);
    }

    _renderSlotTextGl(slotName, slot, targetFbo, inputTex = null) {
      const gl = this.gl;
      const tc = slot && slot.textData;
      if (!tc || !targetFbo || !this.progMaster) return;
      this._updateSlotTextTexture(slotName, slot, true);
      const fboW = targetFbo.w || this.width;
      const fboH = targetFbo.h || this.height;
      gl.bindFramebuffer(gl.FRAMEBUFFER, targetFbo.fbo);
      gl.viewport(0, 0, fboW, fboH);
      gl.clearColor(0, 0, 0, inputTex ? 1 : 0);
      gl.clear(gl.COLOR_BUFFER_BIT);
      gl.useProgram(this.progMaster);
      const um = (n) => this._getLoc(this.progMaster, n);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, inputTex || this._clearTex); gl.uniform1i(um('u_bgTex'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, this._clearTex); gl.uniform1i(um('u_fxTex'), 1);
      gl.activeTexture(gl.TEXTURE2); gl.bindTexture(gl.TEXTURE_2D, this.mediaTex[slotName]); gl.uniform1i(um('u_textTex'), 2);
      gl.activeTexture(gl.TEXTURE3); gl.bindTexture(gl.TEXTURE_2D, this._clearTex); gl.uniform1i(um('u_logoTex'), 3);
      gl.activeTexture(gl.TEXTURE4); gl.bindTexture(gl.TEXTURE_2D, this._clearTex); gl.uniform1i(um('u_overlayTex'), 4);
      gl.uniform1f(um('u_fxFL_active'), 0.0);
      gl.uniform1f(um('u_fxOVL_active'), 0.0);
      gl.uniform1f(um('u_overlayEnabled'), 0.0);
      gl.uniform1f(um('u_logoEnabled'), 0.0);
      gl.uniform1f(um('u_useFx'), 0.0);
      gl.uniform1f(um('u_fxMix'), 0.0);
      gl.uniform1f(um('u_transparent'), inputTex ? 0.0 : 1.0);
      gl.uniform1f(um('u_tonemap'), 0.0);
      gl.uniform2f(um('u_resolution'), fboW, fboH);
      gl.uniform1f(um('u_time'), this._masterTime);
      gl.uniform1f(um('u_audioBass'), this.state.audio.bass || 0);
      gl.uniform1f(um('u_audioHigh'), this.state.audio.high || 0);
      gl.uniform1f(um('u_kaleido'), 0.0);
      gl.uniform1f(um('u_mirrorX'), 0.0);
      gl.uniform1f(um('u_mirrorY'), 0.0);
      gl.uniform1f(um('u_pixelate'), 0.0);
      gl.uniform1f(um('u_scanlines'), 0.0);
      gl.uniform1f(um('u_vignette'), 0.0);
      gl.uniform1f(um('u_brightness'), 1.0);
      gl.uniform1f(um('u_contrast'), 1.0);
      gl.uniform1f(um('u_saturation'), 1.0);
      gl.uniform1f(um('u_masterHue'), 0.0);
      gl.uniform1f(um('u_blackout'), 0.0);
      gl.uniform1f(um('u_flash'), 0.0);
      gl.uniform1f(um('u_strobe'), 0.0);
      gl.uniform1f(um('u_invert'), 0.0);
      gl.uniform1f(um('u_masterGlitch'), 0.0);
      gl.uniform1f(um('u_masterChroma'), 0.0);

      const mc = hexToRgb01(tc.mainColor || '#00f0ff');
      const ac = hexToRgb01(tc.accentColor || '#ff00aa');
      gl.uniform1f(um('u_textEnabled'), 1.0);
      gl.uniform1f(um('u_textOpacity'), Number.isFinite(Number(tc.opacity)) ? Number(tc.opacity) : 1.0);
      gl.uniform1i(um('u_textStyle'), (tc.style ?? 0) | 0);
      gl.uniform1i(um('u_textMotion'), (tc.motion ?? 0) | 0);
      gl.uniform3f(um('u_textMain'), mc[0], mc[1], mc[2]);
      gl.uniform3f(um('u_textAccent'), ac[0], ac[1], ac[2]);
      gl.uniform1f(um('u_textExtrude'), Number(tc.extrude ?? 0.55));
      gl.uniform1f(um('u_textGodRays'), Number(tc.godRays ?? 0.65));
      gl.uniform1f(um('u_textChroma'), Number(tc.chroma ?? 0.30));
      gl.uniform1f(um('u_textBloom'), Number(tc.bloom ?? 0.70));
      gl.uniform1f(um('u_textGlitch'), Number(tc.glitch ?? 0.0));
      gl.uniform1f(um('u_textTiltX'), Number(tc.tiltX ?? 0.0));
      gl.uniform1f(um('u_textTiltY'), Number(tc.tiltY ?? 0.0));
      gl.uniform1f(um('u_textSpeed'), Number(tc.speed ?? 1.0));
      gl.uniform1f(um('u_textAmp'), Number(tc.amp ?? 0.65));
      gl.uniform1f(um('u_textOutline'), Number(tc.outline ?? 0.25));
      gl.uniform1f(um('u_textAudio'), Number(tc.audioReact ?? 0.6));
      gl.uniform1f(um('u_textFxAlpha'), 1.0);
      gl.uniform1f(um('u_textFxScale'), 1.0);
      gl.uniform2f(um('u_textFxOffset'), 0.0, 0.0);
      gl.uniform1f(um('u_textFxFlash'), 0.0);
      gl.uniform1f(um('u_textFxGlitch'), 0.0);
      gl.uniform1f(um('u_textFxBlur'), 0.0);
      gl.uniform1f(um('u_commonGlitch'), Math.max(0, Number(tc.commonGlitch) || 0));
      gl.drawArrays(gl.TRIANGLES, 0, 3);
    }

    _updateTextTextureIfNeeded() {
      const tc = this.state.text;
      if (!tc.enabled && !(this._textFx && this._textFx.forceVisible)) return;
      const unit = tc.unit || 'ALL';
      const stagger = Number.isFinite(Number(tc.stagger)) ? Number(tc.stagger) : 0.25;
      const offsetAmt = Number.isFinite(Number(tc.offset)) ? Math.max(0, Math.min(1, Number(tc.offset))) : 0.25;
      const offsetMode = tc.offsetMode || 'ltr';
      const cg = Math.max(0, Number(tc.commonGlow) || 0);
      const cs = Math.max(0, Number(tc.commonShadow) || 0);
      const ce = Math.max(0, Number(tc.commonExtrude) || 0);
      const ck = Math.max(0, Number(tc.commonStroke) || 0);
      const speed = Number.isFinite(Number(tc.speed)) ? Number(tc.speed) : 1.0;
      const amp = Number.isFinite(Number(tc.amp)) ? Number(tc.amp) : 0.65;
      const animateUnit = unit !== 'ALL' && (tc.motion | 0) >= 0;
      const tQuant = animateUnit ? Math.floor((this._masterTime || 0) * 60) : 0;
      const key = `${tc.text}|${tc.font}|${tc.weight}|${tc.size}|${tc.lineHeight}|${tc.letterSpacing}|${tc.vertical}|${tc.posX}|${tc.posY}|${unit}|${stagger.toFixed(2)}|${offsetAmt.toFixed(2)}|${offsetMode}|${cg.toFixed(2)}|${cs.toFixed(2)}|${ce.toFixed(2)}|${ck.toFixed(2)}|${animateUnit ? 1 : 0}|${animateUnit ? speed.toFixed(2) : 0}|${animateUnit ? amp.toFixed(2) : 0}|${tQuant}`;
      if (!this._textDirty && key === this._lastTextKey) return;
      this._lastTextKey = key;
      this._textDirty = false;

      this._renderTextToCanvas(this.textCanvas, this.textCtx, tc, false);

      const gl = this.gl;
      gl.bindTexture(gl.TEXTURE_2D, this.textTex);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, this.textCanvas);
    }

    _drawSlot(slotName, slot, targetFbo, inputTex, dt, beatPhase) {
      const gl = this.gl;
      const fboW = targetFbo.w || this.width;
      const fboH = targetFbo.h || this.height;
      gl.bindFramebuffer(gl.FRAMEBUFFER, targetFbo.fbo);
      gl.viewport(0, 0, fboW, fboH);

      // Handle Non-Shader Live Media / Audio Visualizer / Text Slot Sources!
      if (slot.mediaType && (slotName !== 'FX' || slot.mediaType === 'text')) {
        if (slot.mediaType === 'text' && slot.textData) {
          this._renderSlotTextGl(slotName, slot, targetFbo, slotName === 'FX' ? inputTex : null);
          return;
        }
        const mTex = this.mediaTex[slotName];
        if (slot.mediaType === 'video' && slot.mediaEl && slot.mediaEl.readyState >= 2) {
          gl.bindTexture(gl.TEXTURE_2D, mTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, slot.mediaEl);
        } else if (slot.mediaType === 'viz' && this.audioViz[slotName]) {
          const vizCanvas = this.audioViz[slotName].draw(slot.vizMode, this.freqBins, this.state.audio, this.state.bpm, this._masterTime);
          gl.bindTexture(gl.TEXTURE_2D, mTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, vizCanvas);
        }
        gl.useProgram(this.progMedia);
        const u = (n) => gl.getUniformLocation(this.progMedia, n);
        if (slotName === 'FX' && slot.mediaType === 'text' && inputTex) {
          gl.activeTexture(gl.TEXTURE0);
          gl.bindTexture(gl.TEXTURE_2D, inputTex);
          gl.uniform1i(u('u_mediaTex'), 0);
          gl.uniform1f(u('u_blackCut'), 0.0);
          gl.uniform1f(u('u_gain'), 1.0);
          gl.uniform1f(u('u_hueShift'), 0.0);
          gl.uniform1f(u('u_audioBass'), 0.0);
          gl.uniform1f(u('u_mediaFlipY'), 0.0);
          gl.uniform1f(u('u_vizIsViz'), 0.0);
          gl.uniform1f(u('u_vizHidden'), 0.0);
          gl.drawArrays(gl.TRIANGLES, 0, 3);
          gl.enable(gl.BLEND);
          gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
        }
        gl.activeTexture(gl.TEXTURE0);
        gl.bindTexture(gl.TEXTURE_2D, mTex);
        gl.uniform1i(u('u_mediaTex'), 0);
        gl.uniform1f(u('u_blackCut'), slot.blackCut ?? 0.0);
        gl.uniform1f(u('u_gain'), slot.gain ?? 1.0);
        gl.uniform1f(u('u_hueShift'), slot.hueShift ?? 0.0);
        gl.uniform1f(u('u_audioBass'), this.state.audio.bass);
        gl.uniform1f(u('u_mediaFlipY'), 1.0);
        const isVizSlot = slot.mediaType === 'viz';
        const vizFxVal = isVizSlot ? this._evalLayerFx(this._vizFx, performance.now()) : { forceVisible: false, alpha: 1, scale: 1, offsetPxX: 0, offsetPxY: 0, flash: 0, glitch: 0, blur: 0 };
        gl.uniform1f(u('u_vizIsViz'), isVizSlot ? 1.0 : 0.0);
        gl.uniform1f(u('u_vizHidden'), (isVizSlot && this._vizHidden && !vizFxVal.forceVisible) ? 1.0 : 0.0);
        gl.uniform1f(u('u_vizFxAlpha'), vizFxVal.alpha);
        gl.uniform1f(u('u_vizFxScale'), vizFxVal.scale);
        gl.uniform2f(u('u_vizFxOffset'), vizFxVal.offsetPxX / Math.max(1, this.width), vizFxVal.offsetPxY / Math.max(1, this.height));
        gl.uniform1f(u('u_vizFxFlash'), vizFxVal.flash);
        gl.uniform1f(u('u_vizFxGlitch'), vizFxVal.glitch);
        gl.uniform1f(u('u_vizFxBlur'), vizFxVal.blur);
        gl.drawArrays(gl.TRIANGLES, 0, 3);
        if (slotName === 'FX' && slot.mediaType === 'text' && inputTex) {
          gl.disable(gl.BLEND);
        }
        return;
      }

      if (!slot.prog) {
        gl.clearColor(0, 0, 0, 0);
        gl.clear(gl.COLOR_BUFFER_BIT);
        return;
      }
      if (!Number.isFinite(slot.time)) slot.time = 0;
      slot.time += dt * (slot.speed ?? 1.0);
      gl.useProgram(slot.prog);
      const u = (n) => gl.getUniformLocation(slot.prog, n);
      gl.uniform2f(u('u_resolution'), fboW, fboH);
      gl.uniform1f(u('u_time'), slot.time);
      gl.uniform1f(u('u_deltaTime'), dt);
      gl.uniform1i(u('u_frame'), this._frame);
      gl.uniform1f(u('bpm'), this.state.bpm);
      gl.uniform1f(u('phase'), beatPhase);
      gl.uniform1f(u('audioVolume'), this.state.audio.volume);
      gl.uniform1f(u('audioBass'), this.state.audio.bass);
      gl.uniform1f(u('audioMed'), this.state.audio.mid);
      gl.uniform1f(u('audioHigh'), this.state.audio.high);
      gl.uniform1f(u('u_blackCut'), slot.blackCut ?? 0.02);
      gl.uniform1f(u('u_gain'), slot.gain ?? 1.0);
      gl.uniform1f(u('u_hueShift'), slot.hueShift ?? 0.0);

      if (inputTex) {
        gl.activeTexture(gl.TEXTURE0);
        gl.bindTexture(gl.TEXTURE_2D, inputTex);
        gl.uniform1i(u('u_inputTex'), 0);
      }

      const au = this.state.audio;
      for (const p of slot.params) {
        const loc = u(p.name);
        if (!loc) continue;
        if (p.type === 'bool') {
          gl.uniform1i(loc, p.value ? 1 : 0);
        } else if (p.type === 'color') {
          const c = p.value || [0, 0.9, 1, 1];
          gl.uniform4f(loc, c[0], c[1], c[2], c[3] ?? 1);
        } else {
          let val = Number(p.value);
          const nl = p.name.toLowerCase();
          if (nl === 'uaudiolow' || nl === 'uaudiosub' || nl === 'audiobass') val = Math.max(val, au.bass);
          else if (nl === 'uaudiomid' || nl === 'audiomed') val = Math.max(val, au.mid);
          else if (nl === 'uaudiohigh' || nl === 'audiohigh') val = Math.max(val, au.high);
          else if (nl === 'uaudiofft' || nl === 'uaudio' || nl === 'audiopulse') val = Math.max(val, au.volume);
          gl.uniform1f(loc, val);
        }
      }

      gl.drawArrays(gl.TRIANGLES, 0, 3);
    }

    _getLoc(prog, name) {
      if (!prog) return null;
      if (!prog._locCache) prog._locCache = new Map();
      if (prog._locCache.has(name)) return prog._locCache.get(name);
      const loc = this.gl.getUniformLocation(prog, name);
      prog._locCache.set(name, loc);
      return loc;
    }

    _uploadLayerFxUniforms(prog, prefix, fx) {
      const gl = this.gl;
      const f = fx || DEFAULT_LAYER_FX;
      const active = isLayerFxActive(f);
      gl.uniform1f(this._getLoc(prog, `${prefix}_active`), active ? 1.0 : 0.0);
      if (!active) return;
      gl.uniform1f(this._getLoc(prog, `${prefix}_scale`), Number(f.scale ?? 1.0));
      gl.uniform1f(this._getLoc(prog, `${prefix}_rotate`), Number(f.rotate ?? 0.0));
      gl.uniform2f(this._getLoc(prog, `${prefix}_pos`), Number(f.posX ?? 0.0), Number(f.posY ?? 0.0));
      gl.uniform2f(this._getLoc(prog, `${prefix}_mirror`), f.mirrorX ? 1.0 : 0.0, f.mirrorY ? 1.0 : 0.0);
      gl.uniform2f(this._getLoc(prog, `${prefix}_kaleidoCfg`), Number(f.kaleido ?? 0), Number(f.kaleidoAngle ?? 0.0));
      gl.uniform1f(this._getLoc(prog, `${prefix}_polKaleido`), Number(f.polKaleido ?? 0.0));
      gl.uniform1f(this._getLoc(prog, `${prefix}_polSplits`), Number(f.polSplits ?? 6));
      const vw = Number(f.videoWall ?? 1);
      const wc = Number(f.wallCols ?? vw);
      const wr = Number(f.wallRows ?? vw);
      gl.uniform2f(this._getLoc(prog, `${prefix}_wallCfg`), wc, wr);
      gl.uniform1f(this._getLoc(prog, `${prefix}_wallFlip`), f.wallFlip ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(prog, `${prefix}_glitch`), Number(f.glitch ?? 0.0));
      gl.uniform3f(this._getLoc(prog, `${prefix}_glitchCfg`), Number(f.glitchBlock ?? 0.5), Number(f.glitchRate ?? 0.5), Number(f.glitchColor ?? 0.5));
      gl.uniform1f(this._getLoc(prog, `${prefix}_glow`), Number(f.glow ?? 0.0));
      const orderLoc = this._getLoc(prog, `${prefix}_order[0]`) || this._getLoc(prog, `${prefix}_order`);
      if (orderLoc) gl.uniform1iv(orderLoc, fxOrderToIntArray(f.fxOrder));
    }

    _applyFeedbackPass(sourceTex) {
      const gl = this.gl;
      const mfx = this.state.masterFx;
      if (!(mfx.feedback > 0.005) || !this.fboFb[0] || !this.fboFb[1]) return sourceTex;
      const prevFbo = this.fboFb[this._fbIdx];
      const nextFbo = this.fboFb[1 - this._fbIdx];
      gl.bindFramebuffer(gl.FRAMEBUFFER, nextFbo.fbo);
      gl.viewport(0, 0, this.width, this.height);
      gl.useProgram(this.progFeedback);
      const uf = (n) => this._getLoc(this.progFeedback, n);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, sourceTex); gl.uniform1i(uf('u_curTex'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, prevFbo.tex); gl.uniform1i(uf('u_prevTex'), 1);
      gl.uniform1f(uf('u_feedback'), mfx.feedback);
      gl.uniform1f(uf('u_fbZoom'), mfx.fbZoom);
      gl.uniform1f(uf('u_fbRot'), mfx.fbRot);
      gl.drawArrays(gl.TRIANGLES, 0, 3);
      this._fbIdx = 1 - this._fbIdx;
      return nextFbo.tex;
    }

    _clearFeedbackBuffers() {
      const gl = this.gl;
      for (const fb of this.fboFb) {
        if (!fb) continue;
        gl.bindFramebuffer(gl.FRAMEBUFFER, fb.fbo);
        gl.viewport(0, 0, this.width, this.height);
        gl.clearColor(0, 0, 0, 0);
        gl.clear(gl.COLOR_BUFFER_BIT);
      }
    }

    render(now) {
      const gl = this.gl;
      const dt = Math.min(0.05, Math.max(0.001, (now - this._lastNow) * 0.001));
      this._lastNow = now;
      this._masterTime += dt;
      this._frame++;

      this._fpsFrames++;
      if (now - this._fpsLast >= 500) {
        this.fps = Math.round((this._fpsFrames * 1000) / (now - this._fpsLast));
        this._fpsFrames = 0;
        this._fpsLast = now;
      }

      const beatPhase = (this._masterTime * (this.state.bpm / 60)) % 1.0;

      // 1. Render Deck A & Deck B into FBOs with Deck Culling (skip hidden/empty/crossfaded-out decks)
      const hasRawA = Boolean(this.slots.A.prog || this.slots.A.mediaType);
      const hasRawB = Boolean(this.slots.B.prog || this.slots.B.mediaType);
      const opA = this.slots.A.opacity ?? 1.0;
      const opB = this.slots.B.opacity ?? 1.0;
      const mix = this.state.mix ?? 0.0;
      const isCrossfadeOnly = this.state.blendMode === 0 && !this.state.lumaKeyB;
      const renderB = hasRawB && opB > 0.001 && !(isCrossfadeOnly && mix <= 0.001);
      const renderA = hasRawA && opA > 0.001 && !(isCrossfadeOnly && renderB && mix >= 0.999);

      if (renderA) {
        this._drawSlot('A', this.slots.A, this.fboA, null, dt, beatPhase);
      }
      if (renderB) {
        this._drawSlot('B', this.slots.B, this.fboB, null, dt, beatPhase);
      }

      const hasA = renderA;
      const hasB = renderB;

      const mfx = this.state.masterFx;
      const trailTarget = ['MASTER', 'A', 'B', 'FL'].includes(mfx.trailTarget) ? mfx.trailTarget : 'MASTER';
      if (this._lastTrailTarget !== trailTarget) {
        this._lastTrailTarget = trailTarget;
        this._clearFeedbackBuffers();
      }

      let texA = this.fboA.tex;
      let texB = this.fboB.tex;
      if (mfx.feedback > 0.005) {
        if (trailTarget === 'A' && hasA) texA = this._applyFeedbackPass(this.fboA.tex);
        else if (trailTarget === 'B' && hasB) texB = this._applyFeedbackPass(this.fboB.tex);
      }

      // 2. Composite Pass (Deck A + Deck B -> fboMix)
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.fboMix.fbo);
      gl.viewport(0, 0, this.width, this.height);
      gl.useProgram(this.progComposite);
      const uc = (n) => this._getLoc(this.progComposite, n);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, texA); gl.uniform1i(uc('u_texA'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, texB); gl.uniform1i(uc('u_texB'), 1);
      gl.uniform1f(uc('u_hasA'), hasA ? 1.0 : 0.0);
      gl.uniform1f(uc('u_hasB'), hasB ? 1.0 : 0.0);
      gl.uniform1f(uc('u_opacityA'), this.slots.A.opacity);
      gl.uniform1f(uc('u_opacityB'), this.slots.B.opacity);
      gl.uniform1f(uc('u_mix'), this.state.mix);
      gl.uniform1i(uc('u_blendMode'), this.state.blendMode);
      gl.uniform1f(uc('u_lumaKeyB'), this.state.lumaKeyB ? 1.0 : 0.0);
      gl.uniform1f(uc('u_transparent'), this.state.transparent ? 1.0 : 0.0);
      gl.uniform1f(uc('u_audioBass'), this.state.audio.bass);
      gl.uniform1f(uc('u_audioHigh'), this.state.audio.high);
      gl.uniform1f(uc('u_time'), this._masterTime);
      const lfx = this.state.layerFx || {};
      this._uploadLayerFxUniforms(this.progComposite, 'u_fxA', lfx.A);
      this._uploadLayerFxUniforms(this.progComposite, 'u_fxB', lfx.B);
      gl.drawArrays(gl.TRIANGLES, 0, 3);

      // 2.5 Optional Optical Feedback Trail Pass (MASTER target)
      let bgSourceTex = this.fboMix.tex;
      if (mfx.feedback > 0.005 && trailTarget === 'MASTER') {
        bgSourceTex = this._applyFeedbackPass(this.fboMix.tex);
      }

      // 3. Optional FX Shader Pass (bgSourceTex -> fboFx)
      const useFx = Boolean((this.slots.FX.prog || this.slots.FX.mediaType === 'text') && (this.slots.FX.mix > 0.001 || this.slots.FX.mediaType === 'text'));
      let fxOutTex = this.fboFx.tex;
      if (useFx) {
        this._drawSlot('FX', this.slots.FX, this.fboFx, bgSourceTex, dt, beatPhase);
        if (mfx.feedback > 0.005 && trailTarget === 'FL') {
          fxOutTex = this._applyFeedbackPass(this.fboFx.tex);
        }
      }

      // 4. Update Text, Logo, & Topmost Overlay Textures
      this._updateTextTextureIfNeeded();
      if (this.state.logo.dataUrl && this.state.logo.dataUrl !== this._logoLoadedUrl) {
        this.setLogoDataUrl(this.state.logo.dataUrl);
      }

      const ovSlot = this.slots.OVERLAY;
      const ovHasShader = Boolean(ovSlot && ovSlot.prog && this.fboOverlay);
      const ovIsTextGl = Boolean(ovSlot && ovSlot.mediaType === 'text' && ovSlot.textData && this.fboOverlay);
      const ovActive = Boolean(ovSlot && (ovSlot.mediaType || ovHasShader));
      if (ovHasShader) {
        this._drawSlot('OVERLAY', ovSlot, this.fboOverlay, null, dt, beatPhase);
      } else if (ovIsTextGl) {
        this._renderSlotTextGl('OVERLAY', ovSlot, this.fboOverlay, null);
      } else if (ovActive) {
        const oTex = this.mediaTex.OVERLAY;
        if (ovSlot.mediaType === 'video' && ovSlot.mediaEl && ovSlot.mediaEl.readyState >= 2) {
          gl.bindTexture(gl.TEXTURE_2D, oTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, ovSlot.mediaEl);
        } else if (ovSlot.mediaType === 'viz' && this.audioViz.OVERLAY) {
          const vCan = this.audioViz.OVERLAY.draw(ovSlot.vizMode, this.freqBins, this.state.audio, this.state.bpm, this._masterTime);
          gl.bindTexture(gl.TEXTURE_2D, oTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, vCan);
        } else if (ovSlot.mediaType === 'text' && ovSlot.textData) {
          this._updateSlotTextTexture('OVERLAY', ovSlot, false);
        }
      }

      let transActive = false;
      let transProgress = 0;
      if (this.transition.active && this.fboTransOld && this.fboTransNew) {
        if (this.transition.manual) {
          transActive = true;
          transProgress = Math.max(0, Math.min(1, this.transition.progress));
        } else {
          const rawT = Math.max(0, Math.min(1, (now - this.transition.startTime) / Math.max(1, this.transition.durationMs)));
          if (rawT >= 1) {
            this.transition.active = false;
          } else {
            transActive = true;
            transProgress = 0.5 - 0.5 * Math.cos(Math.PI * rawT);
          }
        }
      }

      gl.bindFramebuffer(gl.FRAMEBUFFER, transActive ? this.fboTransNew.fbo : null);
      gl.viewport(0, 0, this.width, this.height);
      gl.clearColor(0, 0, 0, this.state.transparent ? 0 : 1);
      gl.clear(gl.COLOR_BUFFER_BIT);

      gl.useProgram(this.progMaster);
      const um = (n) => gl.getUniformLocation(this.progMaster, n);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, bgSourceTex); gl.uniform1i(um('u_bgTex'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, fxOutTex); gl.uniform1i(um('u_fxTex'), 1);
      this._uploadLayerFxUniforms(this.progMaster, 'u_fxFL', lfx.FL);
      gl.activeTexture(gl.TEXTURE2); gl.bindTexture(gl.TEXTURE_2D, this.textTex); gl.uniform1i(um('u_textTex'), 2);
      gl.activeTexture(gl.TEXTURE3); gl.bindTexture(gl.TEXTURE_2D, this.logoTex); gl.uniform1i(um('u_logoTex'), 3);
      const ovIsViz = Boolean(ovSlot && ovSlot.mediaType === 'viz');
      const ovIsText = Boolean(ovSlot && ovSlot.mediaType === 'text');
      const vizFxVal = this._evalLayerFx(this._vizFx, now);
      const ovVisible = ovActive && (!ovIsViz || !this._vizHidden || vizFxVal.forceVisible);
      this._uploadLayerFxUniforms(this.progMaster, 'u_fxOVL', lfx.OVL);
      const ovUseFbo = ovHasShader || ovIsTextGl;
      gl.activeTexture(gl.TEXTURE4); gl.bindTexture(gl.TEXTURE_2D, ovUseFbo ? this.fboOverlay.tex : this.mediaTex.OVERLAY); gl.uniform1i(um('u_overlayTex'), 4);
      gl.uniform1f(um('u_overlayEnabled'), ovVisible ? 1.0 : 0.0);
      gl.uniform1f(um('u_overlayOpacity'), ovSlot ? ovSlot.opacity : 0.85);
      gl.uniform1f(um('u_overlayIsViz'), ovIsViz ? 1.0 : 0.0);
      gl.uniform1f(um('u_overlayIsText'), ovIsText ? 1.0 : 0.0);
      gl.uniform1f(um('u_overlayFlipY'), ovUseFbo ? 0.0 : 1.0);
      gl.uniform1f(um('u_vizFxAlpha'), vizFxVal.alpha);
      gl.uniform1f(um('u_vizFxScale'), vizFxVal.scale);
      gl.uniform2f(um('u_vizFxOffset'), vizFxVal.offsetPxX / Math.max(1, this.width), vizFxVal.offsetPxY / Math.max(1, this.height));
      gl.uniform1f(um('u_vizFxFlash'), vizFxVal.flash);
      gl.uniform1f(um('u_vizFxGlitch'), vizFxVal.glitch);
      gl.uniform1f(um('u_vizFxBlur'), vizFxVal.blur);
      gl.uniform1f(um('u_tonemap'), this.state.tonemap ? 1.0 : 0.0);
      gl.uniform2f(um('u_resolution'), this.width, this.height);
      gl.uniform1f(um('u_time'), this._masterTime);
      gl.uniform1f(um('u_useFx'), useFx ? 1.0 : 0.0);
      gl.uniform1f(um('u_fxMix'), this.slots.FX.mix);
      gl.uniform1f(um('u_transparent'), this.state.transparent ? 1.0 : 0.0);
      gl.uniform1f(um('u_audioBass'), this.state.audio.bass);
      gl.uniform1f(um('u_audioHigh'), this.state.audio.high);

      // Master Post-FX & Calibration
      gl.uniform1f(um('u_kaleido'), mfx.kaleido);
      gl.uniform1f(um('u_mirrorX'), mfx.mirrorX ? 1.0 : 0.0);
      gl.uniform1f(um('u_mirrorY'), mfx.mirrorY ? 1.0 : 0.0);
      gl.uniform1f(um('u_pixelate'), mfx.pixelate);
      gl.uniform1f(um('u_scanlines'), mfx.scanlines);
      gl.uniform1f(um('u_vignette'), mfx.vignette);
      gl.uniform1f(um('u_brightness'), mfx.brightness);
      gl.uniform1f(um('u_contrast'), mfx.contrast);
      gl.uniform1f(um('u_saturation'), mfx.saturation);
      gl.uniform1f(um('u_masterHue'), mfx.masterHue);
      const mfxSc = mfx.scopes || {};
      gl.uniform1f(um('u_mfxScopeKaleido'), mfxSc.kaleido === 'ALL' ? 1.0 : 0.0);
      gl.uniform1f(um('u_mfxScopePixelate'), mfxSc.pixelate === 'ALL' ? 1.0 : 0.0);
      gl.uniform1f(um('u_mfxScopeScanlines'), mfxSc.scanlines === 'BG' ? 0.0 : 1.0);
      gl.uniform1f(um('u_mfxScopeVignette'), mfxSc.vignette === 'BG' ? 0.0 : 1.0);

      // DJ Logo Layer
      const logoFxVal = this._evalLayerFx(this._logoFx, now);
      const lg = this.state.logo;
      const logoLoopVal = this._evalBpmMicroLoop(lg.bpmLoop, this._masterTime * (this.state.bpm / 60));
      gl.uniform1f(um('u_logoEnabled'), (lg.enabled || logoFxVal.forceVisible) ? 1.0 : 0.0);
      gl.uniform1f(um('u_logoOpacity'), lg.opacity);
      gl.uniform1f(um('u_logoScale'), lg.scale);
      gl.uniform1f(um('u_logoX'), lg.x);
      gl.uniform1f(um('u_logoY'), lg.y);
      gl.uniform1i(um('u_logoMotion'), lg.motion | 0);
      gl.uniform1f(um('u_logoGlow'), lg.glow);
      gl.uniform1f(um('u_logoAdd'), lg.addBlend ? 1.0 : 0.0);
      gl.uniform1i(um('u_logoFit'), (lg.fit ?? 0) | 0);
      gl.uniform2f(um('u_logoSize'), this._logoNaturalSize.w || 1, this._logoNaturalSize.h || 1);
      const lkc = hexToRgb01(lg.keyColor || '#00ff00');
      gl.uniform1i(um('u_logoKeyMode'), (lg.keyMode ?? 0) | 0);
      gl.uniform3f(um('u_logoKeyColor'), lkc[0], lkc[1], lkc[2]);
      gl.uniform1f(um('u_logoKeyThreshold'), lg.keyThreshold ?? 0.12);
      gl.uniform1f(um('u_logoKeySoftness'), lg.keySoftness ?? 0.10);
      gl.uniform1f(um('u_logoFxAlpha'), logoFxVal.alpha * logoLoopVal.alpha);
      gl.uniform1f(um('u_logoFxScale'), logoFxVal.scale * logoLoopVal.scale);
      gl.uniform2f(um('u_logoFxOffset'), logoFxVal.offsetPxX / Math.max(1, this.width), (logoFxVal.offsetPxY + logoLoopVal.offsetY) / Math.max(1, this.height));
      gl.uniform1f(um('u_logoFxFlash'), Math.max(logoFxVal.flash, logoLoopVal.flash));
      gl.uniform1f(um('u_logoFxGlitch'), logoFxVal.glitch);
      gl.uniform1f(um('u_logoFxBlur'), logoFxVal.blur);

      const pf = this.state.perf;
      gl.uniform1f(um('u_blackout'), pf.blackout ? 1.0 : 0.0);
      gl.uniform1f(um('u_flash'), pf.flash);
      gl.uniform1f(um('u_strobe'), pf.strobe ? 1.0 : 0.0);
      gl.uniform1f(um('u_invert'), pf.invert ? 1.0 : 0.0);
      gl.uniform1f(um('u_masterGlitch'), pf.glitch);
      gl.uniform1f(um('u_masterChroma'), pf.chroma);
      if (pf.flash > 0.001) pf.flash = Math.max(0, pf.flash - dt * 3.5);

      const textFxVal = this._evalLayerFx(this._textFx, now);
      const tc = this.state.text;
      const textLoopVal = this._evalBpmMicroLoop(tc.bpmLoop, this._masterTime * (this.state.bpm / 60));
      const mc = hexToRgb01(tc.mainColor);
      const ac = hexToRgb01(tc.accentColor);
      gl.uniform1f(um('u_textEnabled'), (tc.enabled || textFxVal.forceVisible) ? 1.0 : 0.0);
      gl.uniform1f(um('u_textOpacity'), tc.opacity);
      gl.uniform1i(um('u_textStyle'), tc.style | 0);
      gl.uniform1i(um('u_textMotion'), tc.motion | 0);
      gl.uniform3f(um('u_textMain'), mc[0], mc[1], mc[2]);
      gl.uniform3f(um('u_textAccent'), ac[0], ac[1], ac[2]);
      gl.uniform1f(um('u_textExtrude'), tc.extrude);
      gl.uniform1f(um('u_textGodRays'), tc.godRays);
      gl.uniform1f(um('u_textChroma'), tc.chroma);
      gl.uniform1f(um('u_textBloom'), tc.bloom);
      gl.uniform1f(um('u_textGlitch'), tc.glitch);
      gl.uniform1f(um('u_textTiltX'), tc.tiltX);
      gl.uniform1f(um('u_textTiltY'), tc.tiltY);
      gl.uniform1f(um('u_textSpeed'), tc.speed);
      gl.uniform1f(um('u_textAmp'), tc.amp);
      gl.uniform1f(um('u_textOutline'), tc.outline);
      gl.uniform1f(um('u_textAudio'), tc.audioReact);
      gl.uniform1f(um('u_textFxAlpha'), textFxVal.alpha * textLoopVal.alpha);
      gl.uniform1f(um('u_textFxScale'), textFxVal.scale * textLoopVal.scale);
      const textRefScale = Math.max(1, this.height) / 720.0;
      gl.uniform2f(um('u_textFxOffset'), (textFxVal.offsetPxX * textRefScale) / Math.max(1, this.width), ((textFxVal.offsetPxY + textLoopVal.offsetY) * textRefScale) / Math.max(1, this.height));
      gl.uniform1f(um('u_textFxFlash'), Math.max(textFxVal.flash, textLoopVal.flash));
      gl.uniform1f(um('u_textFxGlitch'), textFxVal.glitch);
      gl.uniform1f(um('u_textFxBlur'), textFxVal.blur);
      gl.uniform1f(um('u_commonGlitch'), Math.max(0, Number(tc.commonGlitch) || 0));

      gl.drawArrays(gl.TRIANGLES, 0, 3);

      if (transActive) {
        gl.bindFramebuffer(gl.FRAMEBUFFER, null);
        gl.viewport(0, 0, this.width, this.height);
        if (this.state.transparent) {
          gl.clearColor(0, 0, 0, 0);
          gl.clear(gl.COLOR_BUFFER_BIT);
        }
        const progTr = this.progTransition;
        gl.useProgram(progTr);
        gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, this.fboTransOld.tex); gl.uniform1i(this._getLoc(progTr, 'u_texOld'), 0);
        gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, this.fboTransNew.tex); gl.uniform1i(this._getLoc(progTr, 'u_texNew'), 1);
        gl.uniform1f(this._getLoc(progTr, 'u_progress'), transProgress);
        gl.uniform1i(this._getLoc(progTr, 'u_mode'), this.transition.mode | 0);
        gl.uniform2f(this._getLoc(progTr, 'u_resolution'), this.width, this.height);
        gl.uniform1f(this._getLoc(progTr, 'u_time'), this._masterTime);
        gl.drawArrays(gl.TRIANGLES, 0, 3);
      }
    }

    exportStateSnapshot() {
      const slotSnap = (s) => ({
        id: s.id,
        file: s.file || null,
        vizMode: s.vizMode || null,
        displayName: s.displayName || '',
        mediaType: s.mediaType || null,
        textData: s.textData ? JSON.parse(JSON.stringify(s.textData)) : null,
        rawSource: (!s.file && s.rawSource) ? s.rawSource : null,
        speed: s.speed,
        opacity: s.opacity,
        mix: s.mix,
        blackCut: s.blackCut,
        gain: s.gain,
        hueShift: s.hueShift,
        params: Object.fromEntries((s.params || []).map((p) => [p.name, p.value])),
      });
      return {
        slots: { A: slotSnap(this.slots.A), B: slotSnap(this.slots.B), FX: slotSnap(this.slots.FX), OVERLAY: this.slots.OVERLAY ? slotSnap(this.slots.OVERLAY) : null },
        state: JSON.parse(JSON.stringify(this.state)),
      };
    }

    async applyStateSnapshot(snap) {
      if (!snap) return;
      if (snap.state) {
        const s = snap.state;
        for (const k of ['blendMode', 'mix', 'lumaKeyB', 'transparent', 'bpm']) {
          if (s[k] !== undefined) this.state[k] = s[k];
        }
        if (s.text) {
          Object.assign(this.state.text, s.text);
          this._textDirty = true;
        }
        if (s.perf) Object.assign(this.state.perf, s.perf);
        if (s.audio) Object.assign(this.state.audio, s.audio);
        if (s.masterFx) {
          Object.assign(this.state.masterFx, s.masterFx);
          if (!['MASTER', 'A', 'B', 'FL'].includes(this.state.masterFx.trailTarget)) {
            this.state.masterFx.trailTarget = 'MASTER';
          }
        }
        if (s.layerFx && typeof s.layerFx === 'object') {
          for (const k of ['A', 'B', 'FL', 'OVL']) {
            if (s.layerFx[k]) this.state.layerFx[k] = normalizeLayerFx(s.layerFx[k]);
          }
        }
        if (s.logo) Object.assign(this.state.logo, s.logo);
        if (s.mapping) Object.assign(this.state.mapping, s.mapping);
      }
      if (snap.slots) {
        for (const k of ['A', 'B', 'FX', 'OVERLAY']) {
          const ss = snap.slots[k];
          if (!ss || !this.slots[k]) continue;
          const slot = this.slots[k];
          slot.speed = ss.speed ?? slot.speed;
          slot.opacity = ss.opacity ?? slot.opacity;
          if (k === 'FX') slot.mix = ss.mix ?? slot.mix;
          slot.blackCut = ss.blackCut ?? slot.blackCut;
          slot.gain = ss.gain ?? slot.gain;
          slot.hueShift = ss.hueShift ?? slot.hueShift;
          if (ss.displayName !== undefined) slot.displayName = ss.displayName || '';
          if (ss.id !== slot.id || (ss.rawSource && ss.rawSource !== slot.rawSource) || ss.mediaType === 'text') {
            if (ss.mediaType === 'text' && ss.textData) {
              this.setMediaSource(k, { type: 'text', id: ss.id, displayName: ss.displayName || '', textData: ss.textData, opacity: ss.opacity });
            } else if (ss.vizMode) {
              await this.loadShader(k, { id: ss.id, vizMode: ss.vizMode });
            } else if (ss.rawSource) {
              try { this.compileCustomSource(k, ss.rawSource, ss.id); } catch (e) {}
            } else {
              await this.loadShader(k, ss.file ? { id: ss.id, file: ss.file } : null, ss.params);
            }
          } else if (ss.params) {
            for (const p of slot.params) {
              if (Object.prototype.hasOwnProperty.call(ss.params, p.name)) p.value = ss.params[p.name];
            }
          }
        }
      }
    }
  }

  // IndexedDB Blob Cache for Shader Thumbnails (max 800 entries, LRU eviction)
  class ThumbCacheDB {
    constructor() {
      this.dbName = 'kiwami_vj_deck_thumbs_v1';
      this.storeName = 'thumbs';
      this.maxEntries = 800;
      this.dbPromise = null;
    }

    _open() {
      if (this.dbPromise) return this.dbPromise;
      if (typeof indexedDB === 'undefined') {
        this.dbPromise = Promise.resolve(null);
        return this.dbPromise;
      }
      this.dbPromise = new Promise((resolve) => {
        try {
          const req = indexedDB.open(this.dbName, 1);
          req.onupgradeneeded = () => {
            const db = req.result;
            if (!db.objectStoreNames.contains(this.storeName)) {
              const store = db.createObjectStore(this.storeName, { keyPath: 'id' });
              store.createIndex('lastAccessed', 'lastAccessed', { unique: false });
            }
          };
          req.onsuccess = () => resolve(req.result);
          req.onerror = () => resolve(null);
        } catch (_) {
          resolve(null);
        }
      });
      return this.dbPromise;
    }

    async get(id, expectedVersion) {
      const db = await this._open();
      if (!db || !id) return null;
      return new Promise((resolve) => {
        try {
          const tx = db.transaction(this.storeName, 'readwrite');
          const store = tx.objectStore(this.storeName);
          const req = store.get(id);
          req.onsuccess = () => {
            const rec = req.result;
            if (!rec || !rec.blob || (expectedVersion && rec.version !== expectedVersion)) {
              resolve(null);
              return;
            }
            rec.lastAccessed = Date.now();
            try { store.put(rec); } catch (_) {}
            resolve(rec.blob);
          };
          req.onerror = () => resolve(null);
        } catch (_) {
          resolve(null);
        }
      });
    }

    async put(id, blob, version) {
      const db = await this._open();
      if (!db || !id || !blob) return;
      await new Promise((resolve) => {
        try {
          const tx = db.transaction(this.storeName, 'readwrite');
          const store = tx.objectStore(this.storeName);
          const now = Date.now();
          store.put({ id, blob, version: version || '', updatedAt: now, lastAccessed: now });
          tx.oncomplete = () => resolve();
          tx.onerror = () => resolve();
        } catch (_) {
          resolve();
        }
      });
      this._pruneIfNeeded(db);
    }

    _pruneIfNeeded(db) {
      try {
        const tx = db.transaction(this.storeName, 'readwrite');
        const store = tx.objectStore(this.storeName);
        const countReq = store.count();
        countReq.onsuccess = () => {
          const excess = countReq.result - this.maxEntries;
          if (excess <= 0) return;
          const idx = store.index('lastAccessed');
          let deleted = 0;
          const curReq = idx.openCursor();
          curReq.onsuccess = () => {
            const cursor = curReq.result;
            if (!cursor || deleted >= excess) return;
            cursor.delete();
            deleted += 1;
            cursor.continue();
          };
        };
      } catch (_) {}
    }
  }

  // Background Thumbnail Renderer:
  // 1st choice: Dedicated Web Worker + OffscreenCanvas (single WebGL2 context, WebP/JPEG Blob)
  // Fallback: Main-thread cooperative single WebGL2 context + toBlob/ObjectURL
  class ThumbnailRenderer {
    constructor() {
      this.cache = new Map(); // id -> ObjectURL (or dataURL fallback)
      this.maxMemoryUrls = 1500;
      this.db = new ThumbCacheDB();
      this.failed = new Set();
      this.retries = new Map();
      this.inFlight = new Map(); // id -> Promise<string|null>

      // Worker state
      this._worker = null;
      this._workerReady = null; // Promise<boolean>
      this._workerJobSeq = 0;
      this._workerPending = new Map();

      // Lazy main-thread fallback GL (created only if Worker+OffscreenCanvas unavailable)
      this.canvas = null;
      this.gl = null;
      this.vao = null;
      this._vs = null;
    }

    _storeUrl(id, url) {
      if (!url) return null;
      if (this.cache.has(id)) {
        const prev = this.cache.get(id);
        if (prev && prev !== url && prev.startsWith('blob:')) {
          try { URL.revokeObjectURL(prev); } catch (_) {}
        }
        this.cache.delete(id);
      }
      this.cache.set(id, url);
      while (this.cache.size > this.maxMemoryUrls) {
        const oldestKey = this.cache.keys().next().value;
        this.cache.delete(oldestKey);
      }
      return url;
    }

    _blobToUrl(id, blob) {
      if (!blob) return null;
      const url = URL.createObjectURL(blob);
      return this._storeUrl(id, url);
    }

    async getCached(item) {
      if (!item || !item.id) return null;
      if (this.cache.has(item.id)) {
        const url = this.cache.get(item.id);
        // Touch LRU order
        this.cache.delete(item.id);
        this.cache.set(item.id, url);
        return url;
      }
      const ver = item.file || '';
      const blob = await this.db.get(item.id, ver);
      if (blob) {
        return this._blobToUrl(item.id, blob);
      }
      return null;
    }

    _initWorker() {
      if (this._workerReady) return this._workerReady;
      if (typeof Worker === 'undefined' || typeof OffscreenCanvas === 'undefined' || location.protocol === 'file:') {
        this._workerReady = Promise.resolve(false);
        return this._workerReady;
      }
      this._workerReady = new Promise((resolve) => {
        let settled = false;
        const done = (ok) => {
          if (settled) return;
          settled = true;
          if (!ok && this._worker) {
            try { this._worker.terminate(); } catch (_) {}
            this._worker = null;
          }
          resolve(ok);
        };
        const timer = setTimeout(() => done(false), 2000);
        try {
          const worker = new Worker('thumb-worker.js');
          this._worker = worker;
          worker.onmessage = (ev) => {
            const msg = ev.data;
            if (!msg) return;
            if (msg.type === 'init-result') {
              clearTimeout(timer);
              done(Boolean(msg.ok));
              return;
            }
            if (msg.type === 'render-result') {
              const pending = this._workerPending.get(msg.jobId);
              if (pending) {
                this._workerPending.delete(msg.jobId);
                clearTimeout(pending.timer);
                pending.resolve(msg.ok ? msg.blob : null);
              }
            }
          };
          worker.onerror = () => {
            clearTimeout(timer);
            for (const p of this._workerPending.values()) {
              clearTimeout(p.timer);
              p.resolve(null);
            }
            this._workerPending.clear();
            done(false);
          };
          worker.postMessage({ type: 'init' });
        } catch (_) {
          clearTimeout(timer);
          done(false);
        }
      });
      return this._workerReady;
    }

    _renderViaWorker(item) {
      return new Promise((resolve) => {
        if (!this._worker) { resolve(null); return; }
        const jobId = ++this._workerJobSeq;
        const timer = setTimeout(() => {
          if (this._workerPending.has(jobId)) {
            this._workerPending.delete(jobId);
            resolve(null);
          }
        }, 3000);
        this._workerPending.set(jobId, { resolve, timer });
        try {
          this._worker.postMessage({
            type: 'render',
            jobId,
            item: { id: item.id, file: item.file, fx: Boolean(item.fx) },
          });
        } catch (_) {
          clearTimeout(timer);
          this._workerPending.delete(jobId);
          resolve(null);
        }
      });
    }

    _ensureFallbackGL() {
      if (this.gl) return true;
      try {
        this.canvas = document.createElement('canvas');
        this.canvas.width = 192;
        this.canvas.height = 108;
        this.gl = this.canvas.getContext('webgl2', { preserveDrawingBuffer: true, alpha: false, antialias: false });
        if (!this.gl) return false;
        this.vao = this.gl.createVertexArray();
        this.gl.bindVertexArray(this.vao);
        this._vs = this.gl.createShader(this.gl.VERTEX_SHADER);
        this.gl.shaderSource(this._vs, FULLSCREEN_VS);
        this.gl.compileShader(this._vs);
        if (!this.gl.getShaderParameter(this._vs, this.gl.COMPILE_STATUS)) {
          this.gl = null;
          return false;
        }
        return true;
      } catch (_) {
        this.gl = null;
        return false;
      }
    }

    _canvasToBlobFallback() {
      return new Promise((resolve) => {
        if (!this.canvas) { resolve(null); return; }
        if (typeof this.canvas.toBlob === 'function') {
          this.canvas.toBlob((b) => resolve(b || null), 'image/webp', 0.72);
        } else {
          resolve(null);
        }
      });
    }

    async _renderViaFallback(item) {
      if (!this._ensureFallbackGL() || !item || !item.file || item.fx) return null;
      const gl = this.gl;
      const controller = typeof AbortController !== 'undefined' ? new AbortController() : null;
      const timer = controller ? setTimeout(() => controller.abort(), 3000) : null;
      try {
        const resp = await fetch(item.file, controller ? { signal: controller.signal } : undefined);
        if (!resp.ok) return null;
        const src = await resp.text();
        const parsed = transpileISF(src, false);
        const fs = gl.createShader(gl.FRAGMENT_SHADER);
        gl.shaderSource(fs, parsed.glsl);
        gl.compileShader(fs);
        if (!gl.getShaderParameter(fs, gl.COMPILE_STATUS)) {
          gl.deleteShader(fs);
          return null;
        }
        const prog = gl.createProgram();
        gl.attachShader(prog, this._vs);
        gl.attachShader(prog, fs);
        gl.linkProgram(prog);
        gl.deleteShader(fs);
        if (!gl.getProgramParameter(prog, gl.LINK_STATUS)) {
          gl.deleteProgram(prog);
          return null;
        }

        gl.viewport(0, 0, 192, 108);
        gl.clearColor(0, 0, 0, 1);
        gl.clear(gl.COLOR_BUFFER_BIT);
        gl.useProgram(prog);
        const u = (n) => gl.getUniformLocation(prog, n);
        gl.uniform2f(u('u_resolution'), 192, 108);
        gl.uniform1f(u('u_time'), 2.4);
        gl.uniform1f(u('u_deltaTime'), 0.016);
        gl.uniform1i(u('u_frame'), 120);
        gl.uniform1f(u('bpm'), 138);
        gl.uniform1f(u('phase'), 0.25);
        gl.uniform1f(u('audioVolume'), 0.5);
        gl.uniform1f(u('audioBass'), 0.65);
        gl.uniform1f(u('audioMed'), 0.45);
        gl.uniform1f(u('audioHigh'), 0.4);
        gl.uniform1f(u('u_blackCut'), 0.01);
        gl.uniform1f(u('u_gain'), 1.1);
        gl.uniform1f(u('u_hueShift'), 0.0);
        for (const p of parsed.params) {
          const loc = u(p.name);
          if (!loc) continue;
          if (p.type === 'bool') gl.uniform1i(loc, p.value ? 1 : 0);
          else if (p.type === 'color') { const c = p.value || [0,0.9,1,1]; gl.uniform4f(loc, c[0], c[1], c[2], 1); }
          else gl.uniform1f(loc, Number(p.value));
        }
        gl.drawArrays(gl.TRIANGLES, 0, 3);
        gl.deleteProgram(prog);
        const blob = await this._canvasToBlobFallback();
        if (blob) return blob;
        return this.canvas.toDataURL('image/jpeg', 0.76);
      } catch (_) {
        return null;
      } finally {
        if (timer) clearTimeout(timer);
      }
    }

    async render(item) {
      if (!item || !item.id || !item.file || item.fx) return null;
      if (this.failed.has(item.id)) return null;

      const cached = await this.getCached(item);
      if (cached) return cached;

      if (this.inFlight.has(item.id)) return this.inFlight.get(item.id);

      const jobPromise = (async () => {
        try {
          const useWorker = await this._initWorker();
          let result = useWorker ? await this._renderViaWorker(item) : await this._renderViaFallback(item);
          if (!result) {
            const tries = (this.retries.get(item.id) || 0) + 1;
            this.retries.set(item.id, tries);
            if (tries >= 2) {
              this.failed.add(item.id);
              return null;
            }
            // Retry once
            result = useWorker ? await this._renderViaWorker(item) : await this._renderViaFallback(item);
            if (!result) {
              this.failed.add(item.id);
              return null;
            }
          }
          if (typeof result === 'string') {
            return this._storeUrl(item.id, result);
          }
          this.db.put(item.id, result, item.file || '');
          return this._blobToUrl(item.id, result);
        } finally {
          this.inFlight.delete(item.id);
        }
      })();

      this.inFlight.set(item.id, jobPromise);
      return jobPromise;
    }

    isUsingWorker() {
      return Boolean(this._worker);
    }
  }

  return { Engine, ThumbnailRenderer, transpileISF, DEFAULT_LAYER_FX, DEFAULT_FX_ORDER, createDefaultLayerFx, normalizeLayerFx, normalizeFxOrder, isFxOrderDefault, fxOrderToIntArray, isLayerFxActive, LAYER_FX_GLSL, FULLSCREEN_VS, MASTER_TEXT_FS };
})();
