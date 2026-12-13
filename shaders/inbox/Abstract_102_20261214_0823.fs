/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "fluidDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.6 + 0.4 * audioBass);

  // Seamless cyclic circle domain warping
  vec2 warp = vec2(sin(a * 2.0 + t), cos(a * 2.0 - t)) * (0.35 + pulse * 0.1);
  vec2 p = uv * fluidDensity + warp;

  // Swirling plasma vortex equations
  float v1 = sin(p.x * 2.5 + sin(t + p.y * vortexTwist));
  float v2 = cos(p.y * 2.5 + cos(t - p.x * vortexTwist));
  float v3 = sin(length(p) * 3.0 - t * 2.0);
  float plasma = (v1 + v2 + v3) / 3.0;

  // Vivid high-saturation color bands
  float hueVal = fract(plasma * colorCycle + tLoop + hueShift);
  vec3 col = hsv(hueVal, 0.9, 1.0) * (0.65 + 0.35 * sin(plasma * 6.2831853));

  // Core vortex neon boost
  float vortexCore = 0.04 / (r + 0.08) * glowGain * (1.0 + pulse);
  col += hsv(0.55 + hueShift, 0.8, 1.0) * vortexCore;

  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
