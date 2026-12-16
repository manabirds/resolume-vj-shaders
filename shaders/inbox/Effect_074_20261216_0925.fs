/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 normCoord = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  // Kaleidoscopic Angular Fold
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float seg = 6.2831853 / kaleidoFolds;
  a = abs(mod(a + loopAng * 0.1, seg) - seg * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * (r * (1.0 - zoomWarp * beat * 0.3));

  // Slice Glitch Offset
  float slice = step(0.85, fract(sin(floor(kUV.y * 30.0) + loopProgress * 16.0) * 43758.5453));
  kUV.x += (slice - 0.5) * 0.08 * glitchAmount * (1.0 + audioHigh);

  // Remap back to 0..1 sampling coordinate
  vec2 targetUV = clamp(kUV + 0.5, 0.0, 1.0);
  float split = rgbSplit * (1.0 + beat);

  float colR = IMG_NORM_PIXEL(inputImage, clamp(targetUV + vec2(split, 0.0), 0.0, 1.0)).r;
  float colG = IMG_NORM_PIXEL(inputImage, clamp(targetUV, 0.0, 1.0)).g;
  float colB = IMG_NORM_PIXEL(inputImage, clamp(targetUV - vec2(split, 0.0), 0.0, 1.0)).b;

  vec3 col = vec3(colR, colG, colB);
  if (hueShift > 0.01) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
