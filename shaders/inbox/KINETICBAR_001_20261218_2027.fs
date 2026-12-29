/*{
  "DESCRIPTION": "KINETICBAR v3 - Choreographed 3D-tilted neon light bars with harmonic wave ripples and floor glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KINETICBAR", "Kinetic", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBars", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int bars = int(clamp(uBars, 8.0, 32.0));
  float span = 1.6;

  for (int i = 0; i < 32; i++) {
    if (i >= bars) break;
    float fi = float(i) / max(1.0, float(bars - 1));
    float x = (fi - 0.5) * span;
    float h = 0.14 + 0.24 * (0.5 + 0.5 * sin(t * 2.2 + fi * 6.28318 * 1.5))
            * (0.65 + 0.35 * cos(t * 1.3 - fi * 9.0));
    float tilt = 0.16 * sin(t * 1.4 + fi * 5.0);
    vec2 p = uv - vec2(x, 0.06 * sin(t * 1.8 + fi * 7.0));
    float cs = cos(tilt), sn = sin(tilt);
    p = mat2(cs, -sn, sn, cs) * p;

    float d = sdBox(p, vec2(0.018, h));
    float core = exp(-max(0.0, d) * 65.0);
    float bloom = exp(-max(0.0, d) * 14.0) * 0.36;
    col += pal(fi * 0.78 + t * 0.09) * (core * 0.95 + bloom);
  }

  col += pal(0.55 + uv.x * 0.3) * exp(-abs(uv.y) * 18.0) * 0.18;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
