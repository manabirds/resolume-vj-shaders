/*{
  "DESCRIPTION": "TUNNEL_WARP_001 - Full-bleed curved hyperspace wormhole tunnel v3.1 with FlowDir (toward/stop/away), Wobble, Wave, and CenterDrift controls",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFlowDir", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uWobble", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uWave", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterDrift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.10, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.72, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.32, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float animT = TIME * uSpeed;
  float flowT = animT * uFlowDir;

  // Center locked at (0,0) when uCenterDrift == 0.0
  vec2 center = vec2(sin(animT * 0.62) * 0.14, cos(animT * 0.47) * 0.10) * uCenterDrift;
  // Camera shake & banking roll gated by uWobble
  float roll = (sin(animT * 0.34) * 0.22 + sin(animT * 1.15) * 0.06) * uWobble;
  vec2 shake = vec2(sin(animT * 2.5), cos(animT * 1.95)) * 0.024 * uWobble * (0.6 + 0.4 * uAudioLow);
  vec2 p = rot2(roll) * (uv - center - shake);

  float r = max(length(p), 0.02);
  float depth = 0.85 / r;
  float ang = atan(p.y, p.x);

  // Optional harmonic wave warp (0.0 = clean spiral vortex)
  float waveAng = 0.32 * uWave * sin(depth * 0.65 + flowT * 1.8) * (0.7 + 0.3 * uAudioLow);

  // Spiraling plasma vortex ribbons (+flowT rushes toward viewer)
  float spiral = (ang / 6.2831853 + 0.5) * 6.0 + depth * 0.42 * uTwist + waveAng + flowT * 0.95;
  float dRibbon = abs(fract(spiral) - 0.5);
  float ribCore = exp(-dRibbon * 22.0);
  float ribHalo = exp(-dRibbon * 5.8) * 0.45;

  // High-speed starlight warp streaks racing in flow direction
  float laneScaled = (ang / 6.2831853 + 0.5) * 44.0 + sin(depth * 0.18 + flowT * 0.5) * 1.2 * uWave;
  float laneId = floor(laneScaled);
  float laneF = abs(fract(laneScaled) - 0.5);
  float rnd = hash11(laneId * 1.37 + 3.1);
  float streakPos = fract(depth * (0.45 + 0.65 * rnd) + flowT * (1.8 + 1.6 * rnd) + rnd * 5.0);
  float streak = exp(-laneF * 28.0) * exp(-pow((streakPos - 0.5) * 6.5, 2.0));

  float farFade = smoothstep(0.03, 0.18, r);
  float singularity = exp(-r * 7.2) * (0.95 + 0.6 * uAudioLow);

  float cMix = 0.5 + 0.5 * sin(depth * 0.55 + flowT * 1.8 + ang * 2.0);
  vec3 plasmaCol = mix(uColorA.rgb, uColorB.rgb, cMix);

  vec3 col = vec3(0.0);
  col += plasmaCol * (ribCore * 1.15 + ribHalo) * farFade * (0.72 + 0.38 * sin(depth * 2.2 + flowT * 5.0));
  col += mix(uColorC.rgb, vec3(1.0), 0.55) * streak * (1.25 + 0.65 * uAudioHigh) * farFade;
  col += mix(uColorA.rgb, vec3(1.0), 0.6) * singularity;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
