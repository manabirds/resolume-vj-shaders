/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-sharp geometric diamond wireframe frames with bilateral architectural arches, vertical edge-sweep pulses, star corner flares, and clean center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.6, "MAX": 2.0 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

float aaWire(float d, float widthScale) {
  float fw = max(fwidth(d), 0.0015);
  return smoothstep(fw * widthScale, 0.0, d);
}

float starFlare(vec2 p, vec2 center, float size) {
  vec2 q = p - center;
  float r = length(q);
  float crossRay = exp(-abs(q.x) * 65.0) * exp(-abs(q.y) * 9.0)
                 + exp(-abs(q.y) * 65.0) * exp(-abs(q.x) * 9.0);
  float core = exp(-r * 28.0);
  return (crossRay * 0.75 + core) * size;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / uScale;
  vec2 pMir = vec2(abs(p.x), p.y);

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float dir = (uDirection >= 0.0) ? 1.0 : -1.0;
  float scroll = TIME * uSpeed * 0.45 * dir;
  float tLoop = TIME * (TAU / 8.0) * uSpeed;

  float l1 = abs(p.x) + abs(p.y) * uAspectSkew;
  float wavePos = fract(l1 * 4.5 - scroll);
  float dRing = abs(wavePos - 0.5) / 4.5;
  float diamondLine = aaWire(dRing, 2.0);
  float diamondGlow = 0.30 * exp(-dRing * 48.0);

  float dDiag = abs(abs(p.x) - abs(p.y) * uAspectSkew);
  float diagLine = aaWire(dDiag, 1.7) * smoothstep(0.32, 0.52, l1);

  const int ARCH_STEPS = 5;
  float archAccum = 0.0;
  for (int i = 0; i < ARCH_STEPS; i++) {
    float fi = float(i) / float(ARCH_STEPS - 1);
    float archR = 0.48 + fi * 0.14;
    float dArch = abs(max(pMir.x * 0.92 + abs(pMir.y) * 0.38, pMir.x) - archR);
    float vertPulse = pow(0.5 + 0.5 * cos(pMir.y * 8.0 - tLoop * 2.0 * dir + fi * 1.4), 3.0);
    archAccum += aaWire(dArch, 1.8) * (0.45 + 0.75 * vertPulse);
  }

  float flareR = 0.42 + 0.06 * sin(tLoop) + 0.06 * lowEnv;
  float flareAmp = uFlareGain * (0.45 + 1.15 * lowEnv + 0.5 * highEnv);
  float flares = starFlare(pMir, vec2(flareR, 0.0), flareAmp)
               + starFlare(vec2(p.x, abs(p.y)), vec2(0.0, flareR / max(uAspectSkew, 0.4)), flareAmp);

  vec3 cCyan    = vec3(0.12, 0.88, 1.00);
  vec3 cMagenta = vec3(0.84, 0.18, 0.96);
  vec3 cIce     = vec3(0.94, 0.98, 1.00);

  vec3 ringTint = mix(cCyan, cMagenta, 0.5 + 0.5 * sin(l1 * 6.0 - tLoop + midEnv * 2.0));
  vec3 col = cIce * diamondLine + ringTint * diamondGlow;
  col += mix(cCyan, cIce, highEnv) * diagLine * (0.5 + 0.6 * highEnv);
  col += mix(cMagenta, cCyan, 0.5) * archAccum * (0.55 + 0.5 * midEnv);
  col += mix(cIce, cMagenta, 0.25) * flares;

  float gap = max(uCenterGap, 0.35);
  float safeZone = smoothstep(gap - 0.03, gap + 0.08, length(uv));
  col *= safeZone * (0.42 + 0.65 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
