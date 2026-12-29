/*{
  "DESCRIPTION": "DECOLINE_002 - Full-bleed Art-Deco sunburst fan rays & stepped diamond filigree v3 in champagne gold and emerald cyan",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DECOLINE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRays", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 40.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.30, 1.0] },
    { "NAME": "uColorEmerald", "TYPE": "color", "DEFAULT": [0.06, 0.92, 0.72, 1.0] },
    { "NAME": "uColorTrim", "TYPE": "color", "DEFAULT": [0.68, 0.24, 1.0, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float rayCount = max(floor(uRays + 0.5), 12.0);

  // Rotating Art-Deco sunburst rays radiating full-bleed
  float rayCoord = (ang / 6.2831853 + 0.5) * rayCount + t * 0.22;
  float rayF = abs(fract(rayCoord) - 0.5);
  float rayLine = exp(-rayF * 28.0);
  float rayHalo = exp(-rayF * 7.5) * 0.32;

  // Stepped concentric Art-Deco diamond frames (L1 diamond norm)
  float dDia = abs(uv.x) + abs(uv.y);
  float stepDia = abs(fract(dDia * 4.5 - t * 0.55) - 0.5);
  float diaLine = exp(-stepDia * 38.0);
  float diaHalo = exp(-stepDia * 10.0) * 0.35;

  // Traveling golden fan shimmer
  float shimmer = 0.45 + 0.55 * sin(ang * 4.0 - t * 2.1 + r * 6.0);
  float crossGlow = (exp(-abs(uv.x) * 65.0) + exp(-abs(uv.y) * 65.0)) * (0.45 + 0.45 * sin(r * 10.0 - t * 3.0));

  vec3 col = vec3(0.0);
  col += uColorGold.rgb * (rayLine * 0.92 + rayHalo) * shimmer;
  col += mix(uColorEmerald.rgb, uColorGold.rgb, 0.35 + 0.65 * sin(dDia * 3.0 - t)) * (diaLine * 1.15 + diaHalo);
  col += mix(uColorTrim.rgb, vec3(1.0), 0.35) * crossGlow * (0.85 + 0.5 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * exp(-r * 10.5) * (0.65 + 0.45 * uAudioLow);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
