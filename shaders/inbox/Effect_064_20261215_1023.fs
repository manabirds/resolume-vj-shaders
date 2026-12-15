/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  
  // Bass reactive zoom
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * zoomPulse + audioBass * 0.3;
  p *= 1.0 - beat * 0.3;

  // Kaleidoscopic mirror folding
  if (kaleidoSegments > 1.5) {
    float seg = 6.2831853 / floor(kaleidoSegments);
    float a = atan(p.y, p.x) + sin(t) * 0.3;
    a = mod(a, seg);
    a = abs(a - seg * 0.5);
    p = vec2(cos(a), sin(a)) * length(p);
  }

  // Glitch scanline displacement
  float scanline = sin(uv.y * 80.0 + t * 4.0);
  float glitchStep = step(0.92, fract(sin(floor(uv.y * 30.0) + t) * 43758.5453));
  float shiftX = glitchStep * (scanline * 0.04 * glitchAmount);

  vec2 uvSample = p * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  uvSample.x += shiftX;

  // RGB Chromatic Aberration
  float split = rgbSplit * (1.0 + beat * 2.0);
  vec2 dir = normalize(uvSample - 0.5 + 0.0001);
  
  float r = IMG_NORM_PIXEL(inputImage, clamp(uvSample + dir * split, 0.0, 1.0)).r;
  float g = IMG_NORM_PIXEL(inputImage, clamp(uvSample, 0.0, 1.0)).g;
  float b = IMG_NORM_PIXEL(inputImage, clamp(uvSample - dir * split, 0.0, 1.0)).b;

  vec3 col = vec3(r, g, b);
  if (strobe > 0.01) {
    col += vec3(fract(sin(t * 100.0) * 987.0) * strobe * 0.25);
  }

  gl_FragColor = vec4(col, 1.0);
}
