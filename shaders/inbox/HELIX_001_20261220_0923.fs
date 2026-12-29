/*{
  "DESCRIPTION": "HELIX_001 - Full-bleed glowing DNA double-helix energy strands v3 with harmonic ladder rungs and traveling data sparks",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HELIX", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 4.2, "MIN": 1.5, "MAX": 9.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.25 * uAudioLow;

  // Triple parallel diagonal/horizontal DNA helices filling 16:9 canvas
  for (int h = 0; h < 3; h++) {
    float fh = float(h);
    float yOff = (fh - 1.0) * 0.44;
    float phase = uv.x * uTwist + t * (1.8 + 0.35 * fh) + fh * 1.4;
    float s1 = sin(phase) * 0.18 * beat;
    float s2 = -s1;
    float depth1 = cos(phase);
    float depth2 = -depth1;

    float d1 = abs(uv.y - (yOff + s1));
    float d2 = abs(uv.y - (yOff + s2));

    float strand1 = exp(-d1 * 34.0) * (0.75 + 0.35 * depth1) + exp(-d1 * 7.5) * 0.35;
    float strand2 = exp(-d2 * 34.0) * (0.75 + 0.35 * depth2) + exp(-d2 * 7.5) * 0.35;

    // Harmonic base-pair ladder rungs connecting strands
    float rungMask = exp(-abs(fract(uv.x * 5.2 - t * 0.65 + fh * 0.3) - 0.5) * 28.0);
    float yMin = min(yOff + s1, yOff + s2);
    float yMax = max(yOff + s1, yOff + s2);
    float inSpan = step(yMin, uv.y) * step(uv.y, yMax);
    float rung = rungMask * inSpan * (0.55 + 0.55 * uAudioHigh);

    col += uColorA.rgb * strand1;
    col += uColorB.rgb * strand2;
    col += mix(uColorGold.rgb, vec3(1.0), 0.45) * rung * 0.85;
  }

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
