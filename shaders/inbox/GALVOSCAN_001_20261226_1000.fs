/*{
  "DESCRIPTION": "GALVOSCAN v3 - High-speed galvo laser projection traces drawing sharp neon vector loops and trails",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GALVOSCAN", "Laser", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.36, 0.72)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  float k = max(2.0, uComplexity);
  float dMin = 10.0;
  float bestS = 0.0;

  for (int i = 0; i < 64; i++) {
    float s = float(i) / 64.0 * 6.2831853;
    float rad = 0.34 + 0.19 * sin(k * s + t * 1.4) + 0.09 * cos((k - 2.0) * s - t * 1.9);
    vec2 pt = vec2(cos(s + t * 0.35), sin(s - t * 0.22)) * rad;
    pt.x *= 1.35;
    float d = length(uv - pt);
    if (d < dMin) {
      dMin = d;
      bestS = s;
    }
  }

  float core = exp(-dMin * 58.0);
  float halo = exp(-dMin * 13.0) * 0.42;
  float scanHead = 0.65 + 0.35 * sin(bestS * 2.0 - t * 5.0);
  col += pal(bestS * 0.159 + t * 0.1) * (core * 1.4 + halo) * scanHead;

  float innerRing = exp(-abs(length(uv * vec2(0.75, 1.0)) - 0.28 - 0.05 * sin(t * 2.0)) * 34.0);
  col += pal(0.54 + t * 0.08) * innerRing * 0.65;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
