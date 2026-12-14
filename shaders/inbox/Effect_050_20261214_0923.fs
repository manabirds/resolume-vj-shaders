/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Kaleidoscopic polar coordinate reflection
  float r = length(centered);
  float a = atan(centered.y, centered.x);
  float seg = 6.2831853 / slices;
  a = abs(mod(a + sin(t) * 0.3, seg) - seg * 0.5);
  
  // Reconstructed UV with beat-synced radial zoom
  float zoom = 1.0 + beat * zoomPulse + sin(t * 2.0) * 0.1;
  vec2 kUv = vec2(cos(a), sin(a)) * r * zoom + 0.5;
  
  // Scanline jitter offset
  float scan = sin(gl_FragCoord.y * 0.2 + t * 20.0);
  float glitchStep = step(0.96, sin(gl_FragCoord.y * 0.05 + t * 10.0)) * scanlineGlitch;
  kUv.x += scan * glitchStep * 0.04;
  
  // Audio-reactive chromatic aberration split
  vec2 shift = vec2(rgbSplit * (1.0 + beat * 1.5), 0.0);
  float red = IMG_NORM_PIXEL(inputImage, clamp(kUv + shift, 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(kUv, 0.0, 1.0)).g;
  float blue = IMG_NORM_PIXEL(inputImage, clamp(kUv - shift, 0.0, 1.0)).b;
  
  gl_FragColor = vec4(red, green, blue, 1.0);
}
