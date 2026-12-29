/*{
  "DESCRIPTION": "TUNNEL_TRI_001 - Full-bleed spinning triangular laser portal tunnel v3 with counter-twisting rings and DMX strobe chase",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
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
  float k = 1.7320508;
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
  float t = TIME * uSpeed;

  vec2 p = rot2(t * 0.24) * (uv - vec2(sin(t * 0.42), cos(t * 0.35)) * 0.06);
  float triR = max(sdTriNorm(p), 0.025);
  float depth = 1.0 / triR;

  // Alternating counter-rotating triangular ribs
  float ribCoord = depth * (uRibs * 0.45) - t * 2.5;
  float ribIdx = floor(ribCoord);
  float dRib = abs(fract(ribCoord) - 0.5);
  float ribCore = exp(-dRib * 34.0);
  float ribHalo = exp(-dRib * 8.5) * 0.46;

  // 3 blazing corner laser rails
  float ang = atan(p.y, p.x);
  float rail = exp(-abs(fract((ang / 6.2831853 + 0.5) * 3.0) - 0.5) * 34.0);
  float chase = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(ribIdx * 0.85 - t * 4.4), 3.5);
  float farMask = smoothstep(0.04, 0.22, triR);
  float coreGlow = exp(-length(p) * 6.5) * (0.95 + 0.55 * uAudioLow);

  vec3 wallCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(ribIdx * 0.45 - t * 0.9));
  vec3 col = wallCol * (ribCore * 1.25 + ribHalo) * chase * farMask;
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * (rail * 0.72 * farMask + coreGlow) * (0.85 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
