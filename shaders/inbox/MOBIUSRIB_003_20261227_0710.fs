/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous 3D-projected Mobius strip topological light ribbon with 2.5D analytical SDF surface normals, orbiting 3D point light, Fresnel rim highlights, and traveling energy pulses.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 mobiusPoint(float u, float v, float majorR, float twistRate) {
  float halfAng = 0.5 * u * twistRate;
  float r = majorR + v * cos(halfAng);
  return vec3(r * cos(u), r * sin(u), v * sin(halfAng));
}

vec2 project3D(vec3 p, float camDist, out float invZ) {
  invZ = camDist / max(camDist - p.z, 0.35);
  return p.xy * invZ;
}

vec3 segClosest(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float denom = max(dot(ba, ba), 1e-6);
  float h = clamp(dot(pa, ba) / denom, 0.0, 1.0);
  vec2 diff = pa - ba * h;
  return vec3(length(diff), diff.x, diff.y);
}

vec3 mobiusPalette(float t) {
  vec3 a = vec3(0.45, 0.55, 0.65);
  vec3 b = vec3(0.45, 0.42, 0.35);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.32, 0.62);
  return a + b * cos(TAU * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = mod(TIME, 8.0) / 8.0;
  float tPhase = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0) + TIME * 0.15 * uSpeed;
  float majorR = 0.52 * uScale;
  float width = uRibbonWidth * (1.0 + 0.32 * bass) * uScale;
  float twistRate = uTwist + 0.35 * sin(tPhase + med * 1.4);

  vec3 lightPos = vec3(0.85 * cos(loop8 * TAU), 0.72 * sin(loop8 * TAU * 2.0), 1.15);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  const int SAMPLES = 28;
  float minRailDist = 10.0;
  vec2 bestGrad = vec2(0.0, 1.0);
  float bestDepth = 1.0;
  float bestParam = 0.0;
  vec3 col = vec3(0.0);

  float tiltX = 0.68 + 0.22 * sin(tPhase);
  float tiltY = 0.45 * cos(tPhase * 0.5) + loop8 * TAU * 0.5;

  for (int i = 0; i < SAMPLES; i++) {
    float f0 = float(i) / float(SAMPLES);
    float f1 = float(i + 1) / float(SAMPLES);
    float u0 = f0 * TAU;
    float u1 = f1 * TAU;

    vec3 a0 = mobiusPoint(u0, width, majorR, twistRate);
    vec3 a1 = mobiusPoint(u1, width, majorR, twistRate);
    vec3 b0 = mobiusPoint(u0, -width, majorR, twistRate);
    vec3 b1 = mobiusPoint(u1, -width, majorR, twistRate);

    a0.yz = rot2(tiltX) * a0.yz; a0.xz = rot2(tiltY) * a0.xz;
    a1.yz = rot2(tiltX) * a1.yz; a1.xz = rot2(tiltY) * a1.xz;
    b0.yz = rot2(tiltX) * b0.yz; b0.xz = rot2(tiltY) * b0.xz;
    b1.yz = rot2(tiltX) * b1.yz; b1.xz = rot2(tiltY) * b1.xz;

    float zA0; float zA1; float zB0; float zB1;
    vec2 pA0 = project3D(a0, 2.4, zA0);
    vec2 pA1 = project3D(a1, 2.4, zA1);
    vec2 pB0 = project3D(b0, 2.4, zB0);
    vec2 pB1 = project3D(b1, 2.4, zB1);

    vec3 sTop = segClosest(uv, pA0, pA1);
    vec3 sBot = segClosest(uv, pB0, pB1);
    vec3 sRib = segClosest(uv, pA0, pB0);

    float aa = max(fwidth(uv.x) + fwidth(uv.y), 0.0018);
    float depthTop = clamp(0.5 * (zA0 + zA1) * 0.55, 0.25, 1.35);
    float depthBot = clamp(0.5 * (zB0 + zB1) * 0.55, 0.25, 1.35);
    float depthRib = clamp(0.5 * (zA0 + zB0) * 0.52, 0.22, 1.3);

    float pulse1 = 0.55 + 0.45 * pow(max(sin(f0 * TAU * 2.0 - loop8 * TAU * 2.0), 0.0), 3.0);
    float pulse2 = 0.55 + 0.45 * pow(max(sin(f0 * TAU * 2.0 - loop8 * TAU * 2.0 + PI), 0.0), 3.0);

    float coreTop = smoothstep(0.009 + aa, 0.001, sTop.x);
    float haloTop = exp(-sTop.x * (24.0 - 8.0 * bass)) * 0.38;
    vec3 toneTop = mobiusPalette(f0 + 0.15 * loop8);
    col += toneTop * (coreTop * (1.2 + high * 0.8) + haloTop * uGlow) * depthTop * pulse1;

    float coreBot = smoothstep(0.009 + aa, 0.001, sBot.x);
    float haloBot = exp(-sBot.x * (24.0 - 8.0 * bass)) * 0.38;
    vec3 toneBot = mobiusPalette(f0 + 0.5 + 0.15 * loop8);
    col += toneBot * (coreBot * (1.2 + high * 0.8) + haloBot * uGlow) * depthBot * pulse2;

    float coreRib = smoothstep(0.0055 + aa, 0.0008, sRib.x);
    float haloRib = exp(-sRib.x * 38.0) * 0.22;
    col += mix(toneTop, toneBot, 0.5) * (coreRib * 0.75 + haloRib * uGlow) * depthRib;

    float localMin = min(sTop.x, min(sBot.x, sRib.x));
    if (localMin < minRailDist) {
      minRailDist = localMin;
      vec2 g = sTop.x <= sBot.x ? sTop.yz : sBot.yz;
      if (sRib.x < min(sTop.x, sBot.x)) {
        g = sRib.yz;
        bestDepth = depthRib;
      } else {
        bestDepth = sTop.x <= sBot.x ? depthTop : depthBot;
      }
      bestGrad = g / max(localMin, 1e-4);
      bestParam = f0;
    }
  }

  float tubeProfile = clamp(minRailDist / 0.045, 0.0, 1.0);
  vec3 normal25D = normalize(vec3(bestGrad * sin(tubeProfile * PI * 0.5), max(cos(tubeProfile * PI * 0.5), 0.15)));
  vec3 surfPos = vec3(uv, bestDepth * 0.4);
  vec3 L = normalize(lightPos - surfPos);
  vec3 H = normalize(L + viewDir);
  float diff = max(dot(normal25D, L), 0.0);
  float spec = pow(max(dot(normal25D, H), 0.0), 36.0);
  float fresnel = pow(1.0 - max(dot(normal25D, viewDir), 0.0), 3.0);
  float sdfMask = exp(-minRailDist * 26.0);

  vec3 metalTint = mix(vec3(0.25, 0.85, 1.0), vec3(1.0, 0.55, 0.95), 0.5 + 0.5 * sin(bestParam * TAU));
  col += metalTint * (diff * 0.35 + fresnel * (0.65 + 0.8 * high) + spec * (1.2 + 0.9 * bass)) * sdfMask * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
