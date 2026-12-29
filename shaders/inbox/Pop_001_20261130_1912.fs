/*{
  "DESCRIPTION": "Pop_001 - Full-bleed vibrant neon pop halftone starbursts v3 with energetic kinetic rays (replacement for broken Pop)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Pop", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.68, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.16, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  // Kinetic pop sunburst wedges
  float ray = 0.5 + 0.5 * sin(ang * 12.0 + t * 1.4 - r * 3.0);
  float wedge = exp(-abs(ray - 0.5) * 14.0);

  // Halftone pop-art dot matrix pulsing on beat
  vec2 gp = uv * uScale + vec2(t * 0.45, -t * 0.25);
  vec2 f = fract(gp) - 0.5;
  float wave = 0.5 + 0.5 * sin(r * 10.0 - t * 3.6);
  float dotR = mix(0.10, 0.40, wave * (0.65 + 0.45 * uAudioLow));
  float dotCore = 1.0 - smoothstep(dotR * 0.65, dotR, length(f));

  // Concentric neon ring accent
  float ring = exp(-abs(fract(r * 2.8 - t * 1.1) - 0.5) * 28.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, wave) * (dotCore * 0.95 + wedge * 0.65);
  col += uColorC.rgb * (ring * 1.15 + dotCore * pow(wave, 4.0) * 0.85) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
