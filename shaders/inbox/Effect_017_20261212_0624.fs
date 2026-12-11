/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  // Musical beat & audio bass zoom kick
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.15 + audioBass * 0.3;
  uv *= 1.0 - (zoomWarp * (0.3 + beat));
  
  // Kaleidoscopic mirror folding
  if (kaleidoSegments > 1.5) {
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * 0.2;
    float seg = 6.2831853 / kaleidoSegments;
    a = abs(mod(a, seg) - seg * 0.5);
    uv = vec2(cos(a), sin(a)) * r;
  }
  
  // Re-project into normalized 0..1 image sampling coords
  vec2 centerUV = uv * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  // Audio-reactive RGB chromatic aberration split
  vec2 splitOffset = vec2(rgbSplit * (1.0 + beat * 1.5), 0.0);
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(centerUV + splitOffset, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(centerUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(centerUV - splitOffset, 0.0, 1.0)).b;
  
  vec3 col = vec3(rChan, gChan, bChan);
  
  // Subtle BPM-synced scanline texture
  float scan = sin((normUV.y * RENDERSIZE.y * 0.5) + t * 4.0) * 0.5 + 0.5;
  col -= col * scan * (scanlines * 0.4);
  
  // Hue shift rotation
  if (hueShift > 0.01) {
    float angle = hueShift * 6.2831853;
    mat3 rot = mat3(
      0.299, 0.587, 0.114,
      0.299, 0.587, 0.114,
      0.299, 0.587, 0.114
    ) + mat3(
      0.701, -0.587, -0.114,
      -0.299, 0.413, -0.114,
      -0.300, -0.588, 0.886
    ) * cos(angle) + mat3(
      0.168, 0.330, -0.497,
      -0.328, 0.035, 0.292,
      1.250, -1.050, -0.203
    ) * sin(angle);
    col = clamp(rot * col, 0.0, 1.0);
  }
  
  // FF_EFFECT filter output alpha = 1.0
  gl_FragColor = vec4(col, 1.0);
}
