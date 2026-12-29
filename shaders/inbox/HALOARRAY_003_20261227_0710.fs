/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical stack of motorized LED kinetic halo rings with DMX pixel-chase segmentation and multi-layer core-halo bloom on pitch-black background.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 64.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": -4.0, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float dmxPixelChase(float normCoord, float segCount, float chasePhase, float seed) {
  float x = fract(normCoord + chasePhase);
  float cellId = floor(x * segCount);
  float cellUv = fract(x * segCount);
  float cellGap = smoothstep(0.06, 0.18, cellUv) * (1.0 - smoothstep(0.82, 0.94, cellUv));
  float rnd = hash11(cellId + seed * 17.31);
  float pulse = pow(0.5 + 0.5 * cos((cellId / max(segCount, 1.0)) * TAU - chasePhase * TAU), 3.0);
  return cellGap * (0.35 + 0.65 * pulse * (0.55 + 0.45 * rnd));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / uScale;

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  float chaseT = TIME * uChaseSpeed * 0.25;

  const int NUM_RINGS = 7;
  vec3 col = vec3(0.0);

  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i) / float(NUM_RINGS - 1);
    float idxOff = fi - 0.5;

    float yPos = idxOff * 0.64 + 0.04 * sin(tLoop + fi * 4.2);
    float tilt = uTiltAmp * sin(tLoop + fi * 3.14159 + midEnv * 0.6);
    float yaw = 0.22 * cos(tLoop * 0.5 + fi * 2.1);

    vec2 q = p - vec2(0.0, yPos);
    float cy = cos(yaw);
    float sy = sin(yaw);
    q = mat2(cy, -sy, sy, cy) * q;

    float radX = 0.44 - 0.08 * abs(idxOff) + 0.05 * lowEnv;
    float radY = max(0.045, radX * abs(sin(tilt * 1.35 + 0.38)));

    vec2 eNorm = q / vec2(radX, radY);
    float eLen = length(eNorm);
    float approxDist = abs(eLen - 1.0) / max(length(vec2(eNorm.x / radX, eNorm.y / radY)), 1e-4);

    float fw = max(fwidth(approxDist), 0.0018);
    float core = smoothstep(fw * 2.1, 0.0, approxDist);
    float bloomInner = 0.45 * exp(-approxDist * 42.0);
    float bloomOuter = 0.22 * exp(-approxDist * 16.0);

    float ringAngle = atan(eNorm.y, eNorm.x) / TAU + 0.5;
    float dmxGate = dmxPixelChase(ringAngle, floor(uSegCount), chaseT * (mod(float(i), 2.0) < 0.5 ? 1.0 : -1.0), float(i) + 1.0);
    float depthFade = mix(0.55, 1.0, 0.5 + 0.5 * eNorm.y);
    float kickBoost = 1.0 + lowEnv * (1.2 - abs(idxOff) * 1.4);

    vec3 ringPal = mix(vec3(0.06, 0.36, 0.95), vec3(0.16, 0.92, 1.0), 0.5 + 0.5 * sin(fi * 3.5 + tLoop));
    vec3 coreCol = mix(ringPal, vec3(0.95, 0.98, 1.0), core * (0.75 + 0.25 * highEnv));

    col += (coreCol * core + ringPal * (bloomInner + bloomOuter)) * dmxGate * depthFade * kickBoost;
  }

  col *= (0.45 + 0.65 * uGlow);
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
