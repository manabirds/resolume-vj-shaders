/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "kaleidoMode", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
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
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  // Optional seamless kaleidoscopic mirror
  if (kaleidoMode > 0.5) {
    vec2 p = uv - 0.5;
    p = abs(p);
    uv = p + 0.5;
  }

  // Dynamic horizontal glitch slices
  float slice = floor(uv.y * 30.0);
  float sliceOffset = sin(slice * 14.3 + loopTime * 2.0) * cos(slice * 5.1 + loopTime);
  float glitchMask = step(0.82 - glitchIntensity * 0.25 - beat * 0.2, abs(sliceOffset));
  float displaceX = sliceOffset * glitchIntensity * 0.08 * glitchMask;

  // Radial aberration offset vector
  vec2 dir = normalize(uv - 0.5 + 0.0001);
  float splitDist = (rgbSplit + beat * 0.04) * (0.5 + length(uv - 0.5));
  vec2 offset = dir * splitDist + vec2(displaceX, 0.0);

  // RGB split sampling with clamping
  float r = IMG_NORM_PIXEL(inputImage, clamp(uv + offset, 0.0, 1.0)).r;
  float g = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0)).g;
  float b = IMG_NORM_PIXEL(inputImage, clamp(uv - offset, 0.0, 1.0)).b;
  vec3 col = vec3(r, g, b);

  // Subtle CRT scanline feel
  float scan = sin(uv.y * RENDERSIZE.y * 0.75 + loopTime * 4.0);
  col *= 1.0 - scanlines * 0.18 * (scan * 0.5 + 0.5);

  // Hue shift post-processing
  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
