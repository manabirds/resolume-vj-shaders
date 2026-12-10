/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "mandalaZoom", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.4;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic mirror folding
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a + loopT * 0.25, sector) - sector * 0.5);
  a += sin(r * mandalaZoom - loopT) * twist * 0.15;

  vec2 p = vec2(cos(a), sin(a)) * r * mandalaZoom;
  vec3 col = vec3(0.01, 0.015, 0.025);

  // Recursive sacred rings & geometric polygons
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float radius = fi * 0.22 * (1.0 + beat * 0.08);
    float circleDist = abs(length(p) - radius);
    float hexDist = abs(max(abs(p.x) * 0.866025 + abs(p.y) * 0.5, abs(p.y)) - radius * 0.95);
    float shapeDist = min(circleDist, hexDist);
    float line = 0.007 / (shapeDist + 0.005);
    vec3 c = mix(accentColor.rgb, coreColor.rgb, sin(fi * 0.8 + loopT) * 0.5 + 0.5);
    col += c * line * glowIntensity * 0.25;
  }

  // Radiating rays
  float ray = pow(clamp(sin(a * symmetry + loopT), 0.0, 1.0), 8.0);
  col += accentColor.rgb * ray * exp(-r * 2.5) * 0.8 * glowIntensity;

  // Luminous core bloom
  float core = 0.02 / (r + 0.03);
  col += mix(coreColor.rgb, vec3(1.0), 0.5) * core * (0.8 + beat);

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
