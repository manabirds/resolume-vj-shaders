/*{
  "DESCRIPTION": "TUNNEL_HEX_001 - Full-bleed infinite hexagonal laser tunnel v3.1 with FlowDir (toward/stop/away), Wobble, Wave, and CenterDrift controls",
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
    { "NAME": "uRollAmt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.28, 1.0] }
  ]
}*/

float sdHexDist(vec2 p) {
  p = abs(p);
  float c = dot(p, normalize(vec2(1.0, 1.7320508)));
  return max(c, p.x);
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
  vec2 drift = vec2(sin(animT * 0.52), cos(animT * 0.38)) * 0.14 * uCenterDrift;
  // Camera shake & banking roll gated by uWobble
  float roll = (sin(animT * 0.31) * uRollAmt + sin(animT * 1.15) * 0.08) * uWobble;
  vec2 shake = vec2(sin(animT * 2.3), cos(animT * 1.9)) * 0.025 * uWobble * (0.6 + 0.4 * uAudioLow);
  vec2 p = rot2(roll) * (uv - drift - shake);

  float hexR = max(sdHexDist(p), 0.025);
  float depth = 1.0 / hexR;
  float ang = atan(p.y, p.x);

  // Optional tunnel twist & harmonic wall wave (0.0 = razor-straight geometry)
  float waveTwist = 0.28 * uWave * sin(depth * 0.45 + flowT * 1.6);
  ang += waveTwist;
  float waveRipple = 0.16 * uWave * sin(ang * 6.0 + depth * 0.9 + flowT * 2.2) * (0.7 + 0.3 * uAudioLow);

  // +flowT rushes ribs toward the viewer (uFlowDir = +1), away (-1), or stops (0)
  float ribCoord = (depth + waveRipple) * (uRibs * 0.42) + flowT * 2.6;
  float ribIdx = floor(ribCoord);
  float dRib = abs(fract(ribCoord) - 0.5);
  float ribCore = exp(-dRib * 34.0);
  float ribHalo = exp(-dRib * 8.5) * 0.46;

  // 6 corner longitudinal laser rails running into infinity
  float railPhase = abs(fract((ang / 6.2831853 + 0.5) * 6.0) - 0.5);
  float railCore = exp(-railPhase * 32.0);
  float railHalo = exp(-railPhase * 9.0) * 0.30;

  // DMX chase strobe racing in the same direction as flow
  float chase = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(ribIdx * 0.72 + flowT * 4.2), 3.5);
  float cornerSpark = pow(max(0.0, sin(depth * 2.5 + flowT * 6.0)), 6.0) * railCore;

  // Distance fog fade ONLY near the very vanishing singularity (keeps outer 16:9 walls blazing bright)
  float farMask = smoothstep(0.04, 0.22, hexR);
  float horizonCore = exp(-length(p) * 6.8) * (0.85 + 0.55 * uAudioLow);

  float cMix = 0.5 + 0.5 * sin(ribIdx * 0.38 + flowT * 0.9);
  vec3 wallCol = mix(uColorA.rgb, uColorB.rgb, cMix);

  vec3 col = vec3(0.0);
  col += wallCol * (ribCore * 1.25 + ribHalo) * chase * farMask;
  col += mix(uColorA.rgb, uColorB.rgb, 0.4) * (railCore * 0.78 + railHalo) * farMask;
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * (cornerSpark * 1.15 * farMask + horizonCore * 1.05) * (0.8 + 0.5 * uAudioHigh);

  // Deep atmospheric violet tint in far tunnel corridor
  col += mix(uColorB.rgb, uColorA.rgb, 0.5) * (1.0 - farMask) * 0.28;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
