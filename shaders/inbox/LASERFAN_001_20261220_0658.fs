/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mainstage concert volumetric laser fan array sweeping from stage horizon on pitch-black background.",
  "CREDIT": "VJ Local Generator (LASERFAN)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "LASERFAN", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBeams", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 14.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 origin = vec2(0.0, -0.52);
  vec2 p = uv - origin;
  float r = length(p);
  float ang = atan(p.x, max(0.001, p.y));
  float smoke = 0.65 + 0.45 * noise(uv * 4.5 + vec2(t * 0.4, -t * 0.7)) * uHaze;

  vec3 accum = vec3(0.0);
  float cnt = clamp(uBeams, 4.0, 14.0);
  for (int i = 0; i < 14; i++) {
    if (float(i) < cnt) {
      float fi = float(i);
      float frac = (fi / max(1.0, cnt - 1.0)) * 2.0 - 1.0;
      float targetAng = frac * uSpread + sin(t * 1.3 + fi * 0.4) * 0.25;
      float da = abs(ang - targetAng);
      float core = exp(-da * (55.0 + r * 35.0)) * 1.4;
      float halo = exp(-da * 14.0) * 0.35 * smoke;
      float atten = exp(-r * 0.85) * smoothstep(-0.54, -0.45, uv.y);
      vec3 c = mix(vec3(0.0, 0.92, 1.0), vec3(1.0, 0.08, 0.68), 0.5 + 0.5 * sin(fi * 0.9 + t * 0.8));
      accum += (vec3(1.0) * core + c * halo) * atten * (1.0 + bass * 1.6);
    }
  }
  vec3 col = acesFilm(accum);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
