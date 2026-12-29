/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bessel circular drumhead cymatic standing-wave nodal lines with center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float besselAsymp(float order, float x) {
  float safeX = max(x, 0.25);
  float env = sqrt(2.0 / (3.14159265 * safeX));
  float phaseShift = order * 1.57079632 + 0.78539816;
  float asymp = env * cos(safeX - phaseShift);
  float nearOrigin = pow(clamp(x / max(order + 1.0, 1.0), 0.0, 1.0), min(order, 4.0)) * cos(x * 0.65);
  return mix(nearOrigin, asymp, smoothstep(0.3, 2.8, x));
}

vec2 cymaticWarp(vec2 p, float ph, float breath) {
  float amp = 0.018 + 0.016 * breath;
  p += amp * vec2(sin(p.y * 5.0 + ph), cos(p.x * 5.0 - ph));
  p += amp * 0.5 * vec2(cos(p.x * 9.0 - ph * 2.0), sin(p.y * 9.0 + ph * 2.0));
  return p;
}

vec3 cymaticColor(float energy, float overtone) {
  vec3 teal = vec3(0.04, 0.82, 0.86);
  vec3 sapphire = vec3(0.18, 0.42, 0.98);
  vec3 amber = vec3(1.0, 0.76, 0.32);
  vec3 base = mix(sapphire, teal, smoothstep(0.0, 0.7, energy));
  return mix(base, amber, clamp(overtone * 0.75, 0.0, 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float t = TIME * uSpeed * 0.78539816339;

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float rawR = length(uv);
  float breath = 0.5 + 0.5 * sin(loopPhase) + bass * 0.65;
  vec2 warpedUV = cymaticWarp(uv, loopPhase + t * 0.3, breath);

  float r = length(warpedUV);
  float theta = atan(warpedUV.y, warpedUV.x);
  float kBase = uRadialFreq * (1.0 + 0.18 * bass + 0.06 * sin(loopPhase));
  float nBase = floor(uAngularOrder + 0.5);

  float field = 0.0;
  float overtoneField = 0.0;
  const int MODES = 5;

  for (int m = 0; m < MODES; m++) {
    float fm = float(m);
    float n = nBase + fm * 2.0;
    float k = kBase * (1.0 + fm * 0.24);
    float phi = loopPhase * (1.0 + fm * 0.5) + t * 0.4 + med * (1.2 + fm * 0.3);
    float modeAmp = 1.0 / (1.0 + fm * 0.55);
    float val = besselAsymp(n, k * r) * cos(n * theta + phi);
    field += val * modeAmp;
    overtoneField += abs(val) * fm * 0.22;
  }

  float grad = max(fwidth(field), 1e-4);
  float isoNorm = abs(field) / grad;
  float nodalLine = smoothstep(2.0, 0.2, isoNorm);
  float nodalHalo = exp(-abs(field) * 7.5);
  float shimmer = smoothstep(1.2, 0.0, isoNorm) * (0.3 + high * 1.6);

  float ringMask = smoothstep(safeGap, safeGap + 0.07, rawR) * smoothstep(0.98, 0.72, rawR);
  vec3 col = cymaticColor(nodalHalo, shimmer + overtoneField * 0.35);
  col *= (nodalLine * 1.45 + nodalHalo * 0.55 + shimmer * 0.45) * uGlow * ringMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
