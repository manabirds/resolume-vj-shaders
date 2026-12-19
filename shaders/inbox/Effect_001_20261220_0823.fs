/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "FF_EFFECT Kaleidoscopic RGB Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
#define PI 3.14159265359

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float t = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0);
  a += t * 0.25;

  float seg = 2.0 * PI / max(segments, 1.0);
  a = abs(mod(a, seg) - seg * 0.5);

  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;
  kUV = abs(fract(kUV) * 2.0 - 1.0);

  float beatHop = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  float scanline = sin(gl_FragCoord.y * 0.4 + TIME * 15.0);
  float glitch = step(0.96 - glitchIntensity * 0.08, fract(scanline + t * 4.0)) * glitchIntensity;
  kUV.x += glitch * 0.08 * sin(gl_FragCoord.y * 0.1);

  float shift = (aberration + beatHop * 0.04) * (0.8 + 0.2 * sin(t * 3.0));
  vec2 redUV = clamp(kUV + vec2(shift, 0.0), 0.0, 1.0);
  vec2 grnUV = clamp(kUV, 0.0, 1.0);
  vec2 bluUV = clamp(kUV - vec2(shift, 0.0), 0.0, 1.0);

  vec4 colR = IMG_NORM_PIXEL(inputImage, redUV);
  vec4 colG = IMG_NORM_PIXEL(inputImage, grnUV);
  vec4 colB = IMG_NORM_PIXEL(inputImage, bluUV);

  vec3 finalCol = vec3(colR.r, colG.g, colB.b) * glowIntensity;
  gl_FragColor = vec4(finalCol, 1.0);
}
