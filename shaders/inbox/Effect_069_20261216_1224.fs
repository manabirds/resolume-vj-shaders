/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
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
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic polar folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + sin(t) * 0.4;
  float segment = 6.2831853 / max(floor(kaleidoSides), 2.0);
  a = mod(a, segment);
  a = abs(a - segment * 0.5);
  vec2 foldedUV = vec2(cos(a), sin(a)) * r;

  // Beat-synced radial zoom
  float scale = 1.0 - zoomPulse * (beat * 0.6 + audioBass * 0.4);
  vec2 centerUV = foldedUV * scale + 0.5;

  // Glitch horizontal slicing locked to BPM phase
  float sliceY = floor(normUV.y * 32.0);
  float sliceHash = fract(sin(sliceY * 123.456 + floor(phase * 4.0)) * 43758.5453);
  float sliceShift = (sliceHash > 0.75) ? (sliceHash - 0.75) * glitchIntensity * 0.15 : 0.0;
  centerUV.x += sliceShift * sin(phase * 6.2831853);

  // RGB chromatic split
  vec2 splitVec = normalize(uv + vec2(0.001)) * (chromaSplit * (1.0 + beat));
  float red   = IMG_NORM_PIXEL(inputImage, clamp(centerUV - splitVec, 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(centerUV, 0.0, 1.0)).g;
  float blue  = IMG_NORM_PIXEL(inputImage, clamp(centerUV + splitVec, 0.0, 1.0)).b;
  vec3 col = vec3(red, green, blue);

  if (hueShift > 0.01) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
