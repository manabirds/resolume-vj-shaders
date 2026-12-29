/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lighthouse prism rings with hyperbolic circle-inversion geodesic arcs, spectral rims, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 c) {
  return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSweepSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float centerMask = smoothstep(safeGap, safeGap + 0.045, r);

  float safeDot = max(dot(uv, uv), 0.08);
  vec2 invUv = uv / safeDot;
  float geoArcField = 0.0;
  const int N_GEO = 4;
  for (int i = 0; i < N_GEO; i++) {
    float fi = float(i);
    float rotA = animAng + fi * (PI * 0.5) + midEnv * 1.2;
    vec2 centerP = 0.85 * vec2(cos(rotA), sin(rotA));
    float dGeo = abs(length(invUv - centerP) - 1.15);
    geoArcField += smoothstep(0.035 + fwidth(dGeo), 0.004, dGeo);
  }

  float runtimeCadence = 1.0 + 0.18 * sin(RENDERSIZE.x * 0.013 + animAng);
  float ringCoord = (r - safeGap) * uRingDensity * runtimeCadence - bassEnv * 1.6;
  float asymSkew = 0.15 * sin(theta * 3.0 + animAng);
  float dispShift = clamp(uDispersion + 0.4 * highEnv, 0.0, 1.4) * 0.075;

  vec3 sawR = fract(ringCoord + asymSkew + vec3(dispShift, 0.0, -dispShift));
  vec3 prismRamp = pow(sawR, vec3(2.8));

  float fwRing = max(fwidth(ringCoord), 0.02);
  vec3 rimEdge = smoothstep(0.08 + fwRing, 0.005, abs(sawR - 0.94));

  float notchGate = smoothstep(0.18, 0.65, 0.5 + 0.5 * cos(theta * 12.0 - animAng * 2.0));
  float sweepBeam = 0.0;
  const int NUM_ARCS = 4;
  for (int k = 0; k < NUM_ARCS; k++) {
    float fk = float(k);
    float beamAng = animAng * (mod(fk, 2.0) < 0.5 ? 1.0 : -2.0) + fk * (PI * 0.5) + midEnv * 2.2;
    float dAng = abs(atan(sin(theta - beamAng), cos(theta - beamAng)));
    sweepBeam += exp(-dAng * 6.5) * (0.6 + 0.4 * cos(fk + animAng));
  }

  float outerAtten = smoothstep(safeGap - 0.01, safeGap + 0.08, r) * exp(-max(r - safeGap - 0.22, 0.0) * 2.2);
  vec3 lensBody = mix(vec3(0.08, 0.55, 0.96), vec3(0.96, 0.72, 0.28), prismRamp.r) * prismRamp * 0.45;
  vec3 spectralRim = rimEdge * vec3(1.0, 0.95, 0.92) * (0.65 + 1.15 * highEnv);
  vec3 geoTint = vec3(0.32, 0.92, 1.0) * geoArcField * 0.35;

  vec3 col = (lensBody * (0.35 + 1.1 * sweepBeam) + spectralRim * notchGate + geoTint) * outerAtten * uGlow;
  col *= centerMask;

  col = acesApprox(col * 1.35) * 1.5;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
