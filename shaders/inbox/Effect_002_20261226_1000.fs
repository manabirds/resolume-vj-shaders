/*{ "ISFVSN": "2.0", "TYPE": "FF_EFFECT", "DESCRIPTION": "Live input video fractures dynamically through radial kaleidoscopic mirror folds, horizontal scanline slice displacements, and beat-reactive RGB prism dispersion.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlitchAmt", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uPrismSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = uv - 0.5;
  float r = length(centered);
  float theta = atan(centered.y, centered.x);
  float segAngle = 6.2831853 / uSegments;
  theta = mod(theta, segAngle);
  theta = abs(theta - segAngle * 0.5);
  vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
  float glitch = (step(0.95, fract(TIME * 2.0 + kaleidoUV.y * 10.0)) - 0.5) * uGlitchAmt * audioBass;
  kaleidoUV.x += glitch;
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV + vec2(uPrismSplit, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV - vec2(uPrismSplit, 0.0), 0.0, 1.0));
  vec3 col = vec3(colR.r, colG.g, colB.b);
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
