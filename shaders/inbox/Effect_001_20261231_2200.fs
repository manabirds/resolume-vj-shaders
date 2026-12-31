/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "DESCRIPTION": "Live video input is transformed through bold RGB chromatic splits and symmetrical kaleidoscope reflections.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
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
    }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centered = uv - 0.5;
    float r = length(centered);
    float theta = atan(centered.y, centered.x);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    theta = mod(theta, 1.57079632) - 0.78539816;
    vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    
    float bassMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec2 splitOffset = vec2(uSplit * (1.0 + bassMod), 0.0);
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV + splitOffset, 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV - splitOffset, 0.0, 1.0));
    
    gl_FragColor = vec4(colR.r, colG.g, colB.b, 1.0);
}
