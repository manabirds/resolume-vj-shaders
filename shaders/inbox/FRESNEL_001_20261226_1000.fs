/*{
  "DESCRIPTION": "FRESNEL_001 - Full-bleed optical Fresnel zone-plate lens v3 with concentric chromatic dispersion rings (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["FRESNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 28.0, "MIN": 12.0, "MAX": 52.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r2 = dot(uv, uv);
  float r = sqrt(r2);
  float shift = 0.06 * (1.0 + 0.8 * uAudioHigh);

  // Chromatic RGB Fresnel diffraction zone plate
  float zR = 0.5 + 0.5 * sin((r2 + shift * 0.12) * uRings - t * 3.6);
  float zG = 0.5 + 0.5 * sin(r2 * uRings - t * 3.6);
  float zB = 0.5 + 0.5 * sin((r2 - shift * 0.12) * uRings - t * 3.6);

  float sharpR = pow(zR, 4.0);
  float sharpG = pow(zG, 4.0);
  float sharpB = pow(zB, 4.0);

  // Subtle dual secondary off-axis lens interference
  vec2 off = vec2(sin(t * 0.42) * 0.32, cos(t * 0.34) * 0.22);
  float r2b = dot(uv - off, uv - off);
  float secondary = pow(0.5 + 0.5 * sin(r2b * uRings * 0.75 + t * 2.8), 5.0) * 0.55;

  vec3 fresCol = uColorA.rgb * vec3(sharpR * 0.35, sharpG, sharpB * 1.15)
               + uColorB.rgb * vec3(sharpR * 1.15, sharpG * 0.25, sharpB * 0.65);
  fresCol += mix(uColorGold.rgb, vec3(1.0), 0.45) * (secondary + exp(-r * 6.0) * (0.75 + 0.45 * uAudioLow));

  fresCol *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-fresCol * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
