/*{
  "DESCRIPTION": "LISSAJOUS v3 - Multi-harmonic phosphor Lissajous ribbons with sweeping phase trails and neon bloom",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LISSAJOUS", "Oscilloscope", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFreqX", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFreqY", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.35, 0.72)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  vec2 scale = vec2(0.76, 0.42);
  float fx = max(1.0, uFreqX);
  float fy = max(1.0, uFreqY);

  for (int layer = 0; layer < 3; layer++) {
    float fl = float(layer);
    float dMin = 10.0;
    float bestS = 0.0;
    float phase = t * (0.65 + fl * 0.14) + fl * 1.15;

    for (int i = 0; i < 64; i++) {
      float s = float(i) / 64.0 * 6.2831853;
      vec2 pt = vec2(
        sin(fx * s + phase),
        sin((fy + fl * 0.5) * s + phase * 0.65 + fl)
      ) * (scale - fl * 0.07);
      float d = length(uv - pt);
      if (d < dMin) {
        dMin = d;
        bestS = s;
      }
    }

    float trace = exp(-dMin * 52.0) + exp(-dMin * 12.0) * 0.32;
    float bead = 0.65 + 0.35 * sin(bestS * 8.0 - t * 3.5 + fl);
    col += pal(fl * 0.24 + bestS * 0.159 + t * 0.08) * trace * bead;
  }

  vec2 g = abs(fract(uv * 10.0 - 0.5) - 0.5) / max(0.001, fwidth(uv.x * 10.0));
  float grid = exp(-min(g.x, g.y) * 1.6) * 0.14;
  col += pal(0.55 + length(uv) * 0.2) * grid;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
