/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-layer Z-parallax Kleinian Schottky circle-inversion limit set framing a center logo safe zone with RGB dispersion and depth fog.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec2 rotKlein(vec2 p, float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c) * p;
}

vec3 kleinPalette(float t, float pearl) {
  vec3 deep = vec3(0.08, 0.14, 0.58);
  vec3 cyan = vec3(0.08, 0.88, 0.98);
  vec3 violet = vec3(0.68, 0.28, 0.96);
  vec3 pearlWhite = vec3(1.0, 0.95, 0.92);
  vec3 col = mix(deep, cyan, smoothstep(0.0, 0.5, t));
  col = mix(col, violet, smoothstep(0.4, 0.85, t));
  return mix(col, pearlWhite, smoothstep(0.7, 1.0, t) * (0.4 + 0.6 * pearl));
}

float schottkyLimit(vec2 pos, float t, float bass, float lineW) {
  const int MAX_INV = 18;
  vec2 q = pos;
  float r2Init = max(dot(q, q), 1e-5);
  float scale = 1.0;
  if (r2Init < 0.72) {
    float k0 = 0.72 / r2Init;
    q *= k0;
    scale *= k0;
  }

  vec2 cA = vec2(1.05 + 0.08 * sin(t), 0.72 + 0.06 * cos(t));
  float radA = 0.68 + 0.05 * bass;
  float radB = 0.82 + 0.04 * cos(t * 2.0);
  float minDist = 10.0;

  for (int i = 0; i < MAX_INV; i++) {
    q = abs(q);
    if (q.x < q.y) {
      q = q.yx;
    }
    vec2 dA = q - cA;
    float d2A = max(dot(dA, dA), 1e-5);
    if (d2A < radA) {
      float kA = radA / d2A;
      q = cA + dA * kA;
      scale *= kA;
    }
    float q2 = max(dot(q, q), 1e-5);
    if (q2 > 1.65) {
      float kB = radB / q2;
      q *= kB;
      scale *= kB;
    }
    float edgeDist = abs(sqrt(d2A) - sqrt(radA)) / max(scale, 1e-4);
    minDist = min(minDist, edgeDist);
  }

  float ringDist = abs(length(q) - 0.88) / max(scale, 1e-4);
  float d = min(minDist, ringDist);
  float fw = max(fwidth(d), 1e-4);
  float core = smoothstep(lineW + fw * 1.4, 0.0, d);
  float halo = exp(-d / max(lineW * 1.8, 0.008));
  return core * 1.1 + halo * 0.75;
}

vec3 sampleKleinParallax(vec2 uv, float depth, float rotA, float disp, float t, float bass, float lineW, float high) {
  vec2 p = rotKlein(uv * depth, rotA);
  vec2 dir = normalize(uv + vec2(1e-4, 1e-4));
  float rCh = schottkyLimit(p - dir * disp, t, bass, lineW);
  float gCh = schottkyLimit(p, t, bass, lineW);
  float bCh = schottkyLimit(p + dir * disp, t, bass, lineW);
  float fog = exp(-0.58 * max(depth - 1.0, 0.0));
  vec3 tint = kleinPalette(clamp((rCh + gCh + bCh) * 0.25, 0.0, 1.0), high);
  return vec3(rCh, gCh, bCh) * tint * fog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float gain = clamp(uAudioGain, 0.0, 2.0);
  float bass = pow(clamp(audioBass * gain, 0.0, 1.0), 2.5);
  float mid = pow(clamp(audioMed * gain, 0.0, 1.0), 2.5);
  float high = pow(clamp(audioHigh * gain, 0.0, 1.0), 2.5);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);
  float centerMask = smoothstep(safeGap - 0.025, safeGap + 0.085, r);

  vec2 baseUv = uv * uScale;
  float disp = 0.012 * (1.0 + 0.75 * high);
  vec3 nearLayer = sampleKleinParallax(baseUv, 1.0, t * 0.3 + mid * 0.45, disp, t, bass, uLineWidth, high);
  vec3 farLayer = sampleKleinParallax(baseUv, 1.58, -t * 0.2 - mid * 0.35 + 0.785, disp * 1.4, t + 1.57, bass * 0.7, uLineWidth * 1.25, high);

  float pearlRim = exp(-abs(r - (safeGap + 0.03)) * 28.0) * (0.25 + 0.85 * high);
  vec3 col = (nearLayer * 0.95 + farLayer * 0.6) * (0.7 + 0.65 * uGlow + 0.65 * bass);
  col += vec3(0.45, 0.88, 1.0) * pearlRim * uGlow;
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
