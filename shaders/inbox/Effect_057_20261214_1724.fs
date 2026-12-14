/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glitch Kaleido RGB Split Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);

  float r = length(p);
  float a = atan(p.y, p.x) + sin(t) * 0.3;
  float seg = 6.2831853 / floor(kaleidoSlices);
  a = mod(a, seg);
  a = abs(a - 0.5 * seg);
  vec2 kUv = vec2(cos(a), sin(a)) * r;
  kUv.x *= RENDERSIZE.y / RENDERSIZE.x;
  vec2 finalUv = kUv * (1.0 - zoomPulse * (beat * 0.4 + audioBass * 0.3)) + 0.5;

  float glitchLine = step(0.92, fract(sin(dot(floor(uv.yy * 40.0), vec2(12.9898, 78.233))) * 43758.5453 + t));
  vec2 offset = vec2((glitchLine * glitchAmount * 0.08) * sin(t * 3.0), 0.0);
  float split = rgbSplit * (1.0 + 1.5 * beat + audioHigh);

  vec4 cr = IMG_NORM_PIXEL(inputImage, clamp(finalUv + offset + vec2(split, 0.0), 0.0, 1.0));
  vec4 cg = IMG_NORM_PIXEL(inputImage, clamp(finalUv + offset, 0.0, 1.0));
  vec4 cb = IMG_NORM_PIXEL(inputImage, clamp(finalUv + offset - vec2(split, 0.0), 0.0, 1.0));

  vec3 col = vec3(cr.r, cg.g, cb.b);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
