/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric HUD chronograph dial rings with N-fold kaleidoscopic sector folding surrounding a clean dark center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.65 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

float foldAngle(float theta, float folds) {
  float sec = TAU / max(folds, 1.0);
  return abs(mod(theta, sec) - 0.5 * sec);
}

float aaLine(float dist, float halfW) {
  float fw = max(fwidth(dist), 0.0012);
  return smoothstep(halfW + fw, max(0.0, halfW - fw), dist);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / uScale;

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float dir = (uDirection >= 0.0) ? 1.0 : -1.0;
  float tLoop = TIME * (TAU / 8.0) * uSpeed * dir;

  float r = length(p);
  float theta = atan(p.y, p.x);

  float gap = max(uCenterGap, 0.35);
  float ringSpan = 0.48;
  float ringStep = ringSpan / max(uRingCount, 1.0);
  float rRel = (r - gap) / max(ringStep, 0.01);
  float ringIdx = floor(rRel);
  float inBand = step(0.0, rRel) * (1.0 - step(uRingCount, ringIdx));
  float rLocal = fract(rRel) - 0.5;

  float parity = mod(ringIdx, 2.0) * 2.0 - 1.0;
  float ringSpin = tLoop * (1.0 + 0.35 * ringIdx) * parity + midEnv * 0.45 * parity;
  float folded = foldAngle(theta + ringSpin, 4.0 + 2.0 * mod(ringIdx, 3.0));

  float arcGate = smoothstep(0.14, 0.17, folded) * (1.0 - smoothstep(0.46 - 0.14 * lowEnv, 0.49 - 0.14 * lowEnv, folded));
  float arcLine = aaLine(abs(rLocal) * ringStep, 0.0045) * arcGate;
  float arcHalo = exp(-abs(rLocal) * ringStep * 52.0) * arcGate * (0.45 + 0.65 * lowEnv);

  float bracketMask = smoothstep(0.06, 0.03, abs(folded - 0.22));
  float bracketLine = aaLine(abs(abs(rLocal) - 0.24) * ringStep, 0.0032) * bracketMask;

  float tickAngle = foldAngle(theta - tLoop * 0.5, floor(uTickDensity));
  float tickMark = aaLine(tickAngle * r, 0.0018) * smoothstep(0.32, 0.26, abs(rLocal));
  float tickMajor = aaLine(foldAngle(theta - tLoop * 0.5, 12.0) * r, 0.003) * smoothstep(0.42, 0.35, abs(rLocal));

  float sweepPhase = cos(theta * 2.0 + tLoop * 2.0 * parity);
  float sweepAccent = pow(0.5 + 0.5 * sweepPhase, 4.0) * (0.35 + 0.85 * lowEnv + 0.55 * highEnv);

  vec3 cSapphire = vec3(0.05, 0.32, 0.92);
  vec3 cCyan     = vec3(0.14, 0.88, 1.00);
  vec3 cSilver   = vec3(0.90, 0.96, 1.00);

  vec3 ringTint = mix(cSapphire, cCyan, 0.5 + 0.5 * sin(ringIdx * 1.4 + tLoop));
  vec3 col = vec3(0.0);
  col += (arcLine * cSilver + arcHalo * ringTint) * (0.75 + sweepAccent);
  col += bracketLine * cCyan * (0.8 + 0.9 * highEnv);
  col += (tickMark * 0.48 + tickMajor * 0.95) * mix(cCyan, cSilver, highEnv) * (0.55 + 0.55 * highEnv);
  col *= inBand * (0.45 + 0.65 * uGlow);

  float safeMask = smoothstep(gap - 0.02, gap + 0.015, r);
  col *= safeMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
