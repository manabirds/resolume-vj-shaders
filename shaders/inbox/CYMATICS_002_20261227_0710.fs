/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Circular drumhead Bessel cymatic standing-wave nodal filaments with bilateral mirror stepped geometric arches and vertical edge-sweep pulses around a pitch-black center logo safe zone. [Layer3 / Blend: Add or Screen]",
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

float besselAsymp(float order, float kr) {
  float safeKr = max(kr, 0.28);
  float env = sqrt(2.0 / (PI * safeKr));
  float coreFade = smoothstep(0.0, 1.4, kr);
  float phase = kr - order * 0.5 * PI - 0.78539816;
  return mix(pow(clamp(kr * 0.45, 0.0, 1.0), min(order, 3.0)), 1.0, coreFade) * env * cos(phase);
}

vec3 cymaticSpectrum(float t, float shimmer) {
  vec3 deepCobalt = vec3(0.08, 0.26, 0.95);
  vec3 electricCyan = vec3(0.12, 0.86, 0.98);
  vec3 warmGold = vec3(1.0, 0.78, 0.34);
  vec3 base = mix(deepCobalt, electricCyan, smoothstep(0.0, 0.65, t));
  return mix(base, warmGold, smoothstep(0.55, 1.0, t) * (0.65 + 0.35 * shimmer));
}

float steppedArchFrame(vec2 uv, float loopAngle, float highPulse) {
  vec2 muv = vec2(abs(uv.x), uv.y);
  float stepX = floor(muv.x * 10.0) / 10.0;
  float archCurve = 0.58 - 0.72 * pow(max(stepX - 0.16, 0.0), 1.55);
  float archEdge = abs(muv.y - archCurve);
  float archLine = exp(-archEdge / max(fwidth(archEdge), 0.002) * 0.85);
  float colRail = exp(-abs(fract(muv.x * 6.0) - 0.5) * 28.0) * smoothstep(0.32, 0.62, muv.x);
  float sweepY = sin(loopAngle + muv.x * 2.4) * 0.48;
  float vertSweep = exp(-abs(muv.y - sweepY) * 9.0) * smoothstep(0.42, 0.78, muv.x);
  float archGate = smoothstep(0.30, 0.46, muv.x);
  return (archLine * 0.75 + colRail * 0.45 + vertSweep * (0.85 + 0.75 * highPulse)) * archGate;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, abs(uv.x) + 1e-4);

  float safeZone = smoothstep(uCenterGap - 0.025, uCenterGap + 0.065, r);
  float outerRim = smoothstep(1.08, 0.74, r);
  float rMod = max(r - uCenterGap * 0.55, 0.02) * (1.0 + 0.14 * bass);

  float waveSum = 0.0;
  float harmonicAcc = 0.0;
  const int MODES = 5;
  for (int i = 0; i < MODES; i++) {
    float fi = float(i);
    float n = floor(uAngularOrder) + fi * 2.0;
    float k = uRadialFreq * (0.72 + 0.19 * fi) * (1.0 + 0.12 * sin(loopAngle + fi));
    float phi = loopAngle * (1.0 + 0.5 * fi) + med * 1.45 * (fi + 1.0);
    float modeVal = besselAsymp(n, k * rMod) * cos(n * theta + phi);
    float weight = 1.0 / (1.0 + 0.45 * fi);
    waveSum += modeVal * weight;
    harmonicAcc += abs(modeVal) * (0.25 + 0.15 * fi);
  }

  float gradDist = abs(waveSum) / max(fwidth(waveSum), 1e-4);
  float nodalLine = exp(-gradDist * 0.92);
  float nodalHalo = pow(clamp(1.0 / (1.0 + gradDist * 0.22), 0.0, 1.0), 2.2) * uGlow;

  float archEnergy = steppedArchFrame(uv, loopAngle, high);
  float membraneIntensity = (nodalLine * 1.35 + nodalHalo * 0.65) * safeZone * outerRim;

  vec3 colMembrane = cymaticSpectrum(clamp(harmonicAcc * 0.85, 0.0, 1.0), high) * membraneIntensity;
  vec3 colArch = mix(vec3(0.10, 0.42, 0.98), vec3(0.95, 0.45, 1.0), 0.5 + 0.5 * sin(loopAngle)) * archEnergy * uGlow * safeZone;

  vec3 col = colMembrane + colArch * (0.65 + 0.55 * bass);
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float floorCut = smoothstep(0.02, 0.08, luma);
  col *= floorCut;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
