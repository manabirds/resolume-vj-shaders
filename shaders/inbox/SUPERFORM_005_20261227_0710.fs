/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gielis Superformula geometric emblem with kaleidoscopic N-fold angular sector folding surrounding a clean dark center logo safe zone, fwidth anti-aliased contour rings, and chromatic edge offset.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float superformulaR(float theta, float m, float n1, float n2, float n3) {
  float t1 = abs(cos(m * theta * 0.25));
  float t2 = abs(sin(m * theta * 0.25));
  float sumPow = pow(max(t1, 1e-4), n2) + pow(max(t2, 1e-4), n3);
  return pow(max(sumPow, 1e-4), -1.0 / max(n1, 0.2));
}

vec3 iceVioletPalette(float t) {
  vec3 a = vec3(0.45, 0.58, 0.72);
  vec3 b = vec3(0.42, 0.36, 0.32);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.48, 0.58, 0.72);
  return a + b * cos(TAU * (c * t + d));
}

float evalSuperRing(float r, float thetaFold, float m, float n1, float n2, float n3, float layers) {
  float sfR = superformulaR(thetaFold, m, n1, n2, n3) * 0.42;
  float field = (r - 0.35) / max(sfR, 0.08);
  float phaseField = field * layers;
  float ringDist = abs(fract(phaseField) - 0.5);
  float fw = max(fwidth(phaseField), 0.002);
  float lineMask = smoothstep(0.08 + fw, 0.005, ringDist);
  float outerEnv = smoothstep(0.0, 0.12, field) * (1.0 - smoothstep(1.1, 1.45, field));
  return lineMask * outerEnv;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float spin = loop8 * TAU * max(floor(uSpeed + 0.5), 1.0) * 0.5 + TIME * 0.08 * uSpeed;

  vec2 p = uv / max(uScale * (1.0 + 0.12 * lowB), 0.25);
  float r = length(p);
  float theta = atan(p.y, p.x) + spin;

  float foldCount = floor(clamp(uLobes, 3.0, 16.0) + 0.5);
  float sector = TAU / foldCount;
  float thetaFold = abs(mod(theta, sector) - 0.5 * sector);

  float morphOsc = clamp(uMorph + 0.28 * sin(loop8 * TAU) + 0.35 * midB, 0.0, 1.0);
  float n1 = mix(0.65, 2.2, morphOsc);
  float n2 = mix(1.4, 0.55, morphOsc);
  float n3 = mix(1.4, 2.8, morphOsc);
  float layers = clamp(uLayers, 1.0, 10.0);

  float chOffset = 0.009 * (1.0 + 1.4 * highB);
  float cR = evalSuperRing(r - chOffset, thetaFold, foldCount, n1, n2, n3, layers);
  float cG = evalSuperRing(r, thetaFold, foldCount, n1, n2, n3, layers);
  float cB = evalSuperRing(r + chOffset, thetaFold, foldCount, n1, n2, n3, layers);

  float sfRef = superformulaR(thetaFold, foldCount, n1, n2, n3) * 0.42;
  float radialGlow = exp(-abs(r - (0.35 + sfRef)) * (16.0 - 5.0 * lowB)) * uGlow * 0.65;

  vec3 gradTone = iceVioletPalette(r * 0.85 + thetaFold / sector * 0.4 + loop8);
  vec3 col = vec3(cR, cG, cB) * gradTone * (1.25 + 0.85 * highB);
  col += gradTone * radialGlow;

  float centerSafe = smoothstep(0.35, 0.43, r);
  col *= centerSafe;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
