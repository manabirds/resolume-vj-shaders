/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "DESCRIPTION": "Live video input undergoes aggressive chromatic aberration splitting and kaleidoscopic folding.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSplit",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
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
    vec2 centered = uv - 0.5;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(centered);
    float theta = atan(centered.y, centered.x);
    
    float segmentAngle = 6.2831853 / uSegments;
    theta = mod(theta, segmentAngle);
    theta = abs(theta - segmentAngle * 0.5);
    
    vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    
    float splitDist = uSplit * (1.0 + audioMod);
    vec4 colR = IMG_NORM_PIXEL(inputImage, kaleidoUV + vec2(splitDist, 0.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, kaleidoUV);
    vec4 colB = IMG_NORM_PIXEL(inputImage, kaleidoUV - vec2(splitDist, 0.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
