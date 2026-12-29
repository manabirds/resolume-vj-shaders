/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kaleidoscopic N-fold optical diffraction grating with 3-wavelength RGB spectral dispersion surrounding a clean dark center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 0.75 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 kaleidoSectorFold(vec2 p, float sectors, float rotAng) {
  float r = length(p);
  float a = atan(p.y, p.x) + rotAng;
  float slice = 6.28318530718 / max(sectors, 2.0);
  a = abs(mod(a + 0.5 * slice, slice) - 0.5 * slice);
  return r * vec2(cos(a), sin(a));
}

float gratingOrder(vec2 kUv, float wavelength, float slits, float sharp, float t, float highShimmer) {
  float beta = kUv.x * slits * wavelength;
  float env = sin(beta * 0.5) / max(abs(beta * 0.5), 1e-3);
  float grating = abs(sin(beta * 2.5 - t * 2.0)) / max(abs(sin(beta * 0.25)) + 0.14, 0.14);
  float crossBeam = exp(-abs(kUv.y) * (10.0 * sharp)) * (0.45 + 0.55 * pow(abs(env), sharp));
  float dash = 0.5 + 0.5 * cos(length(kUv) * slits * 2.4 * wavelength - t * 3.0 + highShimmer * 2.0);
  float spike = pow(clamp(grating * 0.16, 0.0, 1.4), sharp) * exp(-abs(kUv.y) * 5.5);
  float fw = max(fwidth(kUv.y), 1e-4);
  float razor = smoothstep(0.018 + fw * 1.5, 0.0, abs(kUv.y)) * (0.4 + 0.6 * dash);
  return crossBeam + spike * dash + razor * 0.75;
}

vec3 diffractSpectrumRGB(vec2 kUv, vec2 rawUv, float slits, float disp, float sharp, float t, float highShimmer) {
  float wR = 1.0 - disp * 0.22;
  float wG = 1.0;
  float wB = 1.0 + disp * 0.22;

  float chR = gratingOrder(kUv, wR, slits, sharp, t, highShimmer);
  float chG = gratingOrder(kUv, wG, slits, sharp, t, highShimmer);
  float chB = gratingOrder(kUv, wB, slits, sharp, t, highShimmer);

  float crossAxis = exp(-min(abs(rawUv.x), abs(rawUv.y)) * (14.0 * sharp));
  vec3 prism = vec3(0.95, 0.35, 0.85) * chR * vec3(1.0, 0.3, 0.5)
             + vec3(0.15, 0.96, 0.78) * chG * vec3(0.2, 1.0, 0.7)
             + vec3(0.25, 0.65, 1.00) * chB * vec3(0.3, 0.6, 1.0);
  vec3 goldMix = vec3(1.0, 0.82, 0.32) * (chR * chG) * 0.55;
  return prism + goldMix + vec3(0.4, 0.95, 1.0) * crossAxis * 0.45;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  vec2 scaledUv = uv * uScale;
  float sectors = 8.0 + 4.0 * floor(mod(uSlits * 0.25, 3.0));
  vec2 kUv = kaleidoSectorFold(scaledUv, sectors, t * 0.25 + mid * 0.4);

  vec3 col = diffractSpectrumRGB(kUv, scaledUv, uSlits, uDispersion, uBeamSharpness, t, high);
  float outerRing = exp(-abs(length(uv) - 0.46) * 24.0) * (0.25 + 0.75 * high);
  col += vec3(0.22, 0.92, 1.0) * outerRing;
  col *= (0.65 + 0.75 * uGlow + 0.95 * kick);

  float safeR = uCenterDim > 0.001 ? max(uCenterDim, 0.35) : 0.0;
  float centerMask = uCenterDim > 0.001 ? smoothstep(safeR - 0.025, safeR + 0.085, length(uv)) : 1.0;
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
