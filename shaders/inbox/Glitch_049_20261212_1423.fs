/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "dataIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float renderPattern(vec2 p, float t) {
  float slice = floor(p.y * sliceDensity);
  float h = hash12(vec2(slice, floor(t * 8.0)));
  float shift = (h - 0.5) * 0.4 * step(0.65, sin(t * 3.14159 + slice));
  p.x += shift;
  
  // Cyber matrix data bands
  float band = step(0.5, sin(p.x * 30.0 + sin(p.y * 10.0 + t * 6.2831853)));
  float grid = step(0.92, fract(p.x * 12.0)) + step(0.92, fract(p.y * 24.0));
  return max(band * 0.8, grid * 0.9);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.7;
  
  float split = rgbSplit * (1.0 + beat * 1.5);
  
  // Chromatic split sampling
  float r = renderPattern(uv + vec2(split, 0.0), t);
  float g = renderPattern(uv, t);
  float b = renderPattern(uv - vec2(split, 0.0), t);
  
  // Composite color with Cyberpunk palette
  vec3 col = r * magentaColor.rgb + b * cyanColor.rgb + vec3(g * 0.6);
  
  // Horizontal high-speed scanlines
  float scanline = sin(uv.y * 180.0 + t * 10.0) * 0.15;
  col -= scanline;
  
  // Central focus vignette
  col *= (1.2 - length(uv) * 0.65) * dataIntensity;
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
