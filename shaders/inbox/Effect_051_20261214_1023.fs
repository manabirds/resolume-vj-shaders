/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio-Reactive Kaleidoscopic Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic transform
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = floor(slices);
  float seg = 6.2831853 / sym;
  a = mod(a + loopRad * 0.2, seg) - seg * 0.5;
  a = abs(a);

  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  // Glitch jitter on beat phase
  float scanJitter = sin(gl_FragCoord.y * 0.1 + loopRad * 10.0) * 0.005 * glitchIntensity * beatPulse;
  kUV.x += scanJitter;

  // Chromatic Aberration Split
  float split = rgbSplit * (1.0 + beatPulse * 1.5);
  vec2 rUV = clamp(kUV + vec2(split, 0.0), 0.0, 1.0);
  vec2 gUV = clamp(kUV, 0.0, 1.0);
  vec2 bUV = clamp(kUV - vec2(split, 0.0), 0.0, 1.0);

  float colR = IMG_NORM_PIXEL(inputImage, rUV).r;
  float colG = IMG_NORM_PIXEL(inputImage, gUV).g;
  float colB = IMG_NORM_PIXEL(inputImage, bUV).b;

  vec3 col = vec3(colR, colG, colB);

  // Scanline overlay
  float scan = sin(gl_FragCoord.y * 3.14159 * 0.5) * 0.5 + 0.5;
  col *= (1.0 - scanlines * scan * 0.35);

  col = applyHue(col, hueShift);
  gl_FragColor = vec4(col, 1.0);
}
