/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines with polar logarithmic spiral interference, counter-rotating beat ripples, fwidth anti-aliased flux arcs, and traveling charge pulses.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.15, "MAX": 0.85 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

vec3 magPalette(float t) {
  vec3 a = vec3(0.32, 0.48, 0.68);
  vec3 b = vec3(0.34, 0.42, 0.35);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.52, 0.62, 0.78);
  return a + b * cos(TAU * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float tAnim = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0) + TIME * 0.1 * uSpeed;

  vec2 p = uv / max(uScale, 0.25);
  float dPole = clamp(uPoleDist, 0.15, 0.85);
  vec2 rVec1 = p - vec2(-dPole, 0.0);
  vec2 rVec2 = p - vec2(dPole, 0.0);
  float r1 = max(length(rVec1), 0.02);
  float r2 = max(length(rVec2), 0.02);

  float psi = (rVec1.x / r1) - (rVec2.x / r2);
  float pot = log(r2 / r1);

  float density = clamp(uFieldDensity, 4.0, 32.0);
  float fluxCoord = psi * density * 0.5;
  float arcDist = abs(fract(fluxCoord) - 0.5);
  float fw = max(fwidth(fluxCoord), 0.002);
  float fluxLine = smoothstep(0.065 + fw, 0.004, arcDist);

  float pulsePhase = pot * max(uPulseRate, 0.5) - tAnim * (1.0 + 0.4 * lowB);
  float chargePulse = pow(max(sin(pulsePhase * 2.0), 0.0), 6.0) * (0.45 + 1.35 * lowB);

  float rCenter = max(length(p), 0.015);
  float theta = atan(p.y, p.x);
  float logSpiralA = sin(log(rCenter) * 9.0 + theta * 4.0 - tAnim + midB * 1.6);
  float logSpiralB = sin(log(rCenter) * 9.0 - theta * 4.0 + tAnim * 1.0);
  float spiralInterf = pow(max(logSpiralA * logSpiralB, 0.0), 3.0);
  float beatRipple = pow(max(cos(rCenter * 18.0 - loop8 * TAU * 3.0 - lowB * 3.0), 0.0), 5.0);

  float poleCore = (exp(-r1 * 22.0) + exp(-r2 * 22.0)) * (0.65 + 0.75 * highB);
  float fieldMask = exp(-rCenter * 1.25) * smoothstep(0.015, 0.08, min(r1, r2));

  vec3 baseCol = magPalette(psi * 0.4 + loop8 + 0.12 * midB);
  vec3 pulseCol = vec3(0.75, 0.96, 1.0);

  vec3 col = baseCol * fluxLine * (0.95 + 0.45 * uGlow) * fieldMask;
  col += pulseCol * fluxLine * chargePulse * fieldMask;
  col += baseCol * (spiralInterf * 0.42 + beatRipple * 0.32 * (0.4 + lowB)) * uGlow * fieldMask;
  col += mix(baseCol, vec3(1.0), 0.6) * poleCore * (0.7 + 0.5 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
