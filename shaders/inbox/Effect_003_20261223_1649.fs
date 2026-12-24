/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glitch Kaleido Prism Effect",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "radialZoom", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1e-10;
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

  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPunch = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.6;

  // Kaleidoscopic polar folding
  float r = length(p);
  float a = atan(p.y, p.x) + sin(loopT) * 0.3;
  float seg = 6.2831853 / max(2.0, floor(slices));
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kP = vec2(cos(a), sin(a)) * r;

  // Radial pulse and glitch displacement
  float zoom = 1.0 + radialZoom * beatPunch + sin(loopT * 2.0) * 0.1;
  kP /= zoom;
  kP.x /= (RENDERSIZE.x / RENDERSIZE.y);
  vec2 baseUv = kP + 0.5;

  // Scanline glitch
  float scanline = sin(baseUv.y * 120.0 + loopT * 10.0);
  float gTrigger = step(0.85, fract(sin(floor(baseUv.y * 30.0) * 451.2 + loopT) * 912.4));
  baseUv.x += gTrigger * scanline * glitchAmount * (0.04 + beatPunch * 0.06);

  // Chromatic aberration
  vec2 disp = normalize(baseUv - 0.5 + 1e-5) * (chromaSplit * (1.0 + beatPunch * 1.5));
  float colR = IMG_NORM_PIXEL(inputImage, clamp(baseUv + disp, 0.0, 1.0)).r;
  float colG = IMG_NORM_PIXEL(inputImage, clamp(baseUv, 0.0, 1.0)).g;
  float colB = IMG_NORM_PIXEL(inputImage, clamp(baseUv - disp, 0.0, 1.0)).b;
  vec3 col = vec3(colR, colG, colB);

  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
