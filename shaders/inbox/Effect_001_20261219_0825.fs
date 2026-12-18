/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 },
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
  vec2 rawUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float rZoom = 1.0 - (zoomPulse * 0.5 * beat + audioBass * 0.2);
  uv *= rZoom;

  float r = length(uv);
  float a = atan(uv.y, uv.x) + loopAngle * 0.25;
  float seg = 6.2831853 / segments;
  a = abs(mod(a, seg) - 0.5 * seg);
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  float sliceY = floor(kUV.y * 30.0);
  float sliceRand = sin(sliceY * 133.0 + floor(phase * 8.0) * 45.0);
  float glitch = step(0.85, fract(sliceRand)) * (fract(sliceRand * 31.0) - 0.5) * glitchAmount;
  kUV.x += glitch;

  vec2 splitOffset = normalize(uv + 0.0001) * (chromaSplit + beat * 0.02 + audioHigh * 0.015);
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kUV + splitOffset, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kUV - splitOffset, 0.0, 1.0));
  vec3 finalRGB = vec3(colR.r, colG.g, colB.b);

  if (hueShift > 0.01) {
    vec3 hsv = rgb2hsv(finalRGB);
    hsv.x = fract(hsv.x + hueShift);
    finalRGB = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(clamp(finalRGB, 0.0, 1.0), 1.0);
}
