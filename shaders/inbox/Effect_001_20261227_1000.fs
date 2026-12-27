/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE_FILTER",
  "DESCRIPTION": "Live incoming video fractures cleanly across rotating kaleidoscopic mirror wedges, ripping red, green, and blue channels radially outward during energetic beat-triggered lens bursts.",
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
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "uSplitting",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.0,
      "MAX": 0.1
    },
    {
      "NAME": "uZoom",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = uv - 0.5;
  centered.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float r = length(centered);
  float theta = atan(centered.y, centered.x);
  
  float segAngle = 6.2831853 / uSegments;
  theta = mod(theta, segAngle);
  theta = abs(theta - segAngle * 0.5);
  
  float bass = shapeAudio(uAudioBass);
  float currentZoom = uZoom + bass * 0.25 * sin(t * 4.0);
  
  vec2 dir = vec2(cos(theta), sin(theta)) * r * currentZoom;
  vec2 baseUv = 0.5 + dir;
  
  float split = uSplitting * (1.0 + bass * 2.0);
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(baseUv + vec2(split, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(baseUv, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(baseUv - vec2(split, 0.0), 0.0, 1.0));
  
  vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
  gl_FragColor = finalCol;
}
