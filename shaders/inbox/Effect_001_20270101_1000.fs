/*{
  "ISFVSN": "2.0",
  "TYPE": "image",
  "DESCRIPTION": "[Layer1 / Effect] Live input video fractures through a rotating radial prism lens that applies beat-reactive kaleidoscopic wedge mirroring, curved radial barrel pinch, and velocity-scaled RGB chromatic edge dispersion.",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFoldCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uPinchWarp", "TYPE": "float", "DEFAULT": 0.45, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioPulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 kaleido(vec2 p, float folds, float rot) {
  float a = atan(p.y, p.x) + rot;
  float r = length(p);
  float segment = 6.2831853 / folds;
  a = mod(a, segment);
  a = abs(a - segment * 0.5);
  return vec2(cos(a), sin(a)) * r;
}

void main() {
  vec2 uvNorm = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioPulse;
  
  float rot = t + audioKick * 0.2;
  vec2 kP = kaleido(p, floor(uFoldCount + 0.5), rot);
  
  float r = length(kP);
  float barrel = 1.0 + (uPinchWarp + audioKick * 0.3) * r * r;
  kP = kP * barrel;
  
  vec2 sampleCenter = vec2(0.5);
  vec2 aspectCorrect = vec2(min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.x, min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.y);
  vec2 mappedUv = sampleCenter + kP * aspectCorrect;
  
  float disp = uDispersion * (1.0 + audioKick * 1.5);
  vec2 dir = normalize(kP + 1e-4) * disp * aspectCorrect;
  
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(mappedUv + dir, 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(mappedUv, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(mappedUv - dir, 0.0, 1.0));
  
  vec3 col = vec3(cR.r, cG.g, cB.b);
  col += vec3(0.08 * sin(t + kP.x * 8.0 + hueShift * 6.28));
  gl_FragColor = vec4(col, 1.0);
}
