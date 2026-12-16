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
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "splitAmount",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "kaleidSegments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.5, 1.0]
    }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 center = uv - 0.5;
  
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatFactor = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  // Kaleidoscopic mirror fold
  float r = length(center);
  float a = atan(center.y, center.x);
  float seg = 6.2831853 / kaleidSegments;
  a = mod(a, seg);
  a = abs(a - seg * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r * zoom + 0.5;
  
  // Audio reactive zoom/warp
  kUV += (audioBass * 0.05) * normalize(center);
  
  // BPM scanline glitch block
  float scanline = step(0.9, fract(uv.y * 40.0 + t * 2.0)) * glitchIntensity * beatFactor;
  kUV.x += (fract(sin(uv.y * 10.0 + TIME * 10.0) * 43758.5453) - 0.5) * scanline * 0.1;
  
  // RGB Chromatic Aberration Split
  float s = splitAmount + audioHigh * 0.02;
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kUV + vec2(s, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kUV - vec2(s, 0.0), 0.0, 1.0));
  
  vec3 col = vec3(colR.r, colG.g, colB.b);
  col += primaryColor.rgb * scanline * 0.5;
  
  gl_FragColor = vec4(col, 1.0);
}
