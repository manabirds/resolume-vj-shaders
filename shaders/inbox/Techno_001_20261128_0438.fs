/*{
  "DESCRIPTION": "Techno_001 - Full-bleed brutalist strobe laser gates v3 with industrial chase bars and beat punch (replacement for broken Techno)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Techno", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uBars", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.14, 0.42, 1.0] },
    { "NAME": "uColorWhite", "TYPE": "color", "DEFAULT": [1.0, 0.96, 0.90, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Perspective brutalist vertical laser columns
  float xScaled = abs(uv.x) * uBars;
  float colIdx = floor(xScaled);
  float colF = abs(fract(xScaled) - 0.5);
  float colLine = exp(-colF * 34.0);
  float colHalo = exp(-colF * 8.0) * 0.38;

  // Horizontal industrial shutter gate strobes
  float yGate = abs(fract(uv.y * 4.0 + t * 1.4) - 0.5);
  float gateLine = exp(-yGate * 30.0);
  float chase = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(colIdx * 1.3 - t * 5.2), 4.0);

  // Center kinetic diamond frame pulse
  float dm = abs(uv.x) * 0.8 + abs(uv.y);
  float frame = exp(-abs(fract(dm * 2.2 - t * 1.6) - 0.5) * 32.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, step(0.5, fract(colIdx * 0.5))) * (colLine * 1.25 + colHalo) * chase;
  col += uColorB.rgb * gateLine * (0.45 + 0.45 * uAudioLow);
  col += uColorWhite.rgb * frame * (0.55 + 0.75 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
