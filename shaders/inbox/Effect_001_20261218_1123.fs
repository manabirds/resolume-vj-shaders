/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "glitchAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * zoomPulse + audioBass * 0.15;
  float tLoop = mod(TIME * speed * 0.125, 1.0) * 6.2831853;

  vec2 p = uv - 0.5;
  p *= 1.0 - beat;

  float r = length(p);
  float a = atan(p.y, p.x) + sin(tLoop) * 0.2;
  float seg = 6.2831853 / kaleidoSegments;
  a = abs(mod(a, seg) - 0.5 * seg);
  vec2 kUv = vec2(cos(a), sin(a)) * r + 0.5;

  float scan = sin(kUv.y * 80.0 + tLoop * 8.0);
  float glitch = step(0.96, sin(phase * 12.5663706 + kUv.y * 30.0)) * glitchAmp * 0.05;
  kUv.x += glitch * scan;

  float split = rgbSplit * (1.0 + audioHigh * 1.5);
  vec2 offset = vec2(split, 0.0);

  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kUv + offset, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kUv, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kUv - offset, 0.0, 1.0));
  vec3 col = vec3(colR.r, colG.g, colB.b);

  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
