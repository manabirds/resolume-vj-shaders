/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "aberration",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.0,
      "MAX": 0.1
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 center = uv - 0.5;
  float r = length(center);
  float zoom = 1.0 + sin(tCircle.x) * 0.05 * (1.0 + audioBass);
  vec2 scaledUV = center * zoom + 0.5;
  
  float split = aberration * (1.0 + audioBass * 2.0);
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(scaledUV + vec2(split, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(scaledUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(scaledUV - vec2(split, 0.0), 0.0, 1.0));
  
  vec3 col = vec3(colR.r, colG.g, colB.b);
  col += vec3(0.0, 0.1, 0.2) * (1.0 - r);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
