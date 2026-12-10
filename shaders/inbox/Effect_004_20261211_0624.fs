/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 baseUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.5;

  // Kaleidoscopic Angular Mirror Folding
  float r = length(centered);
  float a = atan(centered.y, centered.x);
  float sector = 6.2831853 / kaleidoSegments;
  a = abs(mod(a + loopT * 0.2, sector) - sector * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  // Quantized Scanline Glitch Offset
  float glitchBlock = floor(kUV.y * 24.0);
  float glitchNoise = sin(glitchBlock * 123.45 + loopT * 4.0);
  float glitchTrigger = step(0.85 - glitchIntensity * 0.3, abs(glitchNoise)) * beat;
  vec2 glitchOffset = vec2(glitchNoise * 0.08 * glitchTrigger, 0.0);

  // RGB Chromatic Aberration Sampling
  float split = (aberration + beat * 0.04) * (1.0 + glitchTrigger * 2.0);
  vec2 uvR = clamp(kUV + glitchOffset + vec2(split, 0.0), 0.0, 1.0);
  vec2 uvG = clamp(kUV + glitchOffset, 0.0, 1.0);
  vec2 uvB = clamp(kUV + glitchOffset - vec2(split, 0.0), 0.0, 1.0);

  float rCol = IMG_NORM_PIXEL(inputImage, uvR).r;
  float gCol = IMG_NORM_PIXEL(inputImage, uvG).g;
  float bCol = IMG_NORM_PIXEL(inputImage, uvB).b;
  vec3 col = vec3(rCol, gCol, bCol);

  // Subtle Scanline & Vignette
  float scan = sin(gl_FragCoord.y * 1.5) * 0.5 + 0.5;
  col *= (1.0 - scanlines * scan * 0.4);
  col *= smoothstep(1.2, 0.3, r);

  gl_FragColor = vec4(col, 1.0);
}
