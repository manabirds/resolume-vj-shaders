/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tactical Polar Radar Sweep with Dynamic Target Blips",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.85, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  if (theta < 0.0) theta += TWO_PI;

  float rot = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float audioPulse = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5) * 1.8;

  vec3 col = vec3(0.0);
  if (r < 0.48) {
    // Concentric range rings
    float ringPattern = abs(fract(r * uRings) - 0.5);
    float ringLines = smoothstep(0.05, 0.0, ringPattern) * 0.25;
    float outerRim = smoothstep(0.01, 0.0, abs(r - 0.47));

    // Crosshair lines
    float crosshairs = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y))) * 0.35;
    crosshairs *= step(r, 0.47);

    // Radar sweep beam & afterglow wake
    float dTheta = mod(rot - theta + TWO_PI, TWO_PI);
    float sweepWake = exp(-uSweepFade * dTheta) * step(r, 0.47);
    float sweepBeam = smoothstep(0.05, 0.0, dTheta) * step(r, 0.47);

    vec3 baseColor = primaryColor.rgb;
    col += baseColor * (ringLines + outerRim + crosshairs) * 0.7;
    col += baseColor * sweepWake * 0.85 + vec3(1.0) * sweepBeam * 1.3;

    // Target blips
    for (int i = 0; i < 8; i++) {
      if (float(i) >= uBlipCount) break;
      float fi = float(i) + 1.0;
      float bR = 0.08 + 0.36 * hash11(fi * 23.4);
      float bTheta = hash11(fi * 71.9) * TWO_PI;
      vec2 bPos = vec2(cos(bTheta), sin(bTheta)) * bR;

      float bDiff = mod(rot - bTheta + TWO_PI, TWO_PI);
      float blipFlash = exp(-bDiff * 6.0) * (1.0 + audioPulse);
      float dBlip = length(uv - bPos);
      float blipCore = smoothstep(0.015, 0.0, dBlip);
      float blipHalo = 0.001 / (dBlip + 0.003);

      col += mix(baseColor, vec3(1.0), 0.7) * (blipCore + blipHalo) * blipFlash;
    }
  }

  // Black-floor clipping
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
