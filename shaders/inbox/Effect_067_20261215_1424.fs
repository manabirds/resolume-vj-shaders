/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "warpRadial", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 rawUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = rawUV - 0.5;
  uv.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);
  
  // Kaleidoscope fold
  if (kaleidoSlices > 1.5) {
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * 0.25;
    float sector = 6.2831853 / floor(kaleidoSlices);
    a = abs(mod(a, sector) - 0.5 * sector);
    uv = vec2(cos(a), sin(a)) * r;
  }
  
  // Bass reactive radial distortion
  float rDist = length(uv);
  uv *= 1.0 + sin(rDist * 8.0 - t * 2.0) * warpRadial * (0.1 + 0.2 * beat);
  
  // Restore normalized tex coords
  uv.x /= (RENDERSIZE.x / RENDERSIZE.y);
  vec2 targetUV = uv + 0.5;
  
  // Glitch scanline displacement
  float glitchLine = floor(targetUV.y * 30.0);
  float gNoise = sin(glitchLine * 14.123 + t * 4.0 + phase * 6.2831853);
  if (fract(gNoise * 7.5) < scanlineGlitch * 0.35) {
    targetUV.x += sin(targetUV.y * 100.0 + t) * (0.02 + 0.05 * beat);
  }
  
  // Chromatic split sampling
  float split = rgbSplit * (1.0 + 1.5 * beat);
  vec2 dir = normalize(targetUV - 0.5 + 0.0001);
  
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(targetUV + dir * split, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(targetUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(targetUV - dir * split, 0.0, 1.0)).b;
  
  vec3 col = vec3(rCol, gCol, bCol);
  if (hueShift > 0.01) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }
  
  gl_FragColor = vec4(col, 1.0);
}
