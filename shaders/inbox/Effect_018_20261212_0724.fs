/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceGlitch", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.7;
  
  vec2 uv = texUV - 0.5;
  uv.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  // Musical radial zoom warp
  float zoom = 1.0 - beat * zoomPulse * 0.25;
  uv *= zoom;
  
  // Kaleidoscopic mirror folding
  if (kaleidoSegments > 1.5) {
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float seg = 6.2831853 / kaleidoSegments;
    a = abs(mod(a + loopT * 0.1, seg) - seg * 0.5);
    uv = vec2(cos(a), sin(a)) * r;
  }
  
  uv.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 baseUV = uv + 0.5;
  
  // Horizontal slice displacement
  float slice = step(0.7, fract(baseUV.y * 14.0 + loopT * 2.0)) * sliceGlitch * 0.05 * sin(loopT * 4.0);
  baseUV.x += slice;
  
  // RGB Chromatic Aberration Split
  float split = rgbSplit * (1.0 + beat * 0.8);
  vec2 dir = normalize(baseUV - 0.5 + vec2(0.001));
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(baseUV + dir * split, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(baseUV - dir * split, 0.0, 1.0));
  
  vec3 finalCol = vec3(colR.r, colG.g, colB.b);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalCol);
    hsv.x = fract(hsv.x + hueShift);
    finalCol = hsv2rgb(hsv);
  }
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
