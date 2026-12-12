/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0);

  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float r = length(p);
  float a = atan(p.y, p.x) + sin(t) * 0.3;
  float seg = 6.2831853 / kaleidoSegments;
  a = abs(mod(a, seg) - seg * 0.5);

  float zoom = 1.0 + beat * zoomPulse + audioBass * 0.3;
  vec2 folded = vec2(cos(a), sin(a)) * r / zoom;
  folded.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 kUV = folded + 0.5;

  float sliceId = floor(kUV.y * 24.0);
  float rnd = hash11(sliceId + floor(TIME * 6.0));
  float glitch = step(0.75, rnd) * (rnd - 0.5) * glitchIntensity * (0.04 + beat * 0.05);
  kUV.x += glitch;

  float split = rgbSplit * (1.0 + audioHigh * 0.8 + beat * 0.5);
  float cr = IMG_NORM_PIXEL(inputImage, clamp(kUV + vec2(split, 0.0), 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(kUV - vec2(split, 0.0), 0.0, 1.0)).b;

  vec3 col = vec3(cr, cg, cb);
  col *= (1.0 + beat * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
