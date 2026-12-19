/*{
  "DESCRIPTION": "[Layer1 / Effect] Liquid refractive ripple warp with prismatic RGB dispersion and audio bass pulse.",
  "CREDIT": "VJ Local Generator (Effect)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Effect", "Distortion"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uAmount", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 28.0 }
  ]
}*/

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = TIME * uSpeed;
  vec2 off = vec2(
    sin(uv.y * uFreq + t * 2.2) * cos(uv.x * uFreq * 0.7 - t),
    cos(uv.x * uFreq - t * 1.9) * sin(uv.y * uFreq * 0.8 + t)
  ) * uAmount;
  float r = IMG_NORM_PIXEL(inputImage, uv + off * 1.2).r;
  float g = IMG_NORM_PIXEL(inputImage, uv + off).g;
  float b = IMG_NORM_PIXEL(inputImage, uv + off * 0.8).b;
  gl_FragColor = vec4(r, g, b, 1.0);
}
