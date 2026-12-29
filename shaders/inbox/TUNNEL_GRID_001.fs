/*{
  "DESCRIPTION": "TUNNEL_GRID_001 - Full-bleed cyber wireframe perspective square/diamond trance tunnel v3.1 with FlowDir (toward/stop/away), Wobble, Wave, and CenterDrift controls",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFlowDir", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uWobble", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uWave", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterDrift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorFloor", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorGate", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.78, 1.0] },
    { "NAME": "uColorCore", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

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
  vec2 drift = vec2(sin(animT * 0.45) * 0.12, cos(animT * 0.36) * 0.08) * uCenterDrift;
  // Camera sway & roll gated by uWobble
  float roll = (sin(animT * 0.28) * 0.18 + sin(animT * 1.05) * 0.05) * uWobble;
  vec2 shake = vec2(sin(animT * 2.1), cos(animT * 1.7)) * 0.022 * uWobble * (0.6 + 0.4 * uAudioLow);
  vec2 p = rot2(roll) * (uv - drift - shake);

  // Square/box tunnel metric (L-infinity norm) for crisp architectural corridors
  float boxR = max(max(abs(p.x) * 0.82, abs(p.y)), 0.025);
  float z = 1.0 / boxR;

  // Optional sinusoidal corridor wave (0.0 = straight wireframe grid)
  float wallWave = 0.22 * uWave * sin(z * 0.75 + flowT * 1.8) * (0.7 + 0.3 * uAudioLow);

  // Planar wall/floor UV coordinate (+flowT rushes toward viewer)
  vec2 wallUV = vec2(p.x / max(abs(p.y), 0.025) + wallWave, z * 0.55 + flowT * 2.2);
  if (abs(p.x) * 0.82 > abs(p.y)) {
    wallUV = vec2(p.y / max(abs(p.x) * 0.82, 0.025) + wallWave, z * 0.55 + flowT * 2.2);
  }

  float gX = abs(fract(wallUV.x * uGridScale) - 0.5);
  float gZ = abs(fract(wallUV.y * (uGridScale * 0.65)) - 0.5);

  float lineX = exp(-gX * 32.0);
  float lineZ = exp(-gZ * 30.0);
  float haloZ = exp(-gZ * 8.0) * 0.38;

  // Pulsing neon gate frames rushing in flow direction
  float gateCoord = (z + wallWave * 0.9) * 0.9 + flowT * 2.6;
  float gateIdx = floor(gateCoord);
  float dGate = abs(fract(gateCoord) - 0.5);
  float gateOn = pow(0.5 + 0.5 * sin(gateIdx * 1.1 + flowT * 4.0), 3.0);
  float gate = (exp(-dGate * 42.0) * 1.25 + exp(-dGate * 10.0) * 0.42) * (0.35 + 0.65 * gateOn);

  float farFade = smoothstep(0.03, 0.16, boxR);
  float core = exp(-length(p) * 6.5) * (0.95 + 0.55 * uAudioLow);

  vec3 col = vec3(0.0);
  col += uColorFloor.rgb * (lineX * 0.78 + lineZ * 0.95 + haloZ) * farFade;
  col += uColorGate.rgb * gate * farFade * (0.85 + 0.45 * uAudioHigh);
  col += mix(uColorCore.rgb, vec3(1.0), 0.55) * core;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
