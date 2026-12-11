/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "foldSymmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "kaleidoMix", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReactive", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioReactive * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic mirror folding
  float r = length(centerUV);
  float a = atan(centerUV.y, centerUV.x) + sin(tLoop) * 0.3;
  float seg = 6.2831853 / max(2.0, floor(foldSymmetry));
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r * (1.0 - beatPulse * 0.25);
  
  // Glitch slices
  float glitchLine = floor((kUV.y + 1.0) * 24.0);
  float glitchRand = sin(glitchLine * 45.13 + floor(TIME * 6.0));
  float glitchShift = step(0.85, fract(glitchRand * 13.37)) * (glitchRand * 0.05) * glitchIntensity;
  kUV.x += glitchShift;

  vec2 blendedUV = mix(texUV, kUV + 0.5, kaleidoMix);
  vec2 dir = normalize(blendedUV - 0.5 + 1e-5);
  float spread = rgbSplit * (1.0 + beatPulse * 1.5);

  float rCol = IMG_NORM_PIXEL(inputImage, clamp(blendedUV + dir * spread, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(blendedUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(blendedUV - dir * spread, 0.0, 1.0)).b;
  vec3 col = vec3(rCol, gCol, bCol);

  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
