/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glitch Kaleido Refract",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioZoom", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float zoom = 1.0 - beatPulse * audioZoom * 0.3;
  uv *= zoom;

  float a = atan(uv.y, uv.x);
  float r = length(uv);
  float seg = 6.2831853 / floor(kaleidoSlices);
  a = mod(a + t * 0.2, seg);
  a = abs(a - 0.5 * seg);
  vec2 kUV = vec2(cos(a), sin(a)) * r;

  vec2 texUV = kUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;

  float sliceNoise = sin(normUV.y * 60.0 + t * 10.0);
  float sliceShift = step(0.85 - glitchIntensity * 0.3, sliceNoise) * sin(normUV.y * 120.0) * glitchIntensity * 0.05;
  texUV.x += sliceShift * (1.0 + beatPulse);

  float split = rgbSplit * (1.0 + beatPulse * 1.5);
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(texUV + vec2(split, 0.0), 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(texUV, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(texUV - vec2(split, 0.0), 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  if (hueShift > 0.0) {
    col = mix(col, col.brg, hueShift);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
