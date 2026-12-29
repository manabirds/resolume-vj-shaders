/*{
  "DESCRIPTION": "CYMATICS_001_20261227_0710 - Full-bleed continuous Chladni acoustic standing-wave cymatics v3 with smooth mode morphing and golden nodal shimmer",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYMATICS", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.82, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 4.2, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 7.4, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.74, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

float chladni(vec2 p, float n, float m, float ph) {
  float a = sin(n * p.x + ph) * sin(m * p.y - ph * 0.6);
  float b = sin(m * p.x - ph * 0.4) * sin(n * p.y + ph * 0.8);
  return a - b;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Continuous smooth mode morphing (NO floor() stepping on audio uniforms)
  float ang = t * 0.16;
  vec2 p = mat2(cos(ang), -sin(ang), sin(ang), cos(ang)) * (uv * 3.1415926);

  float nLive = uModeN + 0.65 * sin(t * 0.55) + 0.45 * uAudioLow;
  float mLive = uModeM + 0.85 * cos(t * 0.42) + 0.55 * uAudioHigh;

  float field1 = chladni(p, nLive, mLive, t * 0.75);
  float field2 = chladni(p * 1.38, mLive * 0.72, nLive * 1.25, -t * 0.58);

  float d1 = abs(field1);
  float d2 = abs(field2);

  // Crisp glowing nodal sand-lines + shimmering harmonic halo
  float core1 = exp(-d1 * 28.0);
  float halo1 = exp(-d1 * 6.5) * 0.46;
  float core2 = exp(-d2 * 34.0) * 0.72;
  float halo2 = exp(-d2 * 8.0) * 0.25;

  // Bright gold acoustic antinode resonance at wave intersections
  float nodeSpark = exp(-(d1 + d2) * 18.0) * (0.85 + 0.85 * uAudioHigh);

  float r = length(uv);
  float sweep = 0.45 + 0.55 * sin(r * 7.5 - t * 2.4);
  float colMix = 0.5 + 0.5 * sin(field1 * 2.2 + r * 3.0 - t * 0.9);
  vec3 cBase = mix(uColorA.rgb, uColorB.rgb, colMix);

  vec3 col = cBase * (core1 * 1.22 + halo1) * (0.65 + 0.55 * sweep);
  col += mix(uColorB.rgb, uColorA.rgb, 0.35 + 0.65 * cos(r * 4.5 + t)) * (core2 + halo2);
  col += mix(uColorGold.rgb, vec3(1.0), 0.42) * nodeSpark * 1.30;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.26);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
