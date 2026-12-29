/*{
  "DESCRIPTION": "SUMINK v3 - Suminagashi domain-warped sumi ink marbling with flowing gold leaf and vermilion currents",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SUMINK", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.4, "MIN": 1.5, "MAX": 7.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x),
    f.y
  );
}

float fbm(vec2 p) {
  float v = 0.0, a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = p * 2.03 + vec2(17.1, 9.2);
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  vec2 q = vec2(fbm(p + vec2(t * 0.22, -t * 0.14)), fbm(p + vec2(5.2 - t * 0.16, 1.3 + t * 0.18)));
  vec2 r = vec2(fbm(p + 3.0 * q + vec2(1.7, 9.2) + t * 0.12), fbm(p + 3.0 * q + vec2(8.3, 2.8) - t * 0.1));
  float f = fbm(p + 2.8 * r);

  float bands = sin(f * 18.0 + q.x * 4.0 - t * 0.8);
  float goldLine = exp(-abs(bands) * 14.0);
  float vermilionLine = exp(-abs(sin(f * 9.0 + r.y * 5.0 + t * 0.6)) * 12.0);
  float indigoWash = smoothstep(0.2, 0.85, f);

  vec3 indigo = vec3(0.08, 0.22, 0.58);
  vec3 gold = vec3(1.0, 0.78, 0.28);
  vec3 verm = vec3(0.95, 0.22, 0.18);
  vec3 col = indigo * indigoWash * 0.85 + gold * goldLine * 1.25 + verm * vermilionLine * 0.78;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
