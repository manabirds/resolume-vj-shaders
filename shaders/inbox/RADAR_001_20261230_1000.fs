/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A crisp polar radar beam rotates steadily across sparse concentric range rings, igniting transient target blips that fade along logarithmic phosphor arcs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float twoPi = 6.2831853;
  float loopT = mod(TIME * uSpeed, 8.0) * (twoPi / 8.0);
  float audioBoost = shapeAudio(uAudioHigh) * 1.5;

  vec3 col = vec3(0.0);
  if (r > 0.48) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float ringGrid = abs(fract(r * uRings + 0.5) - 0.5);
  float ringLines = smoothstep(0.04, 0.0, ringGrid / uRings);
  float crosshair = min(abs(uv.x), abs(uv.y));
  float crossLines = smoothstep(0.0025, 0.0, crosshair);
  float reticle = ringLines * 0.35 + crossLines * 0.5;

  float sweepAng = mod(twoPi - mod(theta - loopT, twoPi), twoPi);
  float beam = smoothstep(0.03, 0.0, sweepAng);
  float phosphorWake = exp(-uSweepFade * sweepAng) * smoothstep(0.48, 0.45, r);

  vec3 cyan = vec3(0.08, 0.9, 0.95);
  vec3 beamCol = cyan * (beam * 2.2 + phosphorWake * 0.9);

  float blips = 0.0;
  for (int i = 0; i < 8; i++) {
    if (float(i) >= uBlipCount) continue;
    float fi = float(i) + 1.0;
    float bDist = 0.12 + 0.32 * hash11(fi * 17.13);
    float bAng = hash11(fi * 43.71) * twoPi;
    vec2 bPos = vec2(cos(bAng), sin(bAng)) * bDist;
    float d = length(uv - bPos);
    float deltaAng = mod(twoPi - mod(bAng - loopT, twoPi), twoPi);
    float flash = exp(-deltaAng * 3.5) * (1.0 + audioBoost * 2.0);
    blips += smoothstep(0.015, 0.0, d) * flash * 2.5;
    blips += exp(-d * 60.0) * flash * 0.7;
  }

  col = reticle * vec3(0.04, 0.4, 0.5) + beamCol + vec3(0.9, 1.0, 1.0) * blips;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
