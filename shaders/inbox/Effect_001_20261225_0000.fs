/*{ "ISFVSN": "2.0", "CATEGORIES": [ "Effect" ], "CREDIT": "Expert VJ", "DESCRIPTION": "Resolume FF_EFFECT video filter shader with chromatic aberration and kaleidoscope", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.0, "MAX": 0.03 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 center = uv - 0.5;
  float r = length(center);
  float theta = atan(center.y, center.x);
  float segments = 6.0;
  theta = mod(theta, 6.28318 / segments);
  theta = abs(theta - 3.14159 / segments);
  center = r * vec2(cos(theta), sin(theta));
  vec2 uvK = center + 0.5;
  float audioMod = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  float splitAmount = uSplit + audioMod * 0.01;
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(uvK + vec2(splitAmount, 0.0), 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(uvK, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(uvK - vec2(splitAmount, 0.0), 0.0, 1.0));
  vec4 col = vec4(cR.r, cG.g, cB.b, cG.a);
  gl_FragColor = col;
}
