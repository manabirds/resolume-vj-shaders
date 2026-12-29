/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "MOBIUSRIB: 3D-projected Mobius strip topological light ribbon with polar logarithmic spiral interference and inward-outward beat ripples. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 mobiusPoint3D(float s, float side, float R, float halfW, float twistPhase, float rotA, float rotB) {
  float twist = 0.5 * uTwist * s + twistPhase;
  float rad = R + side * halfW * cos(twist);
  vec3 p = vec3(rad * cos(s), rad * sin(s), side * halfW * sin(twist));
  p.xz = rot2(rotA) * p.xz;
  p.yz = rot2(rotB) * p.yz;
  return p;
}

vec2 project3D(vec3 p, out float depthAtten) {
  float camDist = 2.25;
  float denom = max(camDist - p.z, 0.45);
  float persp = camDist / denom;
  depthAtten = clamp(1.15 - 0.38 * p.z, 0.2, 1.25);
  return p.xy * persp * 0.72;
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float r = length(uv);
  float theta = atan(uv.y, uv.x + 1e-6);
  float logR = log(max(r, 1e-4));

  float spiralCW = sin(logR * 6.5 + theta * 3.0 - loop8 * 2.0 - med * 1.8);
  float spiralCCW = sin(logR * 6.5 - theta * 3.0 + loop8 * 2.0 + tMotion * 0.6);
  float spiralInterf = pow(max(0.5 + 0.5 * spiralCW * spiralCCW, 0.0), 3.0);
  float beatRipple = pow(max(0.5 + 0.5 * sin(r * 16.0 - loop8 * 3.0 - bass * 5.2), 0.0), 4.0) * exp(-abs(r - 0.36) * 5.0);

  float R = 0.36 * uScale * (1.0 + 0.1 * bass);
  float halfW = uRibbonWidth * (0.42 + 0.22 * bass);
  float twistPhase = loop8 + tMotion * 0.6 + med * 1.65;
  float rotA = loop8 + 0.35 * sin(tMotion);
  float rotB = 0.58 + 0.28 * cos(loop8);

  const int SAMPLES = 28;
  float stepS = 6.28318530718 / float(SAMPLES);
  vec3 col = vec3(0.0);
  float proxAccum = 0.0;

  for (int i = 0; i < SAMPLES; i++) {
    float s0 = float(i) * stepS;
    float s1 = float(i + 1) * stepS;

    float dA0, dA1, dB0, dB1;
    vec2 a0 = project3D(mobiusPoint3D(s0, -1.0, R, halfW, twistPhase, rotA, rotB), dA0);
    vec2 a1 = project3D(mobiusPoint3D(s1, -1.0, R, halfW, twistPhase, rotA, rotB), dA1);
    vec2 b0 = project3D(mobiusPoint3D(s0, 1.0, R, halfW, twistPhase, rotA, rotB), dB0);
    vec2 b1 = project3D(mobiusPoint3D(s1, 1.0, R, halfW, twistPhase, rotA, rotB), dB1);

    float distRailA = sdSegment(uv, a0, a1);
    float distRailB = sdSegment(uv, b0, b1);
    float distRib = sdSegment(uv, a0, b0);

    float aaRail = max(fwidth(distRailA), 0.0018);
    float aaRib = max(fwidth(distRib), 0.0018);

    float railMaskA = smoothstep(0.006 + aaRail, 0.0, distRailA) + exp(-distRailA * 52.0) * 0.45 * uGlow;
    float railMaskB = smoothstep(0.006 + aaRail, 0.0, distRailB) + exp(-distRailB * 52.0) * 0.45 * uGlow;
    float ribMask = smoothstep(0.0035 + aaRib, 0.0, distRib) + exp(-distRib * 75.0) * 0.25 * uGlow;

    float pulse = 0.55 + 0.45 * sin(s0 * 2.0 - loop8 * 4.0 - tMotion * 2.0 + bass * 3.0);
    float pulseWave = pow(max(pulse, 0.0), 2.5);

    vec3 railColA = mix(vec3(0.08, 0.78, 1.0), vec3(0.65, 0.22, 1.0), 0.5 + 0.5 * sin(s0 + loop8));
    vec3 railColB = mix(vec3(1.0, 0.35, 0.72), vec3(0.22, 0.95, 0.88), 0.5 + 0.5 * cos(s0 - loop8));
    vec3 ribCol = mix(railColA, railColB, 0.5);

    float glint = 1.0 + high * 1.4 * pow(max(0.5 + 0.5 * sin(s0 * 6.0 + loop8 * 4.0), 0.0), 3.0);
    col += railColA * railMaskA * 0.5 * (dA0 + dA1) * (0.45 + 0.85 * pulseWave) * glint;
    col += railColB * railMaskB * 0.5 * (dB0 + dB1) * (0.45 + 0.85 * pulseWave) * glint;
    col += ribCol * ribMask * 0.35 * (dA0 + dB0) * (0.35 + 0.65 * pulseWave);

    float minD = min(min(distRailA, distRailB), distRib);
    proxAccum += exp(-minD * 18.0);
  }

  vec3 spiralTint = mix(vec3(0.06, 0.45, 0.95), vec3(0.95, 0.48, 0.25), spiralInterf);
  col += spiralTint * spiralInterf * clamp(proxAccum * 0.14, 0.0, 0.85) * (0.45 + 0.7 * uGlow);
  col += vec3(0.35, 0.92, 1.0) * beatRipple * clamp(proxAccum * 0.18, 0.0, 0.9) * (0.4 + 0.9 * bass);

  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
