/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Intersecting filaments of refractive caustic light ripple continuously edge to edge across the full frame, splitting crisp reciprocal glow cores into delicate red, green, and blue spectral fringes through multi-octave wave warping.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float causticField(vec2 p, float t, float kick) {
  vec2 v = p;
  float intensity = 0.0;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += vec2(
      cos(v.y * 1.4 + t * 0.8 * fi + kick * 0.5) * uWarp / fi,
      sin(v.x * 1.4 - t * 0.7 * fi + kick * 0.5) * uWarp / fi
    );
    float w = sin(v.x + v.y) * cos(v.x - v.y);
    intensity += abs(w);
  }
  return intensity * 0.25;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float disp = uDispersion * (1.0 + kick * 0.8);

  // Chromatic dispersion offsets
  float fR = causticField(p + vec2(disp, 0.0), t, kick);
  float fG = causticField(p, t + 0.1, kick);
  float fB = causticField(p - vec2(disp, 0.0), t + 0.2, kick);

  vec3 col;
  col.r = pow(1.0 / (abs(fR - 0.42) + 0.05), uGlow) * 0.08;
  col.g = pow(1.0 / (abs(fG - 0.42) + 0.05), uGlow) * 0.08;
  col.b = pow(1.0 / (abs(fB - 0.42) + 0.05), uGlow) * 0.08;

  col *= vec3(0.4, 0.85, 1.0) * (1.0 + 1.2 * kick);
  col += vec3(0.05, 0.15, 0.25);

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
