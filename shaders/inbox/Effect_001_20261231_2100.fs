/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "DESCRIPTION": "Live video input is refracted through a multi-fold mirror symmetry filter with dynamic chromatic splitting.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uFolds",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSplit",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.0,
      "MAX": 0.1
    },
    {
      "NAME": "uZoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.5
    }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;
    
    float loopProg = mod(TIME * speed * 0.1, 1.0);
    float ang = atan(p.y, p.x);
    float r = length(p) * uZoom;
    
    float segment = 6.2831853 / uFolds;
    ang = mod(ang, segment);
    ang = abs(ang - segment * 0.5);
    
    vec2 pKaleido = vec2(cos(ang), sin(ang)) * r;
    pKaleido += 0.5;
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(pKaleido + vec2(uSplit, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(pKaleido, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(pKaleido - vec2(uSplit, 0.0), 0.0, 1.0));
    
    gl_FragColor = vec4(colR.r, colG.g, colB.b, 1.0);
}
