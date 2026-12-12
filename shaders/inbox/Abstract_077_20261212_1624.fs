/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "frequency", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 tCircle = vec2(cos(loopTime), sin(loopTime));

  // Multi-octave domain warping
  vec2 p = uv * frequency;
  vec2 q = vec2(
    sin(p.x + tCircle.x + beat * 0.4),
    cos(p.y + tCircle.y + beat * 0.4)
  );
  vec2 r = vec2(
    sin(p.x + warpStrength * q.x + tCircle.y * 1.5),
    cos(p.y + warpStrength * q.y + tCircle.x * 1.5)
  );

  float f = sin(r.x * 2.5 + loopTime) * cos(r.y * 2.5 - loopTime);
  f = 0.5 + 0.5 * f;

  // Vivid neon color spectrum
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0 + hueShift, 0.33 + hueShift, 0.67 + hueShift);

  vec3 col = palette(f * colorCycle + length(uv) * 0.4 + loopTime * 0.1, a, b, c, d);
  col += vec3(pow(f, 3.0)) * 0.4 * (1.0 + beat);
  col *= glowIntensity;

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
