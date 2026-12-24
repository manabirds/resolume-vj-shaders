/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "FF_EFFECT Kaleidoscopic RGB split video distortion with audio glitch",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "uGlitch", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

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
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float aud = pow(clamp(audioBass + audioHigh, 0.0, 1.0), 2.5);

  float r = length(p) / (uZoom + aud * 0.25);
  float a = atan(p.y, p.x) + sin(t) * 0.4;
  float sector = TWO_PI / max(uSegments, 1.0);
  a = abs(mod(a, sector) - 0.5 * sector);

  vec2 ku = vec2(cos(a), sin(a)) * r + 0.5;
  float gLines = sin(ku.y * 80.0 + t * 4.0);
  if (fract(gLines * 4.0) > 0.85) {
    ku.x += (fract(sin(floor(ku.y * 40.0) * 123.45 + t) * 456.78) - 0.5) * uGlitch * 0.1;
  }

  float shift = uAberration * (1.0 + aud * 2.0);
  vec2 dir = normalize(ku - 0.5 + 1e-4);
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(ku + dir * shift, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(ku, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(ku - dir * shift, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }
  gl_FragColor = vec4(col, 1.0);
}
