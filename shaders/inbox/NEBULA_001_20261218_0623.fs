/*{
  "DESCRIPTION": "NEBULA_001 - Full-bleed cosmic plasma nebula v3 with layered swirling fBm clouds and twinkling deep-space stars",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["NEBULA", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.85, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.82, 0.14, 0.96, 1.0] },
    { "NAME": "uColorCore", "TYPE": "color", "DEFAULT": [1.0, 0.62, 0.24, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 m = mat2(0.80, -0.60, 0.60, 0.80);
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = m * p * 2.04 + vec2(1.7, 9.2);
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale;
  vec2 warp = vec2(
    fbm(p + vec2(t * 0.22, -t * 0.14)),
    fbm(p + vec2(-t * 0.18, t * 0.25) + 4.3)
  );
  float n1 = fbm(p + warp * 1.45 + vec2(t * 0.12, t * 0.08));
  float n2 = fbm(p * 1.35 - warp * 1.15 - vec2(t * 0.16, -t * 0.10));

  float wispA = pow(max(0.0, n1), 1.8);
  float wispB = pow(max(0.0, n2), 2.1);
  float ridge = exp(-abs(n1 - n2) * 10.0) * 0.72;

  vec3 col = uColorA.rgb * wispA * 1.15 + uColorB.rgb * wispB * 1.25;
  col += mix(uColorCore.rgb, vec3(1.0), 0.35) * ridge * (0.75 + 0.55 * uAudioLow);

  // Twinkling cosmic starfield across full frame
  vec2 sg = uv * 18.0 + vec2(t * 0.08, -t * 0.05);
  vec2 sid = floor(sg);
  vec2 sf = fract(sg) - 0.5;
  float sr = hash21(sid);
  float starMask = step(0.84, sr);
  vec2 spos = (vec2(fract(sr * 13.7), fract(sr * 29.3)) - 0.5) * 0.7;
  float sd = length(sf - spos);
  float twinkle = 0.55 + 0.45 * sin(t * 4.2 + sr * 40.0);
  float star = exp(-sd * 28.0) * starMask * twinkle;
  col += mix(vec3(1.0), uColorA.rgb, 0.3) * star * (1.2 + 0.8 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
