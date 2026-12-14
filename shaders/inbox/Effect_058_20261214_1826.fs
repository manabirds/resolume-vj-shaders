/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic polar coordinate reflection
  float r = length(p);
  float a = atan(p.y, p.x) + tLoop * 0.3;
  float sliceAngle = 6.2831853 / kaleidoSlices;
  a = mod(a, sliceAngle);
  a = abs(a - sliceAngle * 0.5);

  // Radial warp with beat reaction
  float zoom = 1.0 - (zoomPulse * beat) + sin(tLoop) * 0.1;
  r = pow(r, 1.0 + radialWarp * 0.5) * zoom;
  vec2 foldP = vec2(cos(a), sin(a)) * r;

  // Map back to normalized texture UV [0, 1] with safe clamping
  vec2 sampleUV = foldP * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  sampleUV = clamp(sampleUV, 0.001, 0.999);

  // Chromatic dispersion sampling
  vec2 shift = normalize(foldP + 0.001) * rgbSplit * (1.0 + beat);
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + shift, 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, sampleUV);
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - shift, 0.0, 1.0));

  vec3 finalCol = vec3(cR.r, cG.g, cB.b);
  gl_FragColor = vec4(finalCol, 1.0);
}
