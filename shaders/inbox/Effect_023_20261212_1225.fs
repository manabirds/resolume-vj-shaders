/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "BPM-synced kaleidoscopic mirror folding, RGB chromatic split, and bass-reactive zoom filter for live input video.",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bassZoom", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "distortionMix", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normCoord = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.4 + 0.1) * bassZoom;

  // Polar kaleidoscope coordinate folding
  float r = length(uv) / (1.0 + bassKick);
  float phi = atan(uv.y, uv.x) + t * 0.3;
  float sliceAngle = 6.2831853 / kaleidoSlices;
  phi = abs(mod(phi, sliceAngle) - sliceAngle * 0.5);

  vec2 foldedUv = vec2(cos(phi), sin(phi)) * r;
  vec2 finalTexUv = mix(normCoord, foldedUv + 0.5, distortionMix);

  // BPM synced RGB chromatic aberration offset
  vec2 rShift = vec2(0.012 * rgbSplit + bassKick * 0.02, 0.0);
  vec2 bShift = vec2(-0.012 * rgbSplit - bassKick * 0.02, 0.0);

  float colR = IMG_NORM_PIXEL(inputImage, clamp(finalTexUv + rShift, 0.0, 1.0)).r;
  float colG = IMG_NORM_PIXEL(inputImage, clamp(finalTexUv, 0.0, 1.0)).g;
  float colB = IMG_NORM_PIXEL(inputImage, clamp(finalTexUv + bShift, 0.0, 1.0)).b;

  vec3 filtered = vec3(colR, colG, colB);
  // Contrast and saturation punch for big club LED screens
  filtered = pow(max(filtered, vec3(0.0)), vec3(1.15)) * 1.08;

  gl_FragColor = vec4(clamp(filtered, 0.0, 1.0), 1.0);
}
