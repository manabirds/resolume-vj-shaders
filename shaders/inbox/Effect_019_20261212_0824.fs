/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplitSpread", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "beatZoom", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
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
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  float beatEnv = pow(0.5 + 0.5 * cos(loopTheta * 4.0), 3.0) * beatZoom + audioBass * 0.4;
  
  float r = length(p);
  float a = atan(p.y, p.x);
  
  float seg = floor(kaleidoSegments);
  float segAngle = 6.2831853 / seg;
  a = mod(a + loopTheta * 0.2, segAngle);
  a = abs(a - segAngle * 0.5);
  
  vec2 kp = vec2(cos(a), sin(a)) * pow(r, 1.0 - radialWarp * 0.3) / (1.0 + beatEnv * 0.4);
  vec2 kUV = kp + 0.5;
  
  float split = rgbSplitSpread * (1.0 + beatEnv * 2.0);
  vec2 dir = normalize(p + 0.0001);
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kUV + dir * split, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kUV - dir * split, 0.0, 1.0));
  
  vec3 finalRGB = vec3(colR.r, colG.g, colB.b);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalRGB);
    hsv.x = fract(hsv.x + hueShift);
    finalRGB = hsv2rgb(hsv);
  }
  
  gl_FragColor = vec4(clamp(finalRGB, 0.0, 1.0), 1.0);
}
