/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder optical interferometer phase-shift fringes framing a clean center logo safe zone with 2.5D analytical SDF surface normals, orbiting 3D point light, Fresnel rim highlights, and RGB dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

vec2 phaseGrad(vec2 p, vec2 srcA, vec2 srcB, vec2 tiltDir, float k) {
  vec2 dA = p - srcA;
  vec2 dB = p - srcB;
  vec2 gA = dA / max(length(dA), 0.03);
  vec2 gB = dB / max(length(dB), 0.03);
  return k * (gA - gB + 0.55 * tiltDir);
}

float evalPhase(vec2 p, vec2 srcA, vec2 srcB, vec2 tiltDir, float k, float shift) {
  float rA = length(p - srcA);
  float rB = length(p - srcB);
  return k * (rA - rB + 0.55 * dot(p, tiltDir)) + shift;
}

float fringeChannel(float phi) {
  float wave = 0.5 + 0.5 * cos(phi);
  float crest = pow(wave, 5.5);
  float fw = max(fwidth(phi), 0.002);
  float aa = smoothstep(0.0, 0.35, 1.0 / (1.0 + fw * 0.35));
  return crest * aa;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = mod(TIME, 8.0) / 8.0;
  float loopAng = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float shift = loopAng + TIME * 0.2 * uSpeed + bass * 2.4;

  float tiltAng = 0.35 * sin(loop8 * TAU) + med * 0.9;
  vec2 tiltDir = vec2(cos(tiltAng), sin(tiltAng));
  vec2 srcA = vec2(0.18 * cos(loop8 * TAU), 0.14 * sin(loop8 * TAU));
  vec2 srcB = -srcA;

  float k = uFringeDensity;
  float disp = uDispersion * (1.0 + 1.15 * high);
  float phiR = evalPhase(uv, srcA, srcB, tiltDir, k * (1.0 - 0.14 * disp), shift);
  float phiG = evalPhase(uv, srcA, srcB, tiltDir, k, shift + 0.25 * disp);
  float phiB = evalPhase(uv, srcA, srcB, tiltDir, k * (1.0 + 0.16 * disp), shift + 0.5 * disp);

  float iR = fringeChannel(phiR);
  float iG = fringeChannel(phiG);
  float iB = fringeChannel(phiB);
  vec3 fringeCol = vec3(iR * 0.65 + iG * 0.2, iG * 0.95 + iB * 0.25, iB * 1.15 + iR * 0.35);

  vec2 grad = phaseGrad(uv, srcA, srcB, tiltDir, k);
  float gradSlope = sin(phiG) * 0.45;
  vec3 normal25D = normalize(vec3(-normalize(grad) * gradSlope, max(sqrt(max(1.0 - gradSlope * gradSlope, 0.04)), 0.15)));

  vec3 lightPos = vec3(0.9 * cos(loop8 * TAU + 1.0), 0.75 * sin(loop8 * TAU * 2.0), 1.15);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 L = normalize(lightPos - vec3(uv, 0.2 * iG));
  vec3 H = normalize(L + viewDir);

  float diff = max(dot(normal25D, L), 0.0);
  float spec = pow(max(dot(normal25D, H), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(normal25D, viewDir), 0.0), 3.0);

  vec3 crestTint = mix(vec3(0.15, 0.9, 1.0), vec3(0.95, 0.35, 1.0), 0.5 + 0.5 * cos(phiG * 0.25));
  float ridgeMask = smoothstep(0.12, 0.65, max(iR, max(iG, iB)));

  vec3 col = fringeCol * (0.95 + 0.45 * uGlow);
  col += crestTint * (diff * 0.35 + fresnel * (0.7 + 0.65 * high) + spec * (1.1 + 0.85 * bass)) * ridgeMask * uGlow;

  float r = length(uv);
  float safeGap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(safeGap - 0.05, safeGap + 0.09, r);
  float outerVignette = 1.0 - smoothstep(0.75, 1.15, r);
  col *= centerMask * outerVignette;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
