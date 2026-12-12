/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [1.0, 1.0, 1.0, 1.0] }
  ]
}*/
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

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.5;
  
  // Radial Kaleidoscopic fold
  float r = length(p);
  float a = atan(p.y, p.x) + sin(loopT) * 0.25;
  float seg = 6.2831853 / floor(kaleidoSegments);
  a = abs(mod(a, seg) - 0.5 * seg);
  vec2 foldedP = vec2(cos(a), sin(a)) * r;
  foldedP.x /= RENDERSIZE.x / RENDERSIZE.y;
  
  // Zoom & chromatic displacement
  float scale = 1.0 - beat * zoomPulse;
  vec2 centerUV = foldedP * scale + 0.5;
  float split = chromaSplit * (1.0 + beat * 1.5);
  
  vec2 rUV = clamp(centerUV + vec2(split, 0.0), 0.0, 1.0);
  vec2 gUV = clamp(centerUV, 0.0, 1.0);
  vec2 bUV = clamp(centerUV - vec2(split, 0.0), 0.0, 1.0);
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, rUV);
  vec4 colG = IMG_NORM_PIXEL(inputImage, gUV);
  vec4 colB = IMG_NORM_PIXEL(inputImage, bUV);
  
  vec3 col = vec3(colR.r, colG.g, colB.b) * tintColor.rgb;
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
