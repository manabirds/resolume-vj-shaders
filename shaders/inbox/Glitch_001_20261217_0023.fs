/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Neon Data Stream Glitch",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float pseudoHash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float pattern(vec2 uv, float t) {
  vec2 grid = floor(uv * gridScale);
  float n = pseudoHash(grid + floor(t * 8.0));
  float wave = sin(uv.y * 10.0 + t * 6.2831853) * 0.5 + 0.5;
  float data = step(0.6, fract(uv.x * 3.0 + uv.y * 20.0 + t * 2.0));
  return mix(wave, n, 0.4) * data;
}

void main() {
  float minDim = min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / minDim;
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
  
  // Horizontal slice displacement
  float sliceId = floor(uv.y * sliceDensity);
  float sliceNoise = pseudoHash(vec2(sliceId, floor(tCircle.x * 5.0)));
  float shift = (sliceNoise - 0.5) * 0.2 * glitchAmount * (1.0 + beat * 0.5);
  if (sliceNoise > 0.7) uv.x += shift;
  
  // RGB Shift rendering
  vec2 offset = vec2(rgbSplit * (0.5 + 0.5 * tCircle.y) * glitchAmount, 0.0);
  float r = pattern(uv + offset, tCircle.x);
  float g = pattern(uv, tCircle.x);
  float b = pattern(uv - offset, tCircle.x);
  
  vec3 col = vec3(r, g, b);
  col += vec3(glowIntensity * 0.3) * pattern(uv * 1.5, tCircle.y);
  col = hsv2rgb(vec3(hueShift + col.r * 0.2, 0.8, col.r * 0.5 + col.g * 0.5 + col.b * 0.5));
  col *= (1.0 + beat * 0.4);
  
  gl_FragColor = vec4(col, 1.0);
}
