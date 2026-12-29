/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyperbolic circle-inversion folded Bessel circular drumhead cymatic standing-wave nodal filaments with center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int MODES = 5;

float besselMode(float orderN, float kr) {
  float x = max(kr, 0.001);
  float env = sqrt(2.0 / max(PI * x, 0.12));
  float asymp = env * cos(x - orderN * 1.57079632679 - 0.78539816339);
  float core = pow(clamp(x * 0.28, 0.0, 1.0), min(orderN, 4.0)) * cos(x * 0.5);
  return mix(core, asymp, smoothstep(0.4, 3.2, x));
}

vec2 hyperbolicFold(vec2 p, float phaseVal) {
  float r2 = max(dot(p, p), 0.035);
  vec2 inv = p / r2;
  vec2 warped = mix(p, inv * 0.26, 0.36);
  float ang = atan(warped.y, warped.x);
  float geoArc = 0.045 * sin(ang * 4.0 + length(warped) * 6.0 - phaseVal);
  return warped + vec2(cos(ang), sin(ang)) * geoArc;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = TIME * (TAU / 8.0);
  float animPhase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  float rawR = length(uv);
  float safeGap = max(uCenterGap, 0.35);

  vec2 hPos = hyperbolicFold(uv, animPhase);
  float r = length(hPos);
  float theta = atan(hPos.y, hPos.x);

  float standingVal = 0.0;
  float overtoneVal = 0.0;

  for (int i = 0; i < MODES; i++) {
    float fi = float(i);
    float nOrder = max(1.0, floor(uAngularOrder + 0.5) + fi * 2.0 - 2.0);
    float kFreq = uRadialFreq * (0.72 + fi * 0.16) * (1.0 + bass * 0.18);
    float phi = animPhase * (1.0 + fi * 0.5) + med * (1.4 + fi * 0.35);
    float weight = 1.0 / (1.0 + fi * 0.45);
    float radial = besselMode(nOrder, kFreq * r);
    float angular = cos(nOrder * theta + phi + sin(r * 5.0 - animPhase) * 0.35);
    standingVal += weight * radial * angular;
    overtoneVal += weight * sin((kFreq * 1.45) * r - nOrder * theta + phi);
  }

  float gradNorm = max(fwidth(standingVal), 0.0001);
  float nodalDist = abs(standingVal) / gradNorm;
  float filament = exp(-nodalDist * 1.35) + 0.28 / (1.0 + nodalDist * nodalDist * 0.85);

  float overDist = abs(overtoneVal) / max(fwidth(overtoneVal), 0.0001);
  float overFilament = exp(-overDist * 1.9) * (0.35 + high * 1.8);

  float geodesicRing = abs(sin(r * 11.0 - theta * 2.0 + animPhase) * 0.5);
  float shimmer = exp(-abs(rawR - safeGap - 0.03) * 28.0) * (0.35 + 0.65 * sin(theta * 12.0 + animPhase * 2.0) * 0.5 + 0.5);
  float outerRim = smoothstep(0.45, 0.92, rawR) * (0.25 + high * 0.9) * (0.5 + 0.5 * cos(theta * 8.0 - animPhase));

  float gapMask = smoothstep(safeGap - 0.03, safeGap + 0.055, rawR);
  float outerFade = 1.0 - smoothstep(0.86, 1.18, rawR);

  vec3 cCyan = vec3(0.10, 0.88, 1.00);
  vec3 cIndigo = vec3(0.32, 0.42, 1.00);
  vec3 cGold = vec3(1.00, 0.78, 0.32);

  float toneMix = clamp(0.5 + 0.5 * sin(r * 7.0 - animPhase + geodesicRing), 0.0, 1.0);
  vec3 baseTone = mix(cCyan, cIndigo, toneMix);
  vec3 col = baseTone * filament * (0.85 + uGlow * 1.15);
  col += mix(cCyan, cGold, 0.65) * overFilament * uGlow;
  col += mix(cIndigo, cGold, 0.4) * (shimmer + outerRim * 0.45) * (0.45 + high + bass * 0.6);

  col *= gapMask * outerFade;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
