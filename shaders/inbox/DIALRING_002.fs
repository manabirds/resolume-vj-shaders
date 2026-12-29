/*{
  "DESCRIPTION": "DIALRING_002 - Dual-wing synchronized tactical radar scopes v3 framing center stage in emerald cyan and amber",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIALRING", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.96, 0.68, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.60, 0.16, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.16, 0.62, 1.0, 1.0] }
  ]
}*/

vec3 renderScope(vec2 p, float t, float dir, vec3 cA, vec3 cB, vec3 cC, float aL, float aH) {
  float r = length(p);
  float ang = atan(p.y, p.x);

  float rings = exp(-abs(r - 0.38) * 68.0) + exp(-abs(r - 0.27) * 72.0) * 0.72 + exp(-abs(r - 0.15) * 68.0) * 0.65;
  float halo = exp(-abs(r - 0.38) * 14.0) * 0.28;

  // Rotating azimuth tick ring
  float tickA = ang + t * 0.35 * dir;
  float tick = exp(-abs(fract((tickA / 6.2831853 + 0.5) * 24.0) - 0.5) * 26.0)
             * (1.0 - smoothstep(0.025, 0.038, abs(r - 0.33)));

  // Radar sweep beam wedge
  float sw = mod(ang - t * 1.65 * dir + 6.2831853, 6.2831853);
  float beam = exp(-sw * 3.8) * (1.0 - smoothstep(0.35, 0.40, r));
  float blip = exp(-abs(r - 0.22) * 32.0) * exp(-sw * 5.0) * (0.9 + 0.6 * aH);

  // Outer counter-spinning warning arc
  float arcD = mod(ang + t * 0.95 * dir + 6.2831853, 6.2831853);
  float arc = (1.0 - smoothstep(0.8, 0.92, arcD)) * exp(-abs(r - 0.44) * 52.0);

  vec3 col = cA * (rings * 0.85 + halo + tick * 1.15 + beam * 0.55);
  col += mix(cB, vec3(1.0), 0.35) * (arc * 1.25 + blip * 1.2) * (0.85 + 0.45 * aL);
  col += cC * exp(-r * 14.0) * 0.65;
  return col;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Symmetrical twin radar scopes flanking the center stage
  vec3 col = renderScope(uv - vec2(-0.56, 0.0), t, 1.0, uColorA.rgb, uColorB.rgb, uColorC.rgb, uAudioLow, uAudioHigh)
           + renderScope(uv - vec2( 0.56, 0.0), t, -1.0, uColorA.rgb, uColorB.rgb, uColorC.rgb, uAudioLow, uAudioHigh);

  // Connecting horizontal telemetry bridge lines
  float bridge = (exp(-abs(abs(uv.y) - 0.08) * 110.0) + exp(-abs(abs(uv.y) - 0.24) * 110.0) * 0.5)
               * (1.0 - smoothstep(0.45, 0.58, abs(uv.x)));
  col += uColorC.rgb * bridge * (0.35 + 0.35 * sin(uv.x * 16.0 - t * 4.5));

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
