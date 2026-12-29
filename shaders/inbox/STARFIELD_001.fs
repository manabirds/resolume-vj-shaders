/*{
  "DESCRIPTION": "STARFIELD_001 - Full-bleed multi-layer parallax warp starfield v3 with glowing nebula dust and twinkling hyperspace stars",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["STARFIELD", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.12, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.82, 0.22, 1.0, 1.0] },
    { "NAME": "uColorStar", "TYPE": "color", "DEFAULT": [1.0, 0.94, 0.72, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

vec3 starLayer(vec2 uv, float scale, float t) {
  vec2 gv = fract(uv * scale) - 0.5;
  vec2 id = floor(uv * scale);
  vec3 outCol = vec3(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 offs = vec2(float(x), float(y));
      float n = hash21(id + offs);
      float size = fract(n * 345.32);
      vec2 starPos = offs + (vec2(n, fract(n * 34.0)) - 0.5) * 0.72;
      float d = length(gv - starPos);
      float twinkle = 0.55 + 0.45 * sin(t * 4.0 + n * 28.0);
      float star = exp(-d * (22.0 / max(size, 0.25))) * size * twinkle;
      vec3 sCol = mix(uColorA.rgb, uColorStar.rgb, fract(n * 19.7));
      outCol += sCol * star * 1.15;
    }
  }
  return outCol;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float depth = fract(fi * 0.25 + t * 0.28);
    float scale = mix(12.0, 1.8, depth);
    float fade = smoothstep(0.0, 0.2, depth) * (1.0 - smoothstep(0.75, 1.0, depth));
    col += starLayer(uv + fi * 1.7, scale, t) * fade;
  }

  // Soft cosmic dust sheen
  float dust = 0.14 * (0.5 + 0.5 * sin(uv.x * 2.5 + t * 0.3) * cos(uv.y * 2.5 - t * 0.2));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(uv.x + t * 0.2)) * dust;

  col *= uGlow * (0.94 + 0.32 * uAudioLow + 0.25 * uAudioHigh);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
