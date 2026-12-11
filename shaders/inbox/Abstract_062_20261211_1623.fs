/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexSwirl", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "warpComplexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.8, "MAX": 2.0 },
    { "NAME": "glowLevel", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
  
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.4;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Polar vortex twist
  uv = vec2(cos(a + r * vortexSwirl), sin(a + r * vortexSwirl)) * r;
  
  // Domain Warping
  vec2 q = vec2(sin(uv.x * warpComplexity + tCirc.x), cos(uv.y * warpComplexity + tCirc.y));
  vec2 warped = uv + 0.3 * q + vec2(cos(r * 4.0 - t), sin(r * 4.0 - t)) * (0.2 + beat * 0.15);
  
  float f = sin(warped.x * 5.0 + t) * cos(warped.y * 5.0 - t);
  f += 0.5 * sin((warped.x + warped.y) * 8.0 + tCirc.y * 2.0);
  
  // Color mapping
  vec3 aCol = vec3(0.5, 0.5, 0.5);
  vec3 bCol = vec3(0.5 * saturation);
  vec3 cCol = vec3(1.0, 1.0, 1.0);
  vec3 dCol = vec3(0.1 + hueShift, 0.4 + hueShift, 0.7 + hueShift);
  vec3 col = palette(f + r * 0.5, aCol, bCol, cCol, dCol);
  
  col = pow(col, vec3(contrastBoost));
  col += vec3(0.1, 0.3, 0.6) * (1.0 / (r + 0.2)) * 0.08 * glowLevel;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
