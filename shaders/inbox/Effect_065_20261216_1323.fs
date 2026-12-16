/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPinch", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = mod(TIME * speed, 8.0) * 0.785398163;
  
  float bassHit = (audioBass > 0.001) ? audioBass : (0.5 + 0.5 * cos(phase * 6.2831853));
  float r = length(p);
  float a = atan(p.y, p.x) + loopAngle * 0.25;
  
  float seg = 3.14159265 / floor(max(kaleidoSegments, 2.0));
  a = abs(mod(a, 2.0 * seg) - seg);
  vec2 kaleidoP = vec2(cos(a), sin(a)) * pow(r, zoomPinch);
  
  float scanGlitch = sin(normUV.y * 80.0 + loopAngle * 4.0) * scanlineGlitch * 0.015 * (1.0 + bassHit * 2.0);
  kaleidoP.x += scanGlitch;
  
  vec2 sampleUV = kaleidoP + vec2(0.5);
  vec2 splitOffset = normalize(p + vec2(0.0001)) * (rgbSplit * (1.0 + bassHit * 1.5));
  
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + splitOffset, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - splitOffset, 0.0, 1.0)).b;
  
  vec3 col = vec3(rChan, gChan, bChan);
  if (hueShift > 0.001) {
    vec3 c = clamp(col, 0.0, 1.0);
    col = mix(col, hsv2rgb(vec3(fract(hueShift + c.r * 0.2), 0.8, max(c.r, max(c.g, c.b)))), 0.35);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
