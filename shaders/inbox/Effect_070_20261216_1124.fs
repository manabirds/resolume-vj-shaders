/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "kaleidoSections", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "distortionAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "audioReactivity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = uv - 0.5;
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * audioReactivity;
  
  // Beat-driven Zoom
  centered /= (1.0 + 0.15 * beatPulse + 0.05 * sin(tLoop));
  
  // Kaleidoscopic Fold
  if (kaleidoSections > 1.5) {
    float r = length(centered);
    float a = atan(centered.y, centered.x);
    float sector = 6.2831853 / floor(kaleidoSections);
    a = abs(mod(a, sector) - 0.5 * sector);
    centered = vec2(cos(a), sin(a)) * r;
  }
  
  // Refractive Liquid Ripple & Scanline Shift
  float ripple = sin(centered.y * 30.0 + tLoop * 3.0) * 0.015 * distortionAmount;
  float scanGlitch = step(0.96, sin(centered.y * 120.0 + tLoop * 5.0)) * 0.02 * scanlineGlitch * (1.0 + 2.0 * beatPulse);
  centered.x += ripple + scanGlitch;
  
  vec2 finalUv = centered + 0.5;
  
  // RGB Chromatic Aberration Split Sampling
  float split = (chromaSplit + 0.03 * beatPulse);
  vec2 rUv = clamp(finalUv + vec2(split, 0.0), 0.0, 1.0);
  vec2 gUv = clamp(finalUv, 0.0, 1.0);
  vec2 bUv = clamp(finalUv - vec2(split, 0.0), 0.0, 1.0);
  
  float rCol = IMG_NORM_PIXEL(inputImage, rUv).r;
  float gCol = IMG_NORM_PIXEL(inputImage, gUv).g;
  float bCol = IMG_NORM_PIXEL(inputImage, bUv).b;
  
  vec3 col = vec3(rCol, gCol, bCol);
  
  // Subtle Scanline Overlay
  float scanline = 0.95 + 0.05 * sin(gl_FragCoord.y * 1.5);
  col *= scanline;
  
  gl_FragColor = vec4(col, 1.0);
}
