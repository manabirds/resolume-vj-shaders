/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Prism Kaleidoscope & Chromatic Warp Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.8, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.35;
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float seg = 6.2831853 / max(segments, 1.0);
  a = mod(a + sin(cycle) * 0.3, seg);
  a = abs(a - 0.5 * seg);
  a += r * twist * (sin(cycle * 0.5) + beatPulse);

  vec2 foldedUV = vec2(cos(a), sin(a)) * r / (zoom + beatPulse);
  vec2 center = vec2(0.5);
  vec2 baseUV = foldedUV + center;

  float split = aberration * (1.0 + beatPulse * 1.5);
  vec2 dir = normalize(foldedUV + vec2(0.0001));

  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(baseUV + dir * split, 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(baseUV - dir * split, 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  if (hueShift > 0.01) {
    vec3 hsv = vec3(fract(hueShift + sin(cycle * 0.5) * 0.1), 0.7, 1.0);
    col *= hsv2rgb(hsv) * 1.3;
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
