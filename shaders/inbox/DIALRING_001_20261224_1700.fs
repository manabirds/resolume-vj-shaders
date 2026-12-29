/*{
  "DESCRIPTION": "DIALRING_001_20261224_1700 - Precision counter-rotating HUD instrument dial ring v3 with sweeping telemetry arcs, segmented ticks, and full-frame scale",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIALRING", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 96.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorPrimary", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [1.0, 0.56, 0.14, 1.0] },
    { "NAME": "uColorSecondary", "TYPE": "color", "DEFAULT": [0.68, 0.22, 1.0, 1.0] }
  ]
}*/

float ringBand(float r, float radius, float sharp) {
  return exp(-abs(r - radius) * sharp);
}

float arcMask(float ang, float startA, float span) {
  float d = mod(ang - startA + 6.2831853, 6.2831853);
  return 1.0 - smoothstep(span - 0.04, span + 0.04, d);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  // Architectural scale fitting full outer dial cleanly inside 16:9 height
  vec2 uv = 2.04 * (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float tickCount = max(floor(uTicks + 0.5), 24.0);

  vec3 col = vec3(0.0);

  // Outer precision bezel ring + subtle breathing ticks
  float outerA = ang + t * 0.28;
  float outerRing = ringBand(r, 0.88, 95.0) + ringBand(r, 0.88, 18.0) * 0.32;
  float outerTickPhase = abs(fract((outerA / 6.2831853 + 0.5) * tickCount) - 0.5);
  float outerTickLen = (0.045 + 0.025 * sin(outerA * 6.0 - t * 2.2));
  float outerTickBand = 1.0 - smoothstep(outerTickLen - 0.008, outerTickLen + 0.008, abs(r - 0.81));
  float outerTicks = exp(-outerTickPhase * 22.0) * outerTickBand;
  col += uColorPrimary.rgb * (outerRing * 0.72 + outerTicks * 1.15);

  // Middle counter-rotating segmented telemetry arcs
  float midA = ang - t * 0.72;
  float midArc1 = arcMask(midA, 0.0, 1.35) + arcMask(midA, 2.15, 1.05) + arcMask(midA, 4.10, 1.40);
  float midR = ringBand(r, 0.67, 46.0) + ringBand(r, 0.67, 12.0) * 0.38;
  col += mix(uColorAccent.rgb, vec3(1.0), 0.25) * midR * clamp(midArc1, 0.0, 1.0) * (1.05 + 0.45 * uAudioLow);

  // High-speed counter-sweeping laser chase arc
  float chaseA = ang + t * 1.65;
  float chase1 = arcMask(chaseA, 0.0, 0.65) + arcMask(chaseA, 3.1415926, 0.65);
  float chaseR = ringBand(r, 0.54, 72.0) + ringBand(r, 0.54, 15.0) * 0.45;
  col += mix(uColorPrimary.rgb, vec3(1.0), 0.48) * chaseR * clamp(chase1, 0.0, 1.0) * (1.1 + 0.6 * uAudioHigh);

  // Inner harmonic compass notches (12 major divisions, fast pulse)
  float innerA = ang - t * 0.45;
  float innerTickPhase = abs(fract((innerA / 6.2831853 + 0.5) * 12.0) - 0.5);
  float innerTickBand = 1.0 - smoothstep(0.06, 0.08, abs(r - 0.41));
  float innerTicks = exp(-innerTickPhase * 28.0) * innerTickBand;
  float innerRing = ringBand(r, 0.32, 85.0) + ringBand(r, 0.32, 16.0) * 0.35;
  col += uColorSecondary.rgb * (innerTicks * 1.25 + innerRing * 0.85);

  // Subtle horizontal/vertical crosshair reticle extending across the dial wings
  float crossH = exp(-abs(uv.y) * 110.0) * (smoothstep(0.32, 0.36, abs(uv.x)) * (1.0 - smoothstep(1.38, 1.55, abs(uv.x))));
  float crossV = exp(-abs(uv.x) * 110.0) * (smoothstep(0.32, 0.36, abs(uv.y)) * (1.0 - smoothstep(0.90, 0.96, abs(uv.y))));
  col += uColorPrimary.rgb * (crossH + crossV) * (0.48 + 0.35 * sin(r * 12.0 - t * 3.5));

  // Corner / wing accent arcs so 16:9 sides stay alive
  float wingArc = ringBand(r, 1.18, 65.0) * (arcMask(ang + t * 0.35, -0.55, 1.1) + arcMask(ang + t * 0.35, 2.59, 1.1));
  float wingGlow = ringBand(r, 1.18, 16.0) * 0.25 * (arcMask(ang + t * 0.35, -0.55, 1.1) + arcMask(ang + t * 0.35, 2.59, 1.1));
  col += mix(uColorSecondary.rgb, uColorPrimary.rgb, 0.5) * (wingArc * 0.72 + wingGlow);

  // Subtle inner energy iris (clean architectural center, no harsh black hole edge)
  float iris = ringBand(r, 0.22, 22.0) * (0.5 + 0.5 * uAudioLow);
  col += mix(uColorAccent.rgb, uColorPrimary.rgb, 0.5 + 0.5 * sin(t * 2.0)) * iris * 0.65;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
