/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.4;
  
  // Glitch horizontal slices synced with loop & phase
  float slice = step(0.85, fract(uv.y * 12.0 + sin(t * 3.0)));
  float shiftX = (sin(uv.y * 30.0 + t * 4.0) * glitchIntensity * 0.08) * slice * (0.4 + beat);
  
  // Kaleidoscopic polar coordinate warp
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float seg = 6.2831853 / kaleidoSegments;
  a = mod(a + t * 0.1, seg) - 0.5 * seg;
  a = abs(a);
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;
  kUV.x += shiftX;
  
  // Seamless chromatic aberration sampling
  vec2 rUV = clamp(kUV + vec2(chromaSplit * (1.0 + beat), 0.0), 0.0, 1.0);
  vec2 gUV = clamp(kUV, 0.0, 1.0);
  vec2 bUV = clamp(kUV - vec2(chromaSplit * (1.0 + beat), 0.0), 0.0, 1.0);
  
  float colR = IMG_NORM_PIXEL(inputImage, rUV).r;
  float colG = IMG_NORM_PIXEL(inputImage, gUV).g;
  float colB = IMG_NORM_PIXEL(inputImage, bUV).b;
  
  vec3 col = vec3(colR, colG, colB);
  // Scanline texture
  col *= 0.9 + 0.1 * sin(gl_FragCoord.y * 1.5);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
