/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous drifting Japanese sakura petals and glowing wind ribbons on pure black background.",
  "CREDIT": "VJ Local Generator (SAKURAFLOW)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SAKURAFLOW", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uWind", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

mat2 rot2(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float hash11(float n) { return fract(sin(n * 127.1) * 43758.5453); }
vec3 acesFilm(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);

  // Glowing silk wind ribbon
  float ribY = sin(uv.x * 3.5 - t * 1.4) * 0.22 + cos(uv.x * 6.0 + t * 0.9) * 0.08;
  float rib = exp(-abs(uv.y - ribY) * 24.0) * (0.4 + mid * 0.8);
  col += vec3(1.0, 0.42, 0.76) * rib;

  // 24 constant-loop sakura petals
  for (int i = 0; i < 24; i++) {
    if (float(i) < uDensity) {
      float fi = float(i) + 1.0;
      float seedX = hash11(fi * 13.7);
      float seedY = hash11(fi * 29.3);
      float spd = 0.22 + hash11(fi * 7.1) * 0.35;
      vec2 pos = vec2(
        fract(seedX + t * spd * 0.55 * uWind) * 2.4 - 1.2,
        fract(seedY - t * spd * 0.45) * 1.4 - 0.7
      );
      pos.y += sin(t * 2.2 + fi) * 0.06;
      vec2 p = rot2(t * (1.2 + seedX * 2.0) + fi) * (uv - pos);
      // Petal SDF with notched tip
      p.x *= 1.65;
      float notch = smoothstep(0.0, 0.04, p.y) * 0.012 * exp(-abs(p.x) * 45.0);
      float d = length(p) - (0.032 + 0.018 * hash11(fi * 3.3)) + notch;
      float petal = smoothstep(0.008, -0.004, d);
      float glow = exp(-max(0.0, d) * 45.0) * (0.55 + mid * 0.9);
      vec3 pc = mix(vec3(1.0, 0.38, 0.72), vec3(1.0, 0.92, 0.96), clamp(p.y * 14.0 + 0.5, 0.0, 1.0));
      col += pc * (petal * 1.15 + glow * 0.6);
    }
  }
  col = acesFilm(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
