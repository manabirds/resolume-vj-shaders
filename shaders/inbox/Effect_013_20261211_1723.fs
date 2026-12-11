/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 kaleido(vec2 uv, float n, float t) {
  float a = atan(uv.y, uv.x) + t;
  float r = length(uv);
  float sector = 6.2831853 / n;
  a = abs(mod(a, sector) - 0.5 * sector);
  return vec2(cos(a), sin(a)) * r;
}

void main() {
  vec2 screenUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.25 + phase) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * zoomPulse + audioBass * 0.25;

  vec2 kUV = kaleido(centerUV * (1.0 - beat * 0.35), kaleidoSlices, sin(t) * 0.5);
  vec2 remappedUV = kUV + 0.5;

  float slice = floor(gl_FragCoord.y * 0.04);
  float glitch = sin(slice * 133.0 + t * 4.0) * step(0.7, sin(slice * 45.0 + t * 2.0)) * glitchIntensity * 0.04;
  remappedUV.x += glitch;

  vec2 splitOffset = normalize(centerUV + 0.001) * rgbSplit * (1.0 + audioHigh * 0.8);
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(remappedUV + splitOffset, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(remappedUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(remappedUV - splitOffset, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  gl_FragColor = vec4(col, 1.0);
}
