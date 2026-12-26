/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "DESCRIPTION": "Live input video is processed through bold chromatic aberration splits, horizontal slice displacements, and kaleidoscopic mirror folding for club VJ sets.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGlitch",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.0,
      "MAX": 0.2
    },
    {
      "NAME": "uAberration",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centerUV = uv - 0.5;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  float r = length(centerUV);
  float theta = atan(centerUV.y, centerUV.x);
  float segmentAngle = 6.2831853 / uSegments;
  theta = mod(theta, segmentAngle);
  theta = abs(theta - segmentAngle * 0.5);
  
  vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
  
  float slice = floor(kaleidoUV.y * 20.0);
  float sliceGlitch = step(0.8, fract(sin(slice * 43.1 + t * 5.0) * 43758.5453)) * uGlitch * (1.0 + audio);
  kaleidoUV.x += sliceGlitch;
  
  vec2 uvR = kaleidoUV + vec2(uAberration, 0.0);
  vec2 uvG = kaleidoUV;
  vec2 uvB = kaleidoUV - vec2(uAberration, 0.0);
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvR, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvG, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvB, 0.0, 1.0));
  
  vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
  gl_FragColor = finalCol;
}
