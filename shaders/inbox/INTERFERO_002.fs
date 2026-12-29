/*{
  "DESCRIPTION": "INTERFERO_002 - Full-bleed twin-dipole optical moire laser fan v3 in emerald, gold, and cobalt blue",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["INTERFERO", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 20.0, "MIN": 10.0, "MAX": 38.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.96, 0.68, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.16, 0.54, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Twin opposing high-frequency dipole wave sources
  vec2 dL = vec2(-0.48 - 0.12 * sin(t * 0.65), 0.16 * cos(t * 0.52));
  vec2 dR = vec2( 0.48 + 0.12 * sin(t * 0.65), -0.16 * cos(t * 0.52));

  float r1 = length(uv - dL);
  float r2 = length(uv - dR);
  float w1 = sin(r1 * uFreq - t * 3.4);
  float w2 = sin(r2 * uFreq - t * 3.4);

  float fringeA = exp(-abs(w1 + w2) * 12.0);
  float fringeB = exp(-abs(w1 - w2) * 14.0);
  float hot = pow(max(0.0, (w1 + w2) * 0.5), 4.0) * (0.85 + 0.65 * uAudioHigh);
  float beacons = exp(-r1 * 12.0) + exp(-r2 * 12.0);

  vec3 col = uColorA.rgb * fringeA * 1.15
           + uColorB.rgb * fringeB * 1.08
           + mix(uColorGold.rgb, vec3(1.0), 0.45) * (hot * 1.2 + beacons * 0.55);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.26);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
