/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Kaleido Glitch Effect",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 },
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

  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  float r = length(p);
  float a = atan(p.y, p.x) + sin(loopTime) * 0.25;
  float seg = 6.2831853 / floor(kaleidoSegments);
  a = abs(mod(a, seg) - 0.5 * seg);
  vec2 kUV = vec2(cos(a), sin(a)) * r;
  kUV.x /= (RENDERSIZE.x / RENDERSIZE.y);
  kUV += 0.5;

  float zoom = 1.0 - zoomPulse * beat;
  kUV = (kUV - 0.5) * zoom + 0.5;

  float glitchLine = floor(kUV.y * 32.0);
  float glitchRand = sin(glitchLine * 43.123 + loopTime * 2.0);
  float glitchTrigger = step(0.7, fract(glitchRand * 5.0 + beat * 0.5)) * glitchAmount;
  kUV.x += glitchTrigger * sin(loopTime * 8.0 + glitchLine) * 0.05;

  vec2 offset = normalize(p + 0.0001) * (chromaSplit + glitchTrigger * 0.03);
  float red = IMG_NORM_PIXEL(inputImage, clamp(kUV + offset, 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0)).g;
  float blue = IMG_NORM_PIXEL(inputImage, clamp(kUV - offset, 0.0, 1.0)).b;
  vec3 col = vec3(red, green, blue);

  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    col = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  gl_FragColor = vec4(col, 1.0);
}
