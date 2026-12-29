/*{
  "DESCRIPTION": "TUNNEL_TRI_001 - Full-bleed triangular laser portal tunnel v3.1 with FlowDir (toward/stop/away), Wobble, Wave, and CenterDrift controls",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFlowDir", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uWobble", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uWave", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterDrift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.68, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

float sdTriNorm(vec2 p) {
  float a = dot(p, vec2(0.0, -1.0));
  float b = dot(p, vec2(0.8660254, 0.5));
  float c = dot(p, vec2(-0.8660254, 0.5));
  return max(a, max(b, c));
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
  vec2 drift = vec2(sin(animT * 0.42), cos(animT * 0.35)) * 0.13 * uCenterDrift;
  // Spin/sway wobble gated by uWobble (0.0 = rock-steady upright portal)
  float roll = (sin(animT * 0.32) * 0.38 + sin(animT * 1.18) * 0.07) * uWobble;
  vec2 shake = vec2(sin(animT * 2.4), cos(animT * 1.85)) * 0.024 * uWobble * (0.6 + 0.4 * uAudioLow);
  vec2 p = rot2(roll) * (uv - drift - shake);

  float triR = max(sdTriNorm(p), 0.025);
  float depth = 1.0 / triR;
  float ang = atan(p.y, p.x);

  // Optional twisting portal wave (0.0 = crisp straight triangular ribs)
  float waveTwist = 0.30 * uWave * sin(depth * 0.55 + flowT * 1.8);
  ang += waveTwist;
  float waveRipple = 0.16 * uWave * sin(ang * 3.0 + depth * 0.8 + flowT * 2.1) * (0.7 + 0.3 * uAudioLow);

  // +flowT rushes ribs toward the viewer
  float ribCoord = (depth + waveRipple) * (uRibs * 0.45) + flowT * 2.5;
  float ribIdx = floor(ribCoord);
  float dRib = abs(fract(ribCoord) - 0.5);
  float ribCore = exp(-dRib * 34.0);
  float ribHalo = exp(-dRib * 8.5) * 0.46;

  // 3 blazing corner laser rails
  float rail = exp(-abs(fract((ang / 6.2831853 + 0.5) * 3.0) - 0.5) * 34.0);
  float chase = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(ribIdx * 0.85 + flowT * 4.4), 3.5);
  float farMask = smoothstep(0.04, 0.22, triR);
  float coreGlow = exp(-length(p) * 6.5) * (0.95 + 0.55 * uAudioLow);

  vec3 wallCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(ribIdx * 0.45 + flowT * 0.9));
  vec3 col = wallCol * (ribCore * 1.25 + ribHalo) * chase * farMask;
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * (rail * 0.72 * farMask + coreGlow) * (0.85 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
