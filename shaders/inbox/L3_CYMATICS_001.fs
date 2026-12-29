/*{
  "DESCRIPTION": "L3_CYMATICS_001 - High-density multi-harmonic luminous Chladni cymatics with resonant particle shimmer",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYMATICS", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.55 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.56, 0.22, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.48, 1.0] }
  ]
}*/

const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float chladni(vec2 p, float n, float m) {
  return cos(n * PI * p.x) * cos(m * PI * p.y) - cos(m * PI * p.x) * cos(n * PI * p.y);
}

float radialMode(vec2 p, float k, float radialFreq) {
  float r = length(p);
  float a = atan(p.y, p.x);
  return cos(k * a) * sin(radialFreq * PI * r);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;

  // Gentle bass-reactive breathing scale + slow counter-rotation
  float pulse = 1.0 - 0.08 * uAudioLow * sin(t * 2.2);
  vec2 p = uv * (1.28 * pulse);
  vec2 pRot = rot2(t * 0.08 + 0.06 * sin(t * 0.45)) * p;

  // Multi-harmonic superposition (3 distinct standing-wave modes)
  float n1 = floor(uHarmonic) + 1.0;
  float m1 = floor(uHarmonic * 1.5) + 3.0;
  float n2 = n1 + 2.0;
  float m2 = max(m1 - 1.0, 2.0);
  float morph = 0.5 + 0.5 * sin(t * 0.35 + uAudioLow * 0.65);

  // Mode 1: Primary square-plate Chladni field
  float v1 = mix(chladni(p, n1, m1), chladni(p, n2, m2), morph);
  // Mode 2: Counter-rotated higher harmonic Chladni field
  float v2 = chladni(pRot * (1.35 + 0.25 * uDensity), n1 + 1.0, m1 + 2.0);
  // Mode 3: Circular Bessel-like acoustic standing wave
  float petals = floor(uHarmonic * 2.0) + 4.0;
  float v3 = radialMode(p * (1.15 + 0.1 * sin(t * 0.6)), petals, 3.0 + floor(uDensity * 3.0));

  float d1 = abs(v1);
  float d2 = abs(v2);
  float d3 = abs(v3);

  float lw = max(uLineWidth, 0.5);
  float aa1 = max(fwidth(v1), 0.004) * lw;
  float aa2 = max(fwidth(v2), 0.004) * lw;
  float aa3 = max(fwidth(v3), 0.004) * lw;

  // Crisp luminous filament cores + exponential multi-tier glow
  float core1 = exp(-d1 / (aa1 * 0.85));
  float halo1 = exp(-d1 * (12.0 - 2.5 * uAudioLow)) * 0.55;
  float wide1 = exp(-d1 * 4.5) * 0.20;

  float core2 = exp(-d2 / (aa2 * 0.95)) * 0.72 * uDensity;
  float halo2 = exp(-d2 * 16.0) * 0.35 * uDensity;

  float core3 = exp(-d3 / (aa3 * 1.15)) * 0.58;
  float halo3 = exp(-d3 * 14.0) * 0.26;

  // Bright intersection nodes where standing waves reinforce
  float nodeSpark = pow(clamp(core1 * (core2 + core3 * 0.85) * 1.35, 0.0, 1.0), 0.85);
  float ringNodes = exp(-abs(sin(r * 18.0 - t * 1.4 - uAudioLow * 1.8)) * 18.0) * exp(-abs(v1) * 8.0);

  // Resonant sand micro-particles clinging to nodal filaments
  vec2 grid = floor(uv * 165.0);
  float rnd = hash21(grid + floor(t * 0.35));
  float grainCell = length(fract(uv * 165.0) - 0.5);
  float sandBand = clamp(exp(-d1 * 18.0) + exp(-d2 * 22.0) * 0.65, 0.0, 1.0);
  float twinkle = 0.55 + 0.45 * sin(t * 6.5 + rnd * TAU + uAudioHigh * 4.0);
  float sand = step(0.62 - 0.18 * uAudioHigh, rnd) * (1.0 - smoothstep(0.08, 0.42, grainCell)) * sandBand * twinkle;

  // Fine concentric acoustic wave rings pulsing outward on low frequencies
  float waveRingPhase = fract(r * 3.8 - t * 0.28);
  float acousticRing = exp(-abs(waveRingPhase - 0.5) * 32.0) * (0.22 + 0.45 * uAudioLow) * (1.0 - smoothstep(0.55, 0.92, r));

  // Optional logo center gap (default 0.0 = unified full mandala)
  float centerMask = (uCenterGap > 0.005)
    ? smoothstep(uCenterGap, uCenterGap + 0.09, r)
    : 1.0;
  float outerMask = 1.0 - smoothstep(0.62, 0.96, r);
  float mask = centerMask * outerMask;

  // Spectral palette: Cyan -> Royal Violet -> Hot Gold-White intersections
  float radialMix = clamp(r * 1.25 + 0.16 * sin(a * 2.0 + t * 0.5), 0.0, 1.0);
  vec3 cPrimary = mix(uColorA.rgb, uColorB.rgb, radialMix);
  vec3 cSecondary = mix(uColorB.rgb, uColorA.rgb, 0.5 + 0.5 * sin(r * 8.0 - t * 0.9));
  vec3 cGold = mix(uColorC.rgb, vec3(1.0), 0.35);

  vec3 col = vec3(0.0);
  col += cPrimary * (core1 * 1.15 + halo1 * uGlow + wide1 * uGlow * 0.65);
  col += cSecondary * (core2 * 0.92 + halo2 * uGlow * 0.85);
  col += mix(uColorA.rgb, cGold, 0.38) * (core3 * 0.68 + halo3 * 0.7);
  col += cPrimary * acousticRing;
  col += cGold * (ringNodes * 0.85 + sand * (0.95 + 0.85 * uAudioHigh));
  col += vec3(1.0, 0.97, 0.92) * (nodeSpark * (1.25 + 0.7 * uAudioHigh) + pow(core1, 3.0) * 0.45);

  col *= mask * (0.95 + 0.42 * uAudioLow);

  // Soft shoulder roll-off that preserves pure bright neon cores (no muddy Reinhard!)
  vec3 finalCol = 1.0 - exp(-col * 1.35);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.42, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
