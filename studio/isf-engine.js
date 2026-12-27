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

    void main() {
      vec4 a = (u_hasA > 0.5) ? texture(u_texA, v_uv) : vec4(0.0);
      vec4 b = (u_hasB > 0.5) ? texture(u_texB, v_uv) : vec4(0.0);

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
          vec3 warpedA = texture(u_texA, fract(v_uv + warpOff)).rgb * u_opacityA;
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
    uniform float u_mediaZoom;
    uniform float u_mediaPosX;
    uniform float u_mediaPosY;
    uniform float u_mediaRot;
    uniform float u_mediaPulse;
    uniform float u_mediaContrast;
    uniform float u_mediaSat;
    uniform float u_mediaRgbSplit;
    uniform float u_mediaMirror;
    uniform float u_mediaLumaKey;

    vec3 _vjHueRot(vec3 col, float shift) {
      if (abs(shift) < 0.001) return col;
      float a = shift * 6.2831853;
      float c = cos(a), s = sin(a);
      vec3 k = vec3(0.57735);
      return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
    }

    vec2 _applyMediaUv(vec2 uv) {
      vec2 p = uv - 0.5;
      if (u_mediaMirror >= 1.5) {
        p = abs(p);
      } else if (u_mediaMirror >= 0.5) {
        p.x = abs(p.x);
      }
      p -= vec2(u_mediaPosX, u_mediaPosY) * 0.5;
      float pulse = max(0.2, 1.0 - u_audioBass * u_mediaPulse);
      p /= max(0.15, u_mediaZoom);
      p *= pulse;
      if (abs(u_mediaRot) > 0.001) {
        float cr = cos(u_mediaRot), sr = sin(u_mediaRot);
        p = mat2(cr, -sr, sr, cr) * p;
      }
      vec2 outUv = p + 0.5;
      if (u_mediaFlipY > 0.5) outUv.y = 1.0 - outUv.y;
      return outUv;
    }

    void main() {
      vec2 uv = _applyMediaUv(v_uv);
      if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
        fragColor = vec4(0.0);
        return;
      }
      vec4 tex;
      if (u_mediaRgbSplit > 0.0005) {
        vec2 off = vec2(u_mediaRgbSplit * (1.0 + u_audioBass * 0.8), 0.0);
        float r = texture(u_mediaTex, clamp(uv + off, 0.0, 1.0)).r;
        vec4 gA = texture(u_mediaTex, uv);
        float b = texture(u_mediaTex, clamp(uv - off, 0.0, 1.0)).b;
        tex = vec4(r, gA.g, b, gA.a);
      } else {
        tex = texture(u_mediaTex, uv);
      }
      vec3 c = max(tex.rgb - vec3(u_blackCut), vec3(0.0)) / max(1.0 - u_blackCut, 0.001);
      c = (c - 0.5) * u_mediaContrast + 0.5;
      float luma = dot(c, vec3(0.299, 0.587, 0.114));
      c = mix(vec3(luma), c, u_mediaSat);
      c = _vjHueRot(c, u_hueShift) * u_gain;
      c = clamp(c, 0.0, 1.0);
      float a = tex.a;
      if (u_mediaLumaKey > 0.005) {
        float lk = smoothstep(u_mediaLumaKey * 0.5, u_mediaLumaKey + 0.06, dot(c, vec3(0.299, 0.587, 0.114)));
        a *= lk;
      }
      fragColor = vec4(c, a);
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

    // Fast GPU edge + soft glow approximation from text alpha texture
    void sampleTextMetrics(vec2 uv, out float aa, out float glow, out float edge, out vec2 grad) {
      vec2 px = 1.0 / max(u_resolution, vec2(1.0));
      aa = sampleText(uv);
      float r1 = 3.0, r2 = 10.0;
      float sL = sampleText(uv - vec2(px.x * r1, 0.0));
      float sR = sampleText(uv + vec2(px.x * r1, 0.0));
      float sD = sampleText(uv - vec2(0.0, px.y * r1));
      float sU = sampleText(uv + vec2(0.0, px.y * r1));
      grad = normalize(vec2(sL - sR, sD - sU) + vec2(1e-5));
      float ring1 = (sL + sR + sD + sU) * 0.25;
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
      edge = clamp(abs(ring1 - aa) * 2.8 + max(0.0, ring1 - aa) * 1.5, 0.0, 1.0);
      glow = clamp(ring1 * 0.55 + ring2 * 0.45 + ring3 * 0.35, 0.0, 1.0);
    }

    vec2 warpTextUV(vec2 uv, float t, float bass, float high) {
      vec2 p = uv - 0.5;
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

      if (u_textGlitch > 0.01) {
        float sl = floor((p.y + 0.5) * 36.0);
        float gT = step(1.0 - u_textGlitch * 0.55, hash21(vec2(sl, floor(t * 16.0))));
        p.x += (hash21(vec2(sl, floor(t * 24.0) + 11.7)) - 0.5) * 0.14 * u_textGlitch * gT;
      }
      return p * zoom + 0.5;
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
        float dm = smoothstep(0.46, 0.15, length(fract(uv * u_resolution / 7.0) - 0.5));
        return mix(M, A, 0.5 + 0.5 * sin(aspectUV.x * 8.0 - t * 4.0)) * dm * 1.55;
      }
      if (st == 15) {
        float arc = pow(ridged(aspectUV * 12.0 + vec2(t * 2.0, -t * 1.4)), 2.8);
        return mix(vec3(0.2, 0.45, 1.0), vec3(0.92, 0.98, 1.0), clamp(arc * 1.6, 0.0, 1.0)) * 1.35;
      }
      if (st == 16) return mix(M, vec3(0.5, 1.0, 0.8), 0.4) * (0.65 + 0.35 * cos(uv.y * u_resolution.y * 1.6));
      if (st == 17) {
        float s = (uv.y - 0.48) * 5.0;
        vec3 sky = mix(vec3(1.0, 0.25, 0.68), vec3(0.05, 0.15, 0.65), clamp(s, 0.0, 1.0));
        vec3 gnd = mix(vec3(1.0, 0.92, 0.38), vec3(0.14, 0.02, 0.32), clamp(-s, 0.0, 1.0));
        return mix(gnd, sky, smoothstep(-0.04, 0.04, s)) + vec3(1.0) * exp(-abs(s) * 12.0);
      }
      if (st == 18) {
        vec2 g = abs(fract(aspectUV * 18.0 + vec2(0.0, t * 0.6)) - 0.5);
        float w = 1.0 - smoothstep(0.04, 0.11, min(g.x, g.y));
        return mix(vec3(0.08, 0.16, 0.04), vec3(0.65, 1.0, 0.05), w) * 1.35 + vec3(0.0, 1.0, 0.85) * edge;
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
      vec2 uv = v_uv;

      // Master Symmetry / Mirror / Kaleidoscope / Pixelate on visual stage
      vec2 bgUV = uv;
      if (u_mirrorX > 0.5) bgUV.x = abs(bgUV.x - 0.5) + 0.5;
      if (u_mirrorY > 0.5) bgUV.y = abs(bgUV.y - 0.5) + 0.5;
      if (u_kaleido >= 2.0) {
        vec2 kp = bgUV - 0.5;
        float a = atan(kp.y, kp.x) + u_time * 0.12;
        float r = length(kp);
        float sec = 6.2831853 / floor(u_kaleido + 0.5);
        a = abs(mod(a, sec) - sec * 0.5);
        bgUV = clamp(vec2(cos(a), sin(a)) * r + 0.5, 0.0, 1.0);
      }
      if (u_pixelate > 0.01) {
        float blocks = mix(240.0, 18.0, u_pixelate);
        vec2 bRes = vec2(blocks, blocks * (u_resolution.y / max(1.0, u_resolution.x)));
        bgUV = (floor(bgUV * bRes) + 0.5) / bRes;
      }
      if (u_masterGlitch > 0.01) {
        float sl = floor(bgUV.y * 32.0);
        float tr = step(0.65, hash21(vec2(sl, floor(u_time * 18.0))));
        bgUV.x = fract(bgUV.x + (hash21(vec2(sl, floor(u_time * 24.0))) - 0.5) * 0.08 * u_masterGlitch * tr);
      }

      vec4 bg = texture(u_bgTex, bgUV);
      if (u_useFx > 0.5 && u_fxMix > 0.001) {
        vec4 fx = texture(u_fxTex, bgUV);
        bg = mix(bg, fx, u_fxMix);
      }

      if (u_masterChroma > 0.005) {
        float off = 0.014 * u_masterChroma;
        bg.r = texture(u_bgTex, clamp(bgUV + vec2(off, 0.0), 0.0, 1.0)).r;
        bg.b = texture(u_bgTex, clamp(bgUV - vec2(off, 0.0), 0.0, 1.0)).b;
      }

      vec3 col = bg.rgb;
      float alpha = (u_transparent > 0.5) ? bg.a : 1.0;

      // Render DJ Logo Overlay Layer (Layer L)
      if (u_logoEnabled > 0.5 && u_logoOpacity > 0.005) {
        float asp = u_resolution.x / max(1.0, u_resolution.y);
        vec2 lp = (uv - vec2(0.5 + u_logoX * 0.45, 0.5 + u_logoY * 0.45));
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
        float sc = max(0.05, u_logoScale);
        if (u_logoMotion == 1 || u_logoMotion == 4) sc *= (1.0 + u_audioBass * 0.24);
        float boxW = boxH * logoAsp * sc;
        boxH *= sc;
        if (u_logoMotion == 2) {
          float spin = cos(u_time * 1.6);
          lp.x /= max(0.06, abs(spin)) * sign(spin == 0.0 ? 1.0 : spin);
        }
        vec2 luv = vec2(lp.x / max(0.001, boxW) + 0.5, 0.5 - lp.y / max(0.001, boxH));
        if (luv.x >= 0.0 && luv.x <= 1.0 && luv.y >= 0.0 && luv.y <= 1.0) {
          vec4 lg = texture(u_logoTex, luv);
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
          float lA = lg.a * keyMask * u_logoOpacity;
          if (u_logoGlow > 0.01 || u_logoMotion == 4) {
            float gBoost = 1.0 + (u_logoGlow * 0.65) + (u_logoMotion == 4 ? u_audioBass * 0.9 : 0.0);
            lCol *= gBoost;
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
      if (u_textEnabled > 0.5 && u_textOpacity > 0.005) {
        float t = u_time * u_textSpeed;
        float bass = pow(clamp(u_audioBass, 0.0, 1.0), 2.0);
        float high = pow(clamp(u_audioHigh, 0.0, 1.0), 2.0);
        vec2 tUV = warpTextUV(uv, t, bass, high);
        vec2 aspectUV = tUV * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0);
        vec2 centerUV = (tUV - 0.5) * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0);

        float aa, glow, edge;
        vec2 grad;
        sampleTextMetrics(tUV, aa, glow, edge, grad);

        // 1. 3D Extruded Sidewalls (12-layer GPU march)
        vec3 extCol = vec3(0.0);
        float extA = 0.0;
        if (u_textExtrude > 0.01) {
          vec2 extDir = (tUV - 0.5) * (0.06 * u_textExtrude) + vec2(0.012, -0.018) * u_textExtrude;
          for (int k = 1; k <= 12; k++) {
            float fk = float(k) / 12.0;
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

        // 3. Volumetric Radial God-Rays (10 taps)
        vec3 rayC = vec3(0.0);
        float rayA = 0.0;
        if (u_textGodRays > 0.01) {
          vec2 rayVec = (tUV - 0.5) * (0.042 * (0.35 + u_textGodRays * 1.2 + bass * 0.8 * u_textAudio));
          float rSum = 0.0;
          for (int r = 1; r <= 10; r++) {
            float fr = float(r) / 10.0;
            rSum += sampleText(tUV - rayVec * fr * 4.2) * (1.0 - fr * 0.82);
          }
          rSum /= 4.4;
          vec3 tint = mix(u_textMain, u_textAccent, 0.5 + 0.5 * sin(atan(centerUV.y, centerUV.x) * 4.0 - t * 2.0));
          if (u_textStyle >= 50 || u_textStyle == 11 || u_textStyle == 43)
            tint = cosPal(length(centerUV) * 1.5 - t * 0.6, vec3(0.6), vec3(0.4), vec3(1.0), vec3(0.0, 0.33, 0.67));
          rayC = tint * rSum * (0.8 + u_textGodRays * 1.7 + bass * u_textAudio);
          rayA = clamp(rSum * u_textGodRays * 1.15, 0.0, 1.0);
        }

        // 4. Chromatic RGB Shockwave Blast
        vec3 chrC = vec3(0.0);
        float chrA = 0.0;
        float chrAmt = u_textChroma * 0.028 + bass * 0.016 * u_textAudio + high * 0.012 * u_textAudio;
        if (chrAmt > 0.0005 || u_textStyle == 10 || u_textStyle == 46) {
          float ca = max(chrAmt, (u_textStyle == 10 || u_textStyle == 46) ? 0.012 : 0.0);
          vec2 d = normalize(centerUV + vec2(1e-4)) * ca;
          float mR = sampleText(tUV + d);
          float mB = sampleText(tUV - d);
          chrC = vec3(mR, aa, mB);
          chrA = max(mR, max(aa, mB));
        }

        vec3 face = computeStyleColor(u_textStyle, tUV, aspectUV, centerUV, t, aa, edge, grad, bass);
        vec3 bloomC = mix(u_textAccent, u_textMain, 0.4) * glow * (0.35 + u_textBloom * 1.65 + bass * 0.9 * u_textAudio);
        vec3 outC = mix(u_textAccent, vec3(1.0), 0.45) * edge * (0.4 + u_textOutline * 1.8);

        vec3 tCol = echoC + rayC + bloomC;
        float tA = clamp(max(echoA, max(rayA, glow * u_textBloom * 0.9)), 0.0, 1.0);
        if (chrA > 0.01 && (u_textChroma > 0.01 || u_textStyle == 10 || u_textStyle == 46)) {
          tCol += chrC * (0.55 + u_textChroma * 0.9) * (1.0 - aa * 0.45);
          tA = max(tA, chrA * 0.85);
        }
        tCol = mix(tCol, extCol, extA * (1.0 - aa));
        tA = max(tA, extA);
        tCol = mix(tCol, face, aa) + outC;
        tA = clamp(max(tA, max(aa, edge * u_textOutline)), 0.0, 1.0);

        tCol = acesTone(tCol);
        float taEff = tA * u_textOpacity;
        if (u_transparent > 0.5) {
          float outA = clamp(alpha + taEff * (1.0 - alpha), 0.0, 1.0);
          col = (outA > 0.001) ? (col * alpha * (1.0 - taEff) + tCol * taEff) / outA : vec3(0.0);
          alpha = outA;
        } else {
          col = col * (1.0 - taEff * aa) + tCol * taEff;
        }
      }

      // Master Post-FX: Scanlines, Vignette, Color Grade
      if (u_scanlines > 0.01) {
        float scLine = 1.0 - u_scanlines * (0.45 * (0.5 + 0.5 * sin(uv.y * u_resolution.y * 1.4)));
        col *= scLine;
      }
      if (u_vignette > 0.01) {
        float vd = length((uv - 0.5) * vec2(u_resolution.x / max(1.0, u_resolution.y), 1.0));
        col *= smoothstep(1.25, 0.45, vd * (0.65 + u_vignette * 0.95));
      }
      col = masterHueRot(col, u_masterHue);
      float lumC = dot(col, vec3(0.2126, 0.7152, 0.0722));
      col = mix(vec3(lumC), col, u_saturation);
      col = (col - 0.5) * u_contrast + 0.5;
      col *= u_brightness;

      // Topmost External Source / Audio Viz Overlay
      if (u_overlayEnabled > 0.5 && u_overlayOpacity > 0.005) {
        vec4 ov = texture(u_overlayTex, vec2(uv.x, 1.0 - uv.y));
        float ovA = clamp(max(ov.a, max(ov.r, max(ov.g, ov.b))) * u_overlayOpacity, 0.0, 1.0);
        if (u_transparent > 0.5) {
          float outA = clamp(alpha + ovA * (1.0 - alpha), 0.0, 1.0);
          col = (outA > 0.001) ? (col * alpha * (1.0 - ovA) + ov.rgb * ovA) / outA : vec3(0.0);
          alpha = outA;
        } else {
          col = mix(col, col + ov.rgb, ovA);
        }
      }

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
    const hostReservedNames = new Set([
      'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
      'audioVolume', 'audioBass', 'audioMed', 'audioHigh', 'bpm', 'phase',
      'inputImage', 'inputTexture',
      'u_resolution', 'u_time', 'u_deltaTime', 'u_frame',
      'u_blackCut', 'u_gain', 'u_hueShift', 'u_inputTex',
      'isf_FragNormCoord', 'vv_FragNormCoord', 'fragColor', 'v_uv',
    ]);
    const seenInputNames = new Set();

    for (const inp of rawInputs) {
      const name = inp.NAME || inp.name;
      const type = String(inp.TYPE || inp.type || 'float').toLowerCase();
      if (!name) continue;
      if (type === 'image') {
        isEffect = true;
        if (!seenInputNames.has(name)) {
          inputNames.push(name);
          seenInputNames.add(name);
        }
        continue;
      }
      if (hostReservedNames.has(name) || seenInputNames.has(name)) continue;
      seenInputNames.add(name);
      inputNames.push(name);
      if (type === 'audiofft' || type === 'audio') continue;
      if (type === 'bool') {
        uniformDecls.push(`uniform bool ${name};`);
        params.push({ name, type: 'bool', value: Boolean(inp.DEFAULT ?? inp.default ?? false) });
      } else if (type === 'color') {
        uniformDecls.push(`uniform vec4 ${name};`);
        const d = inp.DEFAULT || inp.default || [0, 0.9, 1, 1];
        params.push({ name, type: 'color', value: Array.isArray(d) ? d : [0, 0.9, 1, 1] });
      } else {
        uniformDecls.push(`uniform float ${name};`);
        const min = Number(inp.MIN ?? inp.min ?? 0);
        const max = Number(inp.MAX ?? inp.max ?? 1);
        const def = Number(inp.DEFAULT ?? inp.default ?? (min + max) * 0.5);
        params.push({ name, type: 'float', min, max, value: def, def });
      }
    }

    // Remove duplicate uniform declarations & #version / precision / legacy #extension directives
    const allStrip = inputNames.concat([
      'RENDERSIZE', 'TIME', 'TIMEDELTA', 'FRAMEINDEX', 'PASSINDEX', 'DATE',
      'audioVolume', 'audioBass', 'audioMed', 'audioHigh', 'bpm', 'phase', 'inputImage', 'inputTexture',
    ]);
    for (const u of allStrip) {
      const esc = u.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
      body = body.replace(new RegExp(`^\\s*uniform\\s+(?:(?:lowp|mediump|highp)\\s+)?\\w+\\s+${esc}\\s*(?:=[^;]+)?\\s*;.*$`, 'gm'), '');
    }
    body = body.replace(/^\s*#version\s+.*$/gm, '');
    body = body.replace(/^\s*#extension\s+GL_OES_standard_derivatives\s*:.*$/gm, '');
    body = body.replace(/^\s*precision\s+(?:lowp|mediump|highp)\s+float\s*;.*$/gm, '');

    // GLSL 120 -> ES 300 compatibility rewrites
    body = body.replace(/\bsmoothStep\s*\(/g, 'smoothstep(');
    body = body.replace(/\btexture2D\s*\(/g, 'texture(');
    body = body.replace(/\bgl_FragColor\b/g, 'fragColor');

    // GLSL ES 3.00 reserved keyword guard ('active' is reserved in ES 3.00)
    const inputSet = new Set(inputNames);
    if (!inputSet.has('active') && /\bactive\b/.test(body)) {
      body = body.replace(/\bactive\b/g, '_isf_active');
    }

    // Disambiguate functions that share a name with an injected/declared uniform (e.g. hueShift)
    for (const u of allStrip) {
      const esc = u.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
      const fnDefRe = new RegExp(`\\b(?:void|float|int|bool|vec[234]|mat[234])\\s+${esc}\\s*\\(`);
      if (fnDefRe.test(body)) {
        body = body.replace(new RegExp(`\\b${esc}\\s*\\(`, 'g'), `_isf_fn_${u}(`);
      }
    }

    // GLSL float % float compatibility (convert float-typed modulo to mod())
    body = body.replace(/\b(float\s*\([^()]+\))\s*%\s*(\d+\.\d*|\.\d+|\d+\b)/g, (_, a, b) => {
      const rhs = b.includes('.') ? b : `${b}.0`;
      return `mod(${a}, ${rhs})`;
    });
    body = body.replace(/([a-zA-Z_]\w*(?:\s*\([^()]*\))?)\s*%\s*(\d+\.\d*|\.\d+)/g, 'mod($1, $2)');

    // Safe host alias fallbacks when undeclared in shader body or INPUTS
    const compatDefs = [];
    const hasDecl = (id) => inputSet.has(id) || new RegExp(`\\b(?:uniform|const|float|int|vec[234])\\s+${id}\\b`).test(body);
    if (/\baudioLow\b/.test(body) && !hasDecl('audioLow')) compatDefs.push('#define audioLow audioBass');
    if (/\baudioMid\b/.test(body) && !hasDecl('audioMid')) compatDefs.push('#define audioMid audioMed');
    if (/\baudioTreble\b/.test(body) && !hasDecl('audioTreble')) compatDefs.push('#define audioTreble audioHigh');
    if (/\btime\b/.test(body) && !hasDecl('time') && !/\bfloat\s+time\s*=/.test(body)) compatDefs.push('#define time TIME');
    if (/\bsaturate\s*\(/.test(body) && !/\bsaturate\s*\([^)]*\)\s*\{/.test(body)) compatDefs.push('#define saturate(x) clamp((x), 0.0, 1.0)');

    // Polyfill common missing helpers when called without definition
    const polyfills = [];
    if (/\brgb2hsv\s*\(/.test(body) && !/\bvec3\s+rgb2hsv\s*\(/.test(body)) {
      polyfills.push(`vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}`);
    }
    if (/\bhsv2rgb\s*\(/.test(body) && !/\bvec3\s+hsv2rgb\s*\(/.test(body)) {
      polyfills.push(`vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}`);
    }
    if (/\brot\s*\(/.test(body) && !/\bmat2\s+rot\s*\(/.test(body)) {
      polyfills.push(`mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }`);
    }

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
${compatDefs.join('\n')}
${uniformDecls.join('\n')}
${polyfills.join('\n')}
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

      this.fboA = null;
      this.fboB = null;
      this.fboMix = null;
      this.fboFx = null;
      this.fboFb = [null, null];
      this._fbIdx = 0;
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
      this._lastTextKey = '';

      // DJ Logo Texture + Live Media Textures for Deck A, Deck B, and Topmost Overlay
      this.logoTex = makeTex();
      this._logoLoadedUrl = '';
      this._logoNaturalSize = { w: 1, h: 1 };
      this.mediaTex = { A: makeTex(), B: makeTex(), OVERLAY: makeTex() };
      this.audioViz = window.VJMediaKit ? {
        A: new window.VJMediaKit.AudioVisualizer(960, 540),
        B: new window.VJMediaKit.AudioVisualizer(960, 540),
        OVERLAY: new window.VJMediaKit.AudioVisualizer(960, 540),
      } : { A: null, B: null, OVERLAY: null };
      this.freqBins = null;
      this.timeDomain = null;
      this.sampleRate = 48000;

      this.slots = {
        A: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, opacity: 1.0, blackCut: 0.02, gain: 1.0, hueShift: 0.0, error: null },
        B: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, opacity: 0.9, blackCut: 0.02, gain: 1.0, hueShift: 0.0, error: null },
        FX: { prog: null, params: [], id: null, file: null, rawSource: '', mediaType: null, mediaEl: null, vizMode: null, time: 0, speed: 1.0, mix: 0.0, blackCut: 0.0, gain: 1.0, hueShift: 0.0, error: null },
        OVERLAY: { prog: null, params: [], id: null, mediaType: null, mediaEl: null, vizMode: null, opacity: 0.85 },
      };

      this.state = {
        blendMode: 1,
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
          brightness: 1.0,
          contrast: 1.0,
          saturation: 1.0,
          masterHue: 0.0,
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
        },
      };

      this._shaderCache = new Map();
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
      return { fbo, tex };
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
      this._freeFbo(this.fboA);
      this._freeFbo(this.fboB);
      this._freeFbo(this.fboMix);
      this._freeFbo(this.fboFx);
      this._freeFbo(this.fboFb[0]);
      this._freeFbo(this.fboFb[1]);
      this.fboA = this._makeFbo(w, h);
      this.fboB = this._makeFbo(w, h);
      this.fboMix = this._makeFbo(w, h);
      this.fboFx = this._makeFbo(w, h);
      this.fboFb = [this._makeFbo(w, h), this._makeFbo(w, h)];
    }

    _buildMediaParams(type) {
      const list = [
        { name: 'Zoom', type: 'float', min: 0.3, max: 3.0, def: 1.0, value: 1.0 },
        { name: 'Pos X', type: 'float', min: -1.0, max: 1.0, def: 0.0, value: 0.0 },
        { name: 'Pos Y', type: 'float', min: -1.0, max: 1.0, def: 0.0, value: 0.0 },
        { name: 'Rotate', type: 'float', min: -180.0, max: 180.0, def: 0.0, value: 0.0 },
        { name: 'Audio Pulse', type: 'float', min: 0.0, max: 0.35, def: 0.06, value: 0.06 },
        { name: 'Contrast', type: 'float', min: 0.4, max: 2.2, def: 1.0, value: 1.0 },
        { name: 'Saturation', type: 'float', min: 0.0, max: 2.5, def: 1.0, value: 1.0 },
        { name: 'RGB Split', type: 'float', min: 0.0, max: 0.05, def: 0.0, value: 0.0 },
        { name: 'Mirror', type: 'float', min: 0.0, max: 2.0, def: 0.0, value: 0.0 },
        { name: 'Luma Key', type: 'float', min: 0.0, max: 0.8, def: 0.0, value: 0.0 },
      ];
      if (type === 'video') {
        list.push(
          { name: 'Loop In', type: 'float', min: 0.0, max: 0.95, def: 0.0, value: 0.0 },
          { name: 'Loop Out', type: 'float', min: 0.05, max: 1.0, def: 1.0, value: 1.0 }
        );
      }
      return list;
    }

    _getMediaParam(slot, name, fallback) {
      const params = slot.params;
      if (!params || !params.length) return fallback;
      for (let i = 0; i < params.length; i++) {
        if (params[i].name === name) return Number(params[i].value ?? fallback);
      }
      return fallback;
    }

    _detachVideoCallback(slot) {
      if (slot._rvfcHandle && slot.mediaEl && typeof slot.mediaEl.cancelVideoFrameCallback === 'function') {
        try { slot.mediaEl.cancelVideoFrameCallback(slot._rvfcHandle); } catch (_) {}
      }
      slot._rvfcHandle = null;
      slot._videoFrameDirty = true;
      slot._lastVideoTime = -1;
      slot._autoPaused = false;
    }

    _attachVideoCallback(slot) {
      const v = slot.mediaEl;
      if (!v || typeof v.requestVideoFrameCallback !== 'function') return;
      const onFrame = () => {
        if (slot.mediaEl !== v) return;
        slot._videoFrameDirty = true;
        slot._rvfcHandle = v.requestVideoFrameCallback(onFrame);
      };
      slot._videoFrameDirty = true;
      slot._rvfcHandle = v.requestVideoFrameCallback(onFrame);
    }

    _syncMediaVideoState(slot, isVisible) {
      if (!slot || slot.mediaType !== 'video' || !slot.mediaEl) return;
      const v = slot.mediaEl;
      const isFileVideo = !v.srcObject;
      if (isFileVideo) {
        if (!isVisible) {
          if (!v.paused) {
            try { v.pause(); } catch (_) {}
            slot._autoPaused = true;
          }
          return;
        }
        if (slot._autoPaused && !slot.mediaPaused) {
          slot._autoPaused = false;
          v.play().catch(() => {});
        }
        // Sync deck speed slider to video playbackRate (0.25x - 2.5x)
        const targetRate = Math.max(0.25, Math.min(2.5, Number(slot.speed ?? 1.0) || 1.0));
        if (Math.abs((v.playbackRate || 1.0) - targetRate) > 0.02) {
          try { v.playbackRate = targetRate; } catch (_) {}
        }
        // Loop In / Loop Out section clamping
        const dur = v.duration;
        if (Number.isFinite(dur) && dur > 0.2) {
          const loopIn = Math.max(0, Math.min(0.95, this._getMediaParam(slot, 'Loop In', 0.0)));
          const loopOut = Math.max(loopIn + 0.02, Math.min(1.0, this._getMediaParam(slot, 'Loop Out', 1.0)));
          if (loopIn > 0.001 || loopOut < 0.999) {
            const inSec = loopIn * dur;
            const outSec = loopOut * dur;
            if (v.currentTime < inSec - 0.05 || v.currentTime >= outSec) {
              v.currentTime = inSec;
              slot._videoFrameDirty = true;
            }
          }
        }
      }
    }

    _uploadVideoFrameIfNeeded(slot, tex) {
      const v = slot.mediaEl;
      if (!v || v.readyState < 2) return;
      const isStream = Boolean(v.srcObject);
      const hasRvfc = typeof v.requestVideoFrameCallback === 'function';
      let needUpload = false;
      if (hasRvfc) {
        needUpload = Boolean(slot._videoFrameDirty);
      } else if (isStream) {
        needUpload = true;
      } else {
        const ct = v.currentTime;
        if (slot._videoFrameDirty || ct !== slot._lastVideoTime) {
          slot._lastVideoTime = ct;
          needUpload = true;
        }
      }
      if (needUpload) {
        slot._videoFrameDirty = false;
        const gl = this.gl;
        gl.bindTexture(gl.TEXTURE_2D, tex);
        gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, v);
      }
    }

    setMediaSource(slotName, opts) {
      const slot = this.slots[slotName];
      if (!slot || slotName === 'FX') return;
      this._detachVideoCallback(slot);
      if (slot.mediaEl && slot.mediaEl._vjStop) {
        try { slot.mediaEl._vjStop(); } catch (e) {}
      }
      slot.prog = null;
      slot.params = [];
      slot.error = null;
      slot.file = null;
      slot.rawSource = '';
      slot.mediaPaused = false;
      if (!opts) {
        slot.id = null;
        slot.displayName = null;
        slot.mediaType = null;
        slot.mediaEl = null;
        slot.vizMode = null;
        if (this.audioViz[slotName]) this.audioViz[slotName].clear();
        const gl = this.gl;
        if (this.mediaTex[slotName]) {
          gl.bindTexture(gl.TEXTURE_2D, this.mediaTex[slotName]);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, 1, 1, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array([0, 0, 0, 0]));
        }
        return;
      }
      slot.id = opts.id || ('MEDIA_' + opts.type.toUpperCase());
      slot.displayName = opts.displayName || null;
      slot.mediaType = opts.type; // 'video' | 'image' | 'viz'
      slot.mediaEl = opts.element || null;
      slot.vizMode = opts.vizMode || null;
      if (opts.opacity !== undefined) slot.opacity = opts.opacity;
      if (opts.type === 'video' || opts.type === 'image') {
        slot.params = this._buildMediaParams(opts.type);
      }
      if (opts.type === 'video' && opts.element) {
        this._attachVideoCallback(slot);
      } else if (opts.type === 'image' && opts.element) {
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
      slot.id = customId || slot.id || 'LIVE_CUSTOM';
      slot.displayName = null;
      slot.rawSource = rawCode;
      slot.params = parsed.params;
      slot.error = null;
      return slot;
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

      if (!shaderItem) {
        slot.prog = null;
        slot.id = null;
        slot.displayName = null;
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
        let src = shaderItem.rawSource || this._shaderCache.get(shaderItem.file);
        if (!src && shaderItem.file) {
          const resp = await fetch(shaderItem.file);
          if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
          src = await resp.text();
          this._shaderCache.set(shaderItem.file, src);
        }
        const parsed = transpileISF(src, slotName === 'FX');
        const prog = this._linkProgram(FULLSCREEN_VS, parsed.glsl);
        if (slot.prog && slot.prog !== this.progFallback) this.gl.deleteProgram(slot.prog);
        slot.prog = prog;
        slot.id = shaderItem.id;
        slot.displayName = null;
        slot.file = shaderItem.file || null;
        slot.rawSource = src;
        slot.params = parsed.params;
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
        slot.displayName = null;
        slot.error = String(err.message || err).slice(0, 1200);
        return slot;
      }
    }

    _updateTextTextureIfNeeded() {
      const tc = this.state.text;
      if (!tc.enabled) return;
      const key = `${tc.text}|${tc.font}|${tc.weight}|${tc.size}|${tc.lineHeight}|${tc.letterSpacing}|${tc.vertical}|${tc.posX}|${tc.posY}`;
      if (key === this._lastTextKey) return;
      this._lastTextKey = key;

      const W = this.textCanvas.width;
      const H = this.textCanvas.height;
      const ctx = this.textCtx;
      ctx.clearRect(0, 0, W, H);
      ctx.fillStyle = '#ffffff';
      ctx.textAlign = 'center';
      ctx.textBaseline = 'middle';

      const px = Math.round(H * Math.max(0.015, Math.min(0.95, tc.size)));
      ctx.font = `${tc.weight || '900'} ${px}px ${tc.font}`;
      const lines = String(tc.text || '').replace(/\\n/g, '\n').split('\n');
      const cx = W * (0.5 + (tc.posX || 0) * 0.45);
      const cy = H * (0.5 - (tc.posY || 0) * 0.45);
      const lh = px * (tc.lineHeight || 1.15);
      const ls = Number(tc.letterSpacing || 0);

      if (tc.vertical) {
        const colStep = lh;
        const startX = cx + ((lines.length - 1) * colStep) * 0.5;
        lines.forEach((line, li) => {
          const chars = Array.from(line);
          const colX = startX - li * colStep;
          const stepY = px * 1.04 + ls;
          const startY = cy - ((chars.length - 1) * stepY) * 0.5;
          chars.forEach((ch, ci) => {
            ctx.fillText(ch, colX, startY + ci * stepY);
          });
        });
      } else {
        const startY = cy - ((lines.length - 1) * lh) * 0.5;
        lines.forEach((line, li) => {
          const y = startY + li * lh;
          if (Math.abs(ls) < 0.5) {
            ctx.fillText(line, cx, y);
          } else {
            const chars = Array.from(line);
            const widths = chars.map((c) => ctx.measureText(c).width);
            const totalW = widths.reduce((a, b) => a + b, 0) + ls * Math.max(0, chars.length - 1);
            let x = cx - totalW * 0.5;
            chars.forEach((ch, ci) => {
              ctx.fillText(ch, x + widths[ci] * 0.5, y);
              x += widths[ci] + ls;
            });
          }
        });
      }

      const gl = this.gl;
      gl.bindTexture(gl.TEXTURE_2D, this.textTex);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, this.textCanvas);
    }

    _getLoc(prog, name) {
      let cache = prog._uLocs;
      if (!cache) {
        cache = Object.create(null);
        prog._uLocs = cache;
      }
      let loc = cache[name];
      if (loc === undefined) {
        loc = this.gl.getUniformLocation(prog, name);
        cache[name] = loc;
      }
      return loc;
    }

    _cachedHexRgb(hex) {
      if (!this._hexCache) this._hexCache = Object.create(null);
      const k = hex || '#000000';
      let v = this._hexCache[k];
      if (!v) {
        v = hexToRgb01(k);
        this._hexCache[k] = v;
      }
      return v;
    }

    _drawSlot(slotName, slot, targetFbo, inputTex, dt, beatPhase) {
      const gl = this.gl;
      gl.bindFramebuffer(gl.FRAMEBUFFER, targetFbo.fbo);
      gl.viewport(0, 0, this.width, this.height);

      // Handle Non-Shader Live Media / Audio Visualizer Sources!
      if (slot.mediaType && slotName !== 'FX') {
        const mTex = this.mediaTex[slotName];
        if (slot.mediaType === 'video' && slot.mediaEl) {
          this._syncMediaVideoState(slot, true);
          this._uploadVideoFrameIfNeeded(slot, mTex);
        } else if (slot.mediaType === 'viz' && this.audioViz[slotName]) {
          const vizCanvas = this.audioViz[slotName].draw(slot.vizMode, this.freqBins, this.state.audio, this.state.bpm, this._masterTime, null, this.timeDomain, this.sampleRate);
          gl.bindTexture(gl.TEXTURE_2D, mTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, vizCanvas);
        }
        const progM = this.progMedia;
        gl.useProgram(progM);
        gl.activeTexture(gl.TEXTURE0);
        gl.bindTexture(gl.TEXTURE_2D, mTex);
        gl.uniform1i(this._getLoc(progM, 'u_mediaTex'), 0);
        gl.uniform1f(this._getLoc(progM, 'u_blackCut'), slot.blackCut ?? 0.0);
        gl.uniform1f(this._getLoc(progM, 'u_gain'), slot.gain ?? 1.0);
        gl.uniform1f(this._getLoc(progM, 'u_hueShift'), slot.hueShift ?? 0.0);
        gl.uniform1f(this._getLoc(progM, 'u_audioBass'), this.state.audio.bass);
        gl.uniform1f(this._getLoc(progM, 'u_mediaFlipY'), 1.0);
        gl.uniform1f(this._getLoc(progM, 'u_mediaZoom'), this._getMediaParam(slot, 'Zoom', 1.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaPosX'), this._getMediaParam(slot, 'Pos X', 0.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaPosY'), this._getMediaParam(slot, 'Pos Y', 0.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaRot'), this._getMediaParam(slot, 'Rotate', 0.0) * 0.0174532925);
        gl.uniform1f(this._getLoc(progM, 'u_mediaPulse'), this._getMediaParam(slot, 'Audio Pulse', 0.06));
        gl.uniform1f(this._getLoc(progM, 'u_mediaContrast'), this._getMediaParam(slot, 'Contrast', 1.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaSat'), this._getMediaParam(slot, 'Saturation', 1.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaRgbSplit'), this._getMediaParam(slot, 'RGB Split', 0.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaMirror'), this._getMediaParam(slot, 'Mirror', 0.0));
        gl.uniform1f(this._getLoc(progM, 'u_mediaLumaKey'), this._getMediaParam(slot, 'Luma Key', 0.0));
        gl.drawArrays(gl.TRIANGLES, 0, 3);
        return;
      }

      if (!slot.prog) {
        gl.clearColor(0, 0, 0, 0);
        gl.clear(gl.COLOR_BUFFER_BIT);
        return;
      }
      slot.time += dt * (slot.speed ?? 1.0);
      const prog = slot.prog;
      gl.useProgram(prog);
      gl.uniform2f(this._getLoc(prog, 'u_resolution'), this.width, this.height);
      gl.uniform1f(this._getLoc(prog, 'u_time'), slot.time);
      gl.uniform1f(this._getLoc(prog, 'u_deltaTime'), dt);
      gl.uniform1i(this._getLoc(prog, 'u_frame'), this._frame);
      gl.uniform1f(this._getLoc(prog, 'bpm'), this.state.bpm);
      gl.uniform1f(this._getLoc(prog, 'phase'), beatPhase);
      gl.uniform1f(this._getLoc(prog, 'audioVolume'), this.state.audio.volume);
      gl.uniform1f(this._getLoc(prog, 'audioBass'), this.state.audio.bass);
      gl.uniform1f(this._getLoc(prog, 'audioMed'), this.state.audio.mid);
      gl.uniform1f(this._getLoc(prog, 'audioHigh'), this.state.audio.high);
      gl.uniform1f(this._getLoc(prog, 'u_blackCut'), slot.blackCut ?? 0.02);
      gl.uniform1f(this._getLoc(prog, 'u_gain'), slot.gain ?? 1.0);
      gl.uniform1f(this._getLoc(prog, 'u_hueShift'), slot.hueShift ?? 0.0);

      if (inputTex) {
        gl.activeTexture(gl.TEXTURE0);
        gl.bindTexture(gl.TEXTURE_2D, inputTex);
        gl.uniform1i(this._getLoc(prog, 'u_inputTex'), 0);
      }

      const au = this.state.audio;
      const params = slot.params;
      for (let i = 0; i < params.length; i++) {
        const p = params[i];
        const loc = this._getLoc(prog, p.name);
        if (!loc) continue;
        if (p.type === 'bool') {
          gl.uniform1i(loc, p.value ? 1 : 0);
        } else if (p.type === 'color') {
          const c = p.value || [0, 0.9, 1, 1];
          gl.uniform4f(loc, c[0], c[1], c[2], c[3] ?? 1);
        } else {
          let val = Number(p.value);
          let ak = p._audioKey;
          if (ak === undefined) {
            const nl = p.name.toLowerCase();
            if (nl === 'uaudiolow' || nl === 'uaudiosub' || nl === 'audiobass') ak = 1;
            else if (nl === 'uaudiomid' || nl === 'audiomed') ak = 2;
            else if (nl === 'uaudiohigh' || nl === 'audiohigh') ak = 3;
            else if (nl === 'uaudiofft' || nl === 'uaudio' || nl === 'audiopulse') ak = 4;
            else ak = 0;
            p._audioKey = ak;
          }
          if (ak === 1) val = Math.max(val, au.bass);
          else if (ak === 2) val = Math.max(val, au.mid);
          else if (ak === 3) val = Math.max(val, au.high);
          else if (ak === 4) val = Math.max(val, au.volume);
          gl.uniform1f(loc, val);
        }
      }

      gl.drawArrays(gl.TRIANGLES, 0, 3);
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

      const slotA = this.slots.A;
      const slotB = this.slots.B;
      const hasA = Boolean(slotA.prog || slotA.mediaType);
      const hasB = Boolean(slotB.prog || slotB.mediaType);
      const drawA = hasA && slotA.opacity > 0.001;
      const drawB = hasB && slotB.opacity > 0.001 && (!hasA || this.state.mix > 0.001);

      // 1. Render only active/visible Decks into FBOs (skip idle/zero-opacity decks to save GPU)
      if (drawA) {
        this._drawSlot('A', slotA, this.fboA, null, dt, beatPhase);
      } else {
        if (slotA.prog) slotA.time += dt * (slotA.speed ?? 1.0);
        if (slotA.mediaType === 'video') this._syncMediaVideoState(slotA, false);
      }
      if (drawB) {
        this._drawSlot('B', slotB, this.fboB, null, dt, beatPhase);
      } else {
        if (slotB.prog) slotB.time += dt * (slotB.speed ?? 1.0);
        if (slotB.mediaType === 'video') this._syncMediaVideoState(slotB, false);
      }

      // 2. Composite Pass (Deck A + Deck B -> fboMix)
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.fboMix.fbo);
      gl.viewport(0, 0, this.width, this.height);
      const progC = this.progComposite;
      gl.useProgram(progC);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, this.fboA.tex); gl.uniform1i(this._getLoc(progC, 'u_texA'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, this.fboB.tex); gl.uniform1i(this._getLoc(progC, 'u_texB'), 1);
      gl.uniform1f(this._getLoc(progC, 'u_hasA'), drawA ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progC, 'u_hasB'), drawB ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progC, 'u_opacityA'), slotA.opacity);
      gl.uniform1f(this._getLoc(progC, 'u_opacityB'), slotB.opacity);
      gl.uniform1f(this._getLoc(progC, 'u_mix'), this.state.mix);
      gl.uniform1i(this._getLoc(progC, 'u_blendMode'), this.state.blendMode);
      gl.uniform1f(this._getLoc(progC, 'u_lumaKeyB'), this.state.lumaKeyB ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progC, 'u_transparent'), this.state.transparent ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progC, 'u_audioBass'), this.state.audio.bass);
      gl.uniform1f(this._getLoc(progC, 'u_audioHigh'), this.state.audio.high);
      gl.uniform1f(this._getLoc(progC, 'u_time'), this._masterTime);
      gl.drawArrays(gl.TRIANGLES, 0, 3);

      // 2.5 Optional Optical Feedback Trail Pass (ping-pong fboFb)
      const mfx = this.state.masterFx;
      let bgSourceTex = this.fboMix.tex;
      if (mfx.feedback > 0.005 && this.fboFb[0] && this.fboFb[1]) {
        const prevFbo = this.fboFb[this._fbIdx];
        const nextFbo = this.fboFb[1 - this._fbIdx];
        gl.bindFramebuffer(gl.FRAMEBUFFER, nextFbo.fbo);
        gl.viewport(0, 0, this.width, this.height);
        const progF = this.progFeedback;
        gl.useProgram(progF);
        gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, this.fboMix.tex); gl.uniform1i(this._getLoc(progF, 'u_curTex'), 0);
        gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, prevFbo.tex); gl.uniform1i(this._getLoc(progF, 'u_prevTex'), 1);
        gl.uniform1f(this._getLoc(progF, 'u_feedback'), mfx.feedback);
        gl.uniform1f(this._getLoc(progF, 'u_fbZoom'), mfx.fbZoom);
        gl.uniform1f(this._getLoc(progF, 'u_fbRot'), mfx.fbRot);
        gl.drawArrays(gl.TRIANGLES, 0, 3);
        this._fbIdx = 1 - this._fbIdx;
        bgSourceTex = nextFbo.tex;
      }

      // 3. Optional FX Shader Pass (bgSourceTex -> fboFx)
      const useFx = Boolean(this.slots.FX.prog && this.slots.FX.mix > 0.001);
      if (useFx) {
        this._drawSlot('FX', this.slots.FX, this.fboFx, bgSourceTex, dt, beatPhase);
      }

      // 4. Update Text, Logo, & Topmost Overlay Textures
      this._updateTextTextureIfNeeded();
      if (this.state.logo.dataUrl && this.state.logo.dataUrl !== this._logoLoadedUrl) {
        this.setLogoDataUrl(this.state.logo.dataUrl);
      }

      const ovSlot = this.slots.OVERLAY;
      const ovActive = Boolean(ovSlot && ovSlot.mediaType && ovSlot.opacity > 0.001);
      if (ovActive) {
        const oTex = this.mediaTex.OVERLAY;
        if (ovSlot.mediaType === 'video' && ovSlot.mediaEl) {
          this._syncMediaVideoState(ovSlot, true);
          this._uploadVideoFrameIfNeeded(ovSlot, oTex);
        } else if (ovSlot.mediaType === 'viz' && this.audioViz.OVERLAY) {
          const vCan = this.audioViz.OVERLAY.draw(ovSlot.vizMode, this.freqBins, this.state.audio, this.state.bpm, this._masterTime, null, this.timeDomain, this.sampleRate);
          gl.bindTexture(gl.TEXTURE_2D, oTex);
          gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, vCan);
        }
      } else if (ovSlot && ovSlot.mediaType === 'video') {
        this._syncMediaVideoState(ovSlot, false);
      }

      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
      gl.viewport(0, 0, this.width, this.height);
      if (this.state.transparent) {
        gl.clearColor(0, 0, 0, 0);
        gl.clear(gl.COLOR_BUFFER_BIT);
      }

      const progMs = this.progMaster;
      gl.useProgram(progMs);
      gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, bgSourceTex); gl.uniform1i(this._getLoc(progMs, 'u_bgTex'), 0);
      gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D, this.fboFx.tex); gl.uniform1i(this._getLoc(progMs, 'u_fxTex'), 1);
      gl.activeTexture(gl.TEXTURE2); gl.bindTexture(gl.TEXTURE_2D, this.textTex); gl.uniform1i(this._getLoc(progMs, 'u_textTex'), 2);
      gl.activeTexture(gl.TEXTURE3); gl.bindTexture(gl.TEXTURE_2D, this.logoTex); gl.uniform1i(this._getLoc(progMs, 'u_logoTex'), 3);
      gl.activeTexture(gl.TEXTURE4); gl.bindTexture(gl.TEXTURE_2D, this.mediaTex.OVERLAY); gl.uniform1i(this._getLoc(progMs, 'u_overlayTex'), 4);
      gl.uniform1f(this._getLoc(progMs, 'u_overlayEnabled'), ovActive ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_overlayOpacity'), ovSlot ? ovSlot.opacity : 0.85);
      gl.uniform1f(this._getLoc(progMs, 'u_tonemap'), this.state.tonemap ? 1.0 : 0.0);
      gl.uniform2f(this._getLoc(progMs, 'u_resolution'), this.width, this.height);
      gl.uniform1f(this._getLoc(progMs, 'u_time'), this._masterTime);
      gl.uniform1f(this._getLoc(progMs, 'u_useFx'), useFx ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_fxMix'), this.slots.FX.mix);
      gl.uniform1f(this._getLoc(progMs, 'u_transparent'), this.state.transparent ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_audioBass'), this.state.audio.bass);
      gl.uniform1f(this._getLoc(progMs, 'u_audioHigh'), this.state.audio.high);

      // Master Post-FX & Calibration
      gl.uniform1f(this._getLoc(progMs, 'u_kaleido'), mfx.kaleido);
      gl.uniform1f(this._getLoc(progMs, 'u_mirrorX'), mfx.mirrorX ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_mirrorY'), mfx.mirrorY ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_pixelate'), mfx.pixelate);
      gl.uniform1f(this._getLoc(progMs, 'u_scanlines'), mfx.scanlines);
      gl.uniform1f(this._getLoc(progMs, 'u_vignette'), mfx.vignette);
      gl.uniform1f(this._getLoc(progMs, 'u_brightness'), mfx.brightness);
      gl.uniform1f(this._getLoc(progMs, 'u_contrast'), mfx.contrast);
      gl.uniform1f(this._getLoc(progMs, 'u_saturation'), mfx.saturation);
      gl.uniform1f(this._getLoc(progMs, 'u_masterHue'), mfx.masterHue);

      // DJ Logo Layer
      const lg = this.state.logo;
      gl.uniform1f(this._getLoc(progMs, 'u_logoEnabled'), lg.enabled ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_logoOpacity'), lg.opacity);
      gl.uniform1f(this._getLoc(progMs, 'u_logoScale'), lg.scale);
      gl.uniform1f(this._getLoc(progMs, 'u_logoX'), lg.x);
      gl.uniform1f(this._getLoc(progMs, 'u_logoY'), lg.y);
      gl.uniform1i(this._getLoc(progMs, 'u_logoMotion'), lg.motion | 0);
      gl.uniform1f(this._getLoc(progMs, 'u_logoGlow'), lg.glow);
      gl.uniform1f(this._getLoc(progMs, 'u_logoAdd'), lg.addBlend ? 1.0 : 0.0);
      gl.uniform1i(this._getLoc(progMs, 'u_logoFit'), (lg.fit ?? 0) | 0);
      gl.uniform2f(this._getLoc(progMs, 'u_logoSize'), this._logoNaturalSize.w || 1, this._logoNaturalSize.h || 1);
      const lkc = this._cachedHexRgb(lg.keyColor || '#00ff00');
      gl.uniform1i(this._getLoc(progMs, 'u_logoKeyMode'), (lg.keyMode ?? 0) | 0);
      gl.uniform3f(this._getLoc(progMs, 'u_logoKeyColor'), lkc[0], lkc[1], lkc[2]);
      gl.uniform1f(this._getLoc(progMs, 'u_logoKeyThreshold'), lg.keyThreshold ?? 0.12);
      gl.uniform1f(this._getLoc(progMs, 'u_logoKeySoftness'), lg.keySoftness ?? 0.10);

      const pf = this.state.perf;
      gl.uniform1f(this._getLoc(progMs, 'u_blackout'), pf.blackout ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_flash'), pf.flash);
      gl.uniform1f(this._getLoc(progMs, 'u_strobe'), pf.strobe ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_invert'), pf.invert ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_masterGlitch'), pf.glitch);
      gl.uniform1f(this._getLoc(progMs, 'u_masterChroma'), pf.chroma);
      if (pf.flash > 0.001) pf.flash = Math.max(0, pf.flash - dt * 3.5);

      const tc = this.state.text;
      const mc = this._cachedHexRgb(tc.mainColor);
      const ac = this._cachedHexRgb(tc.accentColor);
      gl.uniform1f(this._getLoc(progMs, 'u_textEnabled'), tc.enabled ? 1.0 : 0.0);
      gl.uniform1f(this._getLoc(progMs, 'u_textOpacity'), tc.opacity);
      gl.uniform1i(this._getLoc(progMs, 'u_textStyle'), tc.style | 0);
      gl.uniform1i(this._getLoc(progMs, 'u_textMotion'), tc.motion | 0);
      gl.uniform3f(this._getLoc(progMs, 'u_textMain'), mc[0], mc[1], mc[2]);
      gl.uniform3f(this._getLoc(progMs, 'u_textAccent'), ac[0], ac[1], ac[2]);
      gl.uniform1f(this._getLoc(progMs, 'u_textExtrude'), tc.extrude);
      gl.uniform1f(this._getLoc(progMs, 'u_textGodRays'), tc.godRays);
      gl.uniform1f(this._getLoc(progMs, 'u_textChroma'), tc.chroma);
      gl.uniform1f(this._getLoc(progMs, 'u_textBloom'), tc.bloom);
      gl.uniform1f(this._getLoc(progMs, 'u_textGlitch'), tc.glitch);
      gl.uniform1f(this._getLoc(progMs, 'u_textTiltX'), tc.tiltX);
      gl.uniform1f(this._getLoc(progMs, 'u_textTiltY'), tc.tiltY);
      gl.uniform1f(this._getLoc(progMs, 'u_textSpeed'), tc.speed);
      gl.uniform1f(this._getLoc(progMs, 'u_textAmp'), tc.amp);
      gl.uniform1f(this._getLoc(progMs, 'u_textOutline'), tc.outline);
      gl.uniform1f(this._getLoc(progMs, 'u_textAudio'), tc.audioReact);

      gl.drawArrays(gl.TRIANGLES, 0, 3);
    }

    exportStateSnapshot() {
      const slotSnap = (s) => ({
        id: s.id,
        file: s.file || null,
        vizMode: s.vizMode || null,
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
        slots: { A: slotSnap(this.slots.A), B: slotSnap(this.slots.B), FX: slotSnap(this.slots.FX) },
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
        if (s.text) Object.assign(this.state.text, s.text);
        if (s.perf) Object.assign(this.state.perf, s.perf);
        if (s.audio) Object.assign(this.state.audio, s.audio);
        if (s.masterFx) Object.assign(this.state.masterFx, s.masterFx);
        if (s.logo) Object.assign(this.state.logo, s.logo);
        if (s.mapping) Object.assign(this.state.mapping, s.mapping);
      }
      if (snap.slots) {
        for (const k of ['A', 'B', 'FX']) {
          const ss = snap.slots[k];
          if (!ss) continue;
          const slot = this.slots[k];
          slot.speed = ss.speed ?? slot.speed;
          slot.opacity = ss.opacity ?? slot.opacity;
          if (k === 'FX') slot.mix = ss.mix ?? slot.mix;
          slot.blackCut = ss.blackCut ?? slot.blackCut;
          slot.gain = ss.gain ?? slot.gain;
          slot.hueShift = ss.hueShift ?? slot.hueShift;
          if (ss.id !== slot.id || (ss.rawSource && ss.rawSource !== slot.rawSource)) {
            if (ss.vizMode) {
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
      this.maxMemoryUrls = 320;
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
        const oldestUrl = this.cache.get(oldestKey);
        this.cache.delete(oldestKey);
        if (oldestUrl && oldestUrl.startsWith('blob:')) {
          try { URL.revokeObjectURL(oldestUrl); } catch (_) {}
        }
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

  return { Engine, ThumbnailRenderer, transpileISF };
})();
