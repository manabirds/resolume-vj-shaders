/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowBoost", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "baseHue", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  // Logarithmic spiral domain warp
  float angleMod = a + swirlTwist * log(r + 0.05) - t;
  vec2 warpedUv = vec2(cos(angleMod), sin(angleMod)) * r;

  float v1 = sin(warpedUv.x * 8.0 + cos(t));
  float v2 = cos(warpedUv.y * 8.0 + sin(t));
  float plasma = sin(v1 + v2 + r * 10.0 + beat * 2.0);

  vec3 col = palette(
    plasma * colorSpread + baseHue + hueShift,
    vec3(0.5, 0.5, 0.5),
    vec3(0.5, 0.5, 0.5),
    vec3(1.0, 1.0, 1.0),
    vec3(0.0, 0.33, 0.67)
  );

  // Vortex eye core glow
  float core = exp(-r * 3.5) * (1.2 + beat * 0.8);
  col = col * (0.7 + 0.6 * plasma) * glowBoost + vec3(1.0, 0.8, 0.4) * core;

  gl_FragColor = vec4(col, 1.0);
}
