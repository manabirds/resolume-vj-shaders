/*{
  "DESCRIPTION": "MOIRE v3 - Counter-drifting concentric moire interference rings with prismatic beat harmonics",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MOIRE", "Optical", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 38.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 c1 = vec2(0.28 * sin(t * 0.7), 0.18 * cos(t * 0.55));
  vec2 c2 = vec2(-0.28 * sin(t * 0.6), 0.18 * sin(t * 0.65));
  vec2 c3 = vec2(0.14 * cos(t * 0.9), -0.22 * cos(t * 0.5));

  float r1 = sin(length(uv - c1) * uDensity - t * 2.2);
  float r2 = sin(length(uv - c2) * uDensity * 1.04 + t * 1.9);
  float r3 = sin(length(uv - c3) * uDensity * 0.96 - t * 1.5);

  float m = abs(r1 + r2 + r3) / 3.0;
  float sharp = pow(max(0.0, m), 1.8) * 1.35;
  float edge = exp(-abs(r1 * r2) * 8.0) * 0.35;
  vec3 col = pal(r1 * 0.18 + r2 * 0.18 + length(uv) * 0.25 + t * 0.06) * (sharp + edge);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
