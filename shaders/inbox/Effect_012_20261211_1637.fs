/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio-Reactive Kaleidoscopic RGB Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "mirrorSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "glitchJitter", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = texUV - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  float r = length(p);
  float phi = atan(p.y, p.x);

  float seg = 6.2831853 / max(mirrorSegments, 1.0);
  phi = abs(mod(phi, seg) - seg * 0.5);

  float beatZoom = 1.0 - (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.15 + audioBass * 0.15) * zoomPulse;
  vec2 foldedP = vec2(cos(phi), sin(phi)) * r * beatZoom;
  foldedP.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 baseUV = foldedP + 0.5;

  float scanline = sin(baseUV.y * 120.0 + t * 4.0);
  float jitter = (mod(scanline, 1.0) > 0.85 ? 0.015 : 0.0) * glitchJitter * (audioMed + 0.4);
  baseUV.x += jitter;

  float split = rgbSplit * (1.0 + audioBass * 1.2);
  vec2 offset = normalize(baseUV - 0.5 + 1e-4) * split;

  float rCol = IMG_NORM_PIXEL(inputImage, clamp(baseUV + offset, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(baseUV - offset, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));

  gl_FragColor = vec4(col, 1.0);
}
