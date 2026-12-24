/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Beat-Synced Kaleido Glitch Filter [FF_EFFECT]",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "uGlitchAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float kick = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.0);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  // Kaleidoscopic polar folding
  float an = 6.2831853 / floor(uFolds);
  float ang = atan(uv.y, uv.x);
  ang = mod(ang + loopT * 0.1, an);
  ang = abs(ang - 0.5 * an);
  
  vec2 kUV = vec2(cos(ang), sin(ang)) * length(uv);
  kUV = rot(loopT * 0.2 + kick * 0.2) * kUV;
  vec2 sampleUV = kUV + 0.5;

  // BPM synced scanline glitch displacement
  float scanline = sin(gl_FragCoord.y * 0.4 + TIME * 12.0);
  float glitchStep = step(0.96 - uGlitchAmount * 0.15 - kick * 0.1, fract(sin(floor(gl_FragCoord.y * 0.05) + TIME * 4.0) * 43758.5453));
  float xShift = glitchStep * (scanline * 0.05 * uGlitchAmount + kick * 0.03);
  sampleUV.x += xShift;

  // RGB Chromatic Aberration
  float split = (uAberration + kick * 0.04 + hi * 0.03);
  vec2 redUV   = clamp(sampleUV + vec2(split, 0.0), 0.0, 1.0);
  vec2 greenUV = clamp(sampleUV, 0.0, 1.0);
  vec2 blueUV  = clamp(sampleUV - vec2(split, 0.0), 0.0, 1.0);

  float r = IMG_NORM_PIXEL(inputImage, redUV).r;
  float g = IMG_NORM_PIXEL(inputImage, greenUV).g;
  float b = IMG_NORM_PIXEL(inputImage, blueUV).b;

  vec3 col = vec3(r, g, b);
  // Vignette
  col *= smoothstep(1.3, 0.4, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
