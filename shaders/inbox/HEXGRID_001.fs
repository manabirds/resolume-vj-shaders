/*{
  "DESCRIPTION": "HEXGRID_001 - Full-bleed cybernetic honeycomb hexgrid v3 with racing DMX wave pulses and glowing beveled rims (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HEXGRID", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.2, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

float hexDist(vec2 p) {
  p = abs(p);
  float c = dot(p, normalize(vec2(1.0, 1.7320508)));
  return max(c, p.x);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.25, t * 0.14);
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
  vec2 id = p - gv;

  float d = 0.5 - hexDist(gv);
  float rim = exp(-d * 34.0);
  float halo = exp(-d * 8.2) * 0.42;

  float distC = length(id / uScale);
  float wave = 0.5 + 0.5 * sin(distC * 9.5 - t * 3.8);
  float waveDiag = 0.5 + 0.5 * sin((id.x * 0.5 + id.y * 0.35) - t * 2.4);
  float cellPulse = pow(max(0.0, wave * 0.7 + waveDiag * 0.3), 2.4) * (0.65 + 0.65 * uAudioLow);
  float cellFill = smoothstep(0.06, 0.22, d) * cellPulse * 0.42;

  vec3 hexCol = mix(uColorA.rgb, uColorB.rgb, smoothstep(0.15, 0.85, waveDiag));
  vec3 col = hexCol * (rim * (0.55 + 0.95 * cellPulse) + halo + cellFill);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * rim * pow(max(0.0, wave), 6.0) * (0.7 + 0.7 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
