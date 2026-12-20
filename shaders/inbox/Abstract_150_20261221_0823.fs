/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic High-Contrast Swirling Neon Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(audioLow, 0.0, 1.0), 2.5);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float twist = a * vortexTwist + sin(r * 8.0 - t) + cos(uv.x * 4.0 + t);
  vec2 p = vec2(cos(twist), sin(twist)) * r;

  float v = 0.0;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    if (fi > complexity) break;
    v += sin(p.x * (fi * 2.5) + t * fi * 0.4) * cos(p.y * (fi * 2.5) - t * fi * 0.3);
  }

  v += sin(r * 12.0 - t * 2.0) * (0.8 + kick * 1.4);
  vec3 col = palette(v * 0.25 + r * 0.8);
  col += vec3(0.9, 0.2, 0.8) * pow(max(sin(v * 3.1415), 0.0), 3.0) * glowGain;
  col *= smoothstep(0.0, 0.25, r); // Center fade

  gl_FragColor = vec4(col, 1.0);
}
