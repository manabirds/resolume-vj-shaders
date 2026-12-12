/*{
  "ISFVSN": "2.0",
  "TYPE": "image",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchSlice", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  float r = length(uv) / (zoom + beat * 0.25);
  float a = atan(uv.y, uv.x) + t * 0.2;
  float seg = 6.2831853 / symmetry;
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r;

  float slice = floor(gl_FragCoord.y * 0.05 + t * 3.0);
  float noise = sin(slice * 133.7) * glitchSlice * step(0.7, fract(sin(slice * 45.1) * 43758.5453));
  kUV.x += noise * (0.05 + 0.08 * beat);

  vec2 baseTex = kUV + 0.5;
  float split = chromaSplit * (1.0 + beat * 2.0);
  vec2 dir = normalize(kUV + 0.001) * split;

  float cr = IMG_NORM_PIXEL(inputImage, clamp(baseTex + dir, 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(baseTex, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(baseTex - dir, 0.0, 1.0)).b;
  vec3 col = vec3(cr, cg, cb);

  if (hueShift > 0.01) {
    col = hsv(vec3(hueShift, 0.8, max(col.r, max(col.g, col.b)))) + col * 0.5;
  }
  gl_FragColor = vec4(col, 1.0);
}
