/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous 3D-projected Mobius strip topological light ribbon with dual-layer Z-parallax optical interference, 3-wavelength RGB chromatic dispersion, and depth fog.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float sdSegment2D(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 mobiusPos(float u, float v, float halfTwists, float majorR, float halfW, float rotY, float rotX) {
  float tw = halfTwists * u;
  float rad = majorR + v * halfW * cos(tw);
  vec3 pos = vec3(rad * cos(u), rad * sin(u), v * halfW * sin(tw));
  pos.xz = rot2(rotY) * pos.xz;
  pos.yz = rot2(rotX) * pos.yz;
  return pos;
}

vec2 project3D(vec3 p3, float zOffset, float scl, out float depthVal) {
  float zCam = 2.65 + p3.z + zOffset;
  float invZ = 1.85 / max(zCam, 0.35);
  depthVal = max(0.0, zCam - 1.4);
  return p3.xy * invZ * scl;
}

float evalMobiusLayer(vec2 p, float zOffset, float tPhase, float twistFreq, float rWidth, float scl, float pulseShift, float highGlint, out float outDepth, out float outPulse) {
  const int SAMPLES = 28;
  float rotY = tPhase;
  float rotX = 0.55 + 0.35 * sin(tPhase * 0.5);
  float halfTwists = 0.5 * floor(twistFreq * 2.0 + 0.5);
  float energy = 0.0;
  float weightedDepth = 0.0;
  float weightedPulse = 0.0;
  float weightSum = 1e-4;

  for (int i = 0; i < SAMPLES; i++) {
    float f0 = float(i) / float(SAMPLES);
    float f1 = float(i + 1) / float(SAMPLES);
    float u0 = f0 * TAU;
    float u1 = f1 * TAU;

    float dA0, dA1, dB0, dB1;
    vec3 pA0 = mobiusPos(u0, -1.0, halfTwists, 0.62, rWidth, rotY, rotX);
    vec3 pA1 = mobiusPos(u1, -1.0, halfTwists, 0.62, rWidth, rotY, rotX);
    vec3 pB0 = mobiusPos(u0,  1.0, halfTwists, 0.62, rWidth, rotY, rotX);
    vec3 pB1 = mobiusPos(u1,  1.0, halfTwists, 0.62, rWidth, rotY, rotX);

    vec2 qA0 = project3D(pA0, zOffset, scl, dA0);
    vec2 qA1 = project3D(pA1, zOffset, scl, dA1);
    vec2 qB0 = project3D(pB0, zOffset, scl, dB0);
    vec2 qB1 = project3D(pB1, zOffset, scl, dB1);

    float distRailA = sdSegment2D(p, qA0, qA1);
    float distRailB = sdSegment2D(p, qB0, qB1);
    float distRib   = sdSegment2D(p, qA0, qB0);

    float fwA = max(fwidth(distRailA), 0.0018);
    float fwB = max(fwidth(distRailB), 0.0018);
    float fwR = max(fwidth(distRib), 0.0020);

    float railGlow = smoothstep(fwA * 2.2, 0.0, distRailA) + 0.35 * exp(-distRailA * 38.0)
                   + smoothstep(fwB * 2.2, 0.0, distRailB) + 0.35 * exp(-distRailB * 38.0);
    float ribGlow  = 0.55 * smoothstep(fwR * 2.0, 0.0, distRib) + 0.22 * exp(-distRib * 42.0);

    float segDepth = 0.25 * (dA0 + dA1 + dB0 + dB1);
    float fog = exp(-segDepth * 0.72);
    float pulse = pow(0.5 + 0.5 * cos(u0 * 2.0 - pulseShift), 3.0);
    float glint = 1.0 + highGlint * (0.4 + 0.6 * sin(u0 * 6.0 + pulseShift * 2.0));
    float contrib = (railGlow * (0.75 + 0.85 * pulse) * glint + ribGlow * (0.45 + 0.55 * pulse)) * fog;

    energy += contrib;
    weightedDepth += segDepth * contrib;
    weightedPulse += pulse * contrib;
    weightSum += contrib;
  }

  outDepth = weightedDepth / weightSum;
  outPulse = weightedPulse / weightSum;
  return energy;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  float twistMod = uTwist + med * 0.65;
  float widthMod = uRibbonWidth * (1.0 + 0.35 * bass);
  float pulseShift = tLoop * 2.0 + bass * 1.4;

  vec2 radialDir = normalize(uv + vec2(1e-5));
  float disp = (0.0045 + 0.0065 * high) * length(uv);

  float dR, pR, dG, pG, dB, pB;
  float eR = evalMobiusLayer(uv + radialDir * disp, 0.0, tLoop, twistMod, widthMod, uScale, pulseShift, high, dR, pR);
  float eG = evalMobiusLayer(uv,                    0.0, tLoop, twistMod, widthMod, uScale, pulseShift, high, dG, pG);
  float eB = evalMobiusLayer(uv - radialDir * disp, 0.0, tLoop, twistMod, widthMod, uScale, pulseShift, high, dB, pB);

  float dBack, pBack;
  vec2 uvParallax = uv * 0.88 + vec2(0.03 * sin(tLoop), 0.025 * cos(tLoop));
  float eBack = evalMobiusLayer(uvParallax, 0.72, tLoop * 0.5 + 0.9, twistMod, widthMod * 0.92, uScale * 0.94, -pulseShift * 0.5, high * 0.5, dBack, pBack);

  float interf = 0.75 + 0.25 * cos((eG - eBack) * 3.14159);
  vec3 frontCol = vec3(eR, eG, eB) * interf;
  vec3 palBase = mix(vec3(0.05, 0.45, 0.98), vec3(0.15, 0.92, 1.0), clamp(pG, 0.0, 1.0));
  vec3 palPulse = mix(palBase, vec3(0.95, 0.98, 1.0), clamp(pG * 0.8 + high * 0.35, 0.0, 1.0));
  vec3 palBack = mix(vec3(0.28, 0.12, 0.78), vec3(0.06, 0.52, 0.95), clamp(pBack, 0.0, 1.0));

  vec3 col = frontCol * palPulse * (0.48 + 0.52 * uGlow)
           + vec3(eBack * 0.42) * palBack * (0.4 + 0.5 * uGlow);
  col *= (1.0 + 0.45 * bass);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
