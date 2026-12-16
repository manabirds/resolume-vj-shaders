/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Chromatic Aberration & Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 screenUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float loopAng = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.5;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + loopAng * 0.25;
  
  float seg = 6.2831853 / floor(max(segments, 2.0));
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r;
  
  float glitchStep = floor(gl_FragCoord.y / 8.0);
  float glitchSeed = sin(glitchStep * 13.37 + floor(TIME * 8.0) * 4.1);
  float glitchOffset = (step(0.85 - glitchAmount * 0.3, fract(glitchSeed * 43.12)) * (fract(glitchSeed * 7.7) - 0.5)) * (glitchAmount * 0.08 + beat * 0.04);
  
  vec2 sampleUV = kUV * (1.0 - beat * 0.15) + 0.5 + vec2(glitchOffset, 0.0);
  vec2 warpDir = normalize(sampleUV - 0.5 + 0.0001);
  float splitDist = (rgbSplit + beat * 0.03 + audioHigh * 0.02) * (1.0 + r * warpStrength);
  
  float red = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + warpDir * splitDist, 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float blue = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - warpDir * splitDist, 0.0, 1.0)).b;
  
  vec3 col = vec3(red, green, blue);
  if (hueShift > 0.01) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
