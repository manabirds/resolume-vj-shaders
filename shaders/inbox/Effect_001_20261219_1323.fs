/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glitch Kaleidoscopic RGB Prism Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "folds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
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
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTau = cycle * 6.2831853;
  float bassKick = pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.3;
  float beatPunch = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2;

  // Kaleidoscopic mirror folding
  float angle = atan(p.y, p.x) + sin(loopTau) * 0.5;
  float r = length(p) / (zoom + bassKick);
  float segment = 6.2831853 / floor(folds);
  angle = abs(mod(angle, segment) - segment * 0.5);
  vec2 foldedP = vec2(cos(angle), sin(angle)) * r;
  foldedP.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 sampleUV = foldedP + 0.5;

  // BPM synced scanline glitch displacement
  float scan = sin(sampleUV.y * 60.0 + loopTau * 4.0);
  float glitchBlock = step(0.92, sin(floor(sampleUV.y * 18.0) + loopTau * 2.0));
  float disp = glitchBlock * (scan * 0.04 * glitchIntensity) + beatPunch * 0.02 * sin(sampleUV.y * 120.0);
  sampleUV.x += disp;

  // RGB Chromatic Aberration Split
  float split = chromaSplit * (1.0 + bassKick * 2.0);
  vec2 dir = normalize(sampleUV - 0.5 + 1e-4);
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + dir * split, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - dir * split, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
