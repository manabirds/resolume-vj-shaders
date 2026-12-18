/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float r = length(p);
  float a = atan(p.y, p.x);
  
  float tau = 6.2831853;
  float seg = tau / uSegments;
  a = mod(a, seg);
  a = abs(a - seg * 0.5);
  
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * tau;
  a += sin(t + audioBass);
  
  vec2 kUv = vec2(cos(a), sin(a)) * r + 0.5;
  kUv = clamp(kUv, 0.0, 1.0);
  
  float shift = uAberration * (1.0 + audioHigh * 2.0);
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(kUv + vec2(shift, 0.0), 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, kUv).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(kUv - vec2(shift, 0.0), 0.0, 1.0)).b;
  
  gl_FragColor = vec4(rChan, gChan, bChan, 1.0);
}
