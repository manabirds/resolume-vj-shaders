/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceDisplace", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "kaleidoFold", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 8.0 },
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
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.8 + audioBass * 0.6;

  vec2 centeredUV = uv - 0.5;
  centeredUV.x *= RENDERSIZE.x / RENDERSIZE.y;

  // Kaleidoscopic mirror folding
  if (kaleidoFold > 1.0) {
    float a = atan(centeredUV.y, centeredUV.x);
    float r = length(centeredUV);
    float sector = 6.2831853 / floor(kaleidoFold);
    a = abs(mod(a, sector) - 0.5 * sector);
    centeredUV = vec2(cos(a), sin(a)) * r;
    uv = centeredUV * vec2(RENDERSIZE.y / RENDERSIZE.x, 1.0) + 0.5;
  }

  // BPM synced slice displacement
  float sliceNoise = sin(uv.y * 32.0 + t * 4.0) * cos(uv.y * 8.0 - t);
  float sliceTrigger = step(0.7, fract(sliceNoise * 2.5));
  float sliceOffset = (fract(sliceNoise * 5.0) - 0.5) * sliceDisplace * 0.08 * sliceTrigger * (1.0 + beat);
  uv.x += sliceOffset;

  // Radial lens pulse
  vec2 cDist = uv - 0.5;
  uv += cDist * (dot(cDist, cDist) * radialWarp * (0.3 + beat * 0.5));

  // Chromatic split
  float split = rgbSplit * (1.0 + beat);
  vec2 splitDir = normalize(cDist + 0.0001);
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(uv + splitDir * split, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(uv - splitDir * split, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
