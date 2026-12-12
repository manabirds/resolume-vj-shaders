/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Chromatic Aberration Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "kaleidoMix", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  // Normalized texture UV for inputImage (0.0..1.0)
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  
  // Aspect-corrected centered UV for rotation and folding
  vec2 centeredUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beatBounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * zoomPulse + audioBass * 0.25;

  // Kaleidoscopic mirror folding
  float r = length(centeredUV) / (1.0 + beatBounce * 0.4);
  float a = atan(centeredUV.y, centeredUV.x) + loopAngle * 0.2;

  float n = floor(segments);
  float sector = 6.2831853 / n;
  a = mod(a, sector);
  a = abs(a - 0.5 * sector);

  vec2 kUV = vec2(cos(a), sin(a)) * r;
  // Convert back to 0..1 texture coordinates
  vec2 foldedTexUV = kUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  vec2 finalUV = mix(texUV, foldedTexUV, kaleidoMix);

  // Musical RGB split sampling
  float split = rgbSplit * (1.0 + beatBounce * 1.2);
  vec2 dir = normalize(centeredUV + vec2(0.001));

  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(finalUV + dir * split, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(finalUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(finalUV - dir * split, 0.0, 1.0));

  vec3 col = vec3(colR.r, colG.g, colB.b);

  // Hue shift transformation
  if (hueShift > 0.01) {
    float h = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(h) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(h) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  gl_FragColor = vec4(col, 1.0);
}
