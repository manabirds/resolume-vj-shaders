/*{
  "DESCRIPTION": "POINCARE_003 - Full-bleed hyperbolic Poincaré disk tessellation v3 (hero) with iridescent curvature glow and edge-to-edge energy",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POINCARE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.65, "MIN": 0.9, "MAX": 3.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.34, "MIN": 0.3, "MAX": 2.3 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.22, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.30, 1.0] }
  ]
}*/


vec2 cMul(vec2 a, vec2 b) {
  return vec2(a.x * b.x - a.y * b.y, a.x * b.y + a.y * b.x);
}


vec2 cDiv(vec2 a, vec2 b) {
  float denom = max(dot(b, b), 0.0001);
  return vec2(a.x * b.x + a.y * b.y, a.y * b.x - a.x * b.y) / denom;
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  // Map full 16:9 viewport into oscillating hyperbolic space
  vec2 z = uv * uScale;
  float drift = 0.28 * sin(t * 0.42);
  vec2 a = vec2(drift * cos(t * 0.31), drift * sin(t * 0.31));
  z = cDiv(z - a, vec2(1.0, 0.0) - cMul(vec2(a.x, -a.y), z));


  float iterGlow = 0.0;
  float lineGlow = 0.0;
  float accPhase = 0.0;


  for (int i = 0; i < 6; i++) {
    float ang = t * 0.14 + float(i) * 0.523599;
    float cs = cos(ang);
    float sn = sin(ang);
    z = mat2(cs, -sn, sn, cs) * z;


    // Circle inversion fold mimicking Poincaré tiling
    float r2 = dot(z, z);
    if (r2 > 0.0001) {
      float inv = 1.0 / (r2 + 0.18);
      z = abs(z) * inv - vec2(0.55, 0.35);
    }


    float dGrid = min(abs(fract(z.x * 1.4) - 0.5), abs(fract(z.y * 1.4) - 0.5));
    lineGlow += exp(-dGrid * 16.0) * 0.32;
    iterGlow += exp(-abs(length(z) - 0.65) * 8.5) * 0.28;
    accPhase += length(z) * 0.65;
  }


  vec3 baseCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(accPhase + t * 0.7));
  vec3 col = baseCol * (lineGlow * 1.15 + iterGlow * 0.85);
  col += mix(uColorGold.rgb, vec3(1.0), 0.38) * pow(max(0.0, lineGlow), 2.0) * (0.65 + 0.55 * uAudioHigh);


  // Keep 16:9 edges bright with subtle harmonic lift
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.11;
  col *= uGlow * (0.94 + 0.30 * uAudioLow);


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}