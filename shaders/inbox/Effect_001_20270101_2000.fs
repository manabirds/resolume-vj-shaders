/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "DESCRIPTION": "Live video input undergoes violent RGB channel splitting and horizontal scanline slicing for club aesthetics.",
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
      "NAME": "uSplitAmount",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.0,
      "MAX": 0.1
    }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float slice = step(0.95, sin(texUV.y * 50.0 + t * 10.0));
  float offset = slice * uSplitAmount * sin(t * 20.0);
  
  vec2 uvR = texUV + vec2(offset, 0.0);
  vec2 uvG = texUV;
  vec2 uvB = texUV - vec2(offset, 0.0);
  
  float r = IMG_NORM_PIXEL(inputImage, clamp(uvR, 0.0, 1.0)).r;
  float g = IMG_NORM_PIXEL(inputImage, clamp(uvG, 0.0, 1.0)).g;
  float b = IMG_NORM_PIXEL(inputImage, clamp(uvB, 0.0, 1.0)).b;
  
  vec3 col = vec3(r, g, b);
  col += slice * 0.2;
  
  gl_FragColor = vec4(col, 1.0);
}
