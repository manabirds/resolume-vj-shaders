/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "DESCRIPTION": "RGB Chromatic Kaleidoscope Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }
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
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = normUV - 0.5;
  
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  // Kaleidoscopic mirror folding
  if (kaleidoSegments > 1.5) {
    float r = length(p);
    float a = atan(p.y, p.x);
    float tau = 6.2831853;
    float seg = tau / floor(kaleidoSegments);
    a = abs(mod(a + t * 0.2, seg) - seg * 0.5);
    p = vec2(cos(a), sin(a)) * r;
  }
  
  // Audio-reactive radial warp
  float warp = 1.0 - (zoomWarp * 0.3 * sin(length(p) * 6.0 - t) + beat * audioBass * 0.15);
  p *= warp;
  
  // Scanline glitch slices
  float slice = floor(normUV.y * 28.0 + t);
  float glitch = sin(slice * 37.1) * step(0.85, sin(slice * 12.7 + t * 2.0)) * glitchIntensity * 0.05;
  p.x += glitch;
  
  vec2 uv = p + 0.5;
  
  // RGB Chromatic Aberration sampling
  float split = aberration * (1.0 + beat * audioBass * 2.0);
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(uv + vec2(split, 0.0), 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(uv - vec2(split, 0.0), 0.0, 1.0)).b;
  vec3 col = vec3(rCol, gCol, bCol);
  
  // Scanline overlay
  col *= 0.9 + 0.1 * sin(normUV.y * RENDERSIZE.y * 1.5);
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
