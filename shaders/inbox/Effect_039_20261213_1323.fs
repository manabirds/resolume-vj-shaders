/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "kaleidoFold", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tint", "TYPE": "color", "DEFAULT": [1.0, 1.0, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.6 + 0.4);
  
  vec2 centerUV = normUV - 0.5;
  float r = length(centerUV);
  float a = atan(centerUV.y, centerUV.x);
  
  if (kaleidoFold > 1.5) {
    float seg = 6.2831853 / floor(kaleidoFold);
    a = abs(mod(a, seg) - seg * 0.5);
    centerUV = vec2(cos(a), sin(a)) * r;
  }
  
  vec2 uv = centerUV + 0.5;
  float scanline = sin(uv.y * 60.0 + tLoop * 10.0);
  float glitch = step(0.96 - glitchAmount * 0.15, fract(sin(dot(floor(uv * 20.0), vec2(12.9898, 78.233)) + tLoop) * 43758.5453));
  uv.x += glitch * glitchAmount * 0.08 * sin(tLoop * 5.0) * (1.0 + beat);
  
  float split = aberration * (1.0 + beat * 1.5);
  vec2 shift = normalize(centerUV + vec2(0.0001)) * split;
  
  float rCh = IMG_NORM_PIXEL(inputImage, clamp(uv + shift, 0.0, 1.0)).r;
  float gCh = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0)).g;
  float bCh = IMG_NORM_PIXEL(inputImage, clamp(uv - shift, 0.0, 1.0)).b;
  
  vec3 col = vec3(rCh, gCh, bCh) * tint.rgb;
  col += vec3(scanline * 0.04);
  col = col / (1.0 + col * 0.15);
  
  gl_FragColor = vec4(col, 1.0);
}
