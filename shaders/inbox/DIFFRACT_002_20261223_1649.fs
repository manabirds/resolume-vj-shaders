/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern with 3-wavelength RGB spectral dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 spectralDispersion(float x, float disp) {
  return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow) * 1.8 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;
  float shimmer = shapeAudio(uAudioHigh) * 0.5;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float crossBeam = exp(-abs(uv.x * uv.y) * 80.0 * uBeamSharpness) * 2.0;
  float slitFactor = sin(theta * uSlits + loopT);
  float phaseDisp = r * uScale - loopT * 2.0 + slitFactor * 3.0;

  vec3 spec = spectralDispersion(phaseDisp, uDispersion + shimmer * 0.2);
  float beamCore = pow(clamp(abs(slitFactor), 0.0, 1.0), uBeamSharpness);
  vec3 col = spec * beamCore * (1.2 + kick * 1.5);
  col += vec3(0.9, 0.95, 1.0) * crossBeam * (1.0 + kick);

  col *= smoothstep(uCenterDim, uCenterDim + 0.15, r);
  col *= smoothstep(1.3, 0.25, r) * uGlow;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
