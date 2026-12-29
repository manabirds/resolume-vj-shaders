/*{
  "DESCRIPTION": "APOLLONIAN_002 - Full-bleed golden-crimson mosaic Apollonian circle-packing v3 with clean 4-iteration crisp filigree and zero whiteout",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["APOLLONIAN", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.42, "MIN": 0.7, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.76, 0.24, 1.0] },
    { "NAME": "uColorCrimson", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.48, 1.0] },
    { "NAME": "uColorSapphire", "TYPE": "color", "DEFAULT": [0.12, 0.56, 1.0, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Gentle swaying pan + slow rotation (no infinite zoom!)
  vec2 p = rot2(-t * 0.18) * (uv * uZoom + vec2(sin(t * 0.38), cos(t * 0.29)) * 0.18);

  float scale = 1.0;
  float minD = 1e5;
  float hueIdx = 0.0;
  float kBase = 1.16 + 0.08 * cos(t * 0.55) + 0.04 * uAudioLow;

  // Clean 4 iterations keeps every circle razor-sharp with rich dark contrast
  for (int i = 0; i < 4; i++) {
    p = -1.0 + 2.0 * fract(0.5 * p + 0.5);
    float r2 = dot(p, p);
    float k = kBase / max(r2, 0.12);
    p *= k;
    scale *= k;

    float dCirc = abs(sqrt(r2) - 0.76) / max(scale, 1.0);
    if (dCirc < minD) {
      minD = dCirc;
      hueIdx = float(i) * 0.65 + r2 * 0.22;
    }
  }

  float core = exp(-minD * 220.0);
  float halo = exp(-minD * 44.0) * 0.44;
  float sweep = 0.42 + 0.58 * sin(length(uv) * 7.0 - t * 2.0 + atan(uv.y, uv.x));

  float cMix = 0.5 + 0.5 * sin(hueIdx * 2.4 - t * 0.85);
  vec3 col = mix(uColorCrimson.rgb, uColorGold.rgb, cMix) * (core * 1.28 + halo) * sweep;
  col += uColorSapphire.rgb * exp(-minD * 18.0) * 0.24 * (0.65 + 0.35 * cos(hueIdx * 3.0 + t));
  col += mix(uColorGold.rgb, vec3(1.0), 0.42) * core * pow(max(0.0, sin(hueIdx * 5.0 - t * 3.2)), 6.0) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.28 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.24);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
