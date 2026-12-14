/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "divisions", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x) + sin(loopAngle) * 0.4;
  
  float seg = 6.2831853 / floor(divisions);
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 foldedUV = vec2(cos(a), sin(a)) * r;
  
  float scan = sin(uv.y * 60.0 + loopAngle * 4.0);
  float gStep = step(0.92, fract(sin(floor(uv.y * 30.0) * 142.1 + cycle) * 43758.5453));
  float glitch = gStep * glitchAmp * (0.5 + 0.5 * beatPulse) * sign(scan);
  
  foldedUV.x += glitch * 0.1;
  float totalZoom = zoom * (1.0 - beatPulse * 0.15);
  vec2 baseUV = foldedUV / totalZoom + 0.5;
  
  float split = rgbSplit * (1.0 + audioHigh * 2.0 + beatPulse);
  vec2 dir = normalize(uv + vec2(0.0001));
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(baseUV + dir * split, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(baseUV - dir * split, 0.0, 1.0));
  
  vec3 finalColor = vec3(colR.r, colG.g, colB.b);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalColor);
    hsv.x = fract(hsv.x + hueShift);
    finalColor = hsv2rgb(hsv);
  }
  
  gl_FragColor = vec4(finalColor, 1.0);
}
