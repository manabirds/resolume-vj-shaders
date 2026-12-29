/*{
  "DESCRIPTION": "GYROID_002 - Full-bleed electric magenta & ice-blue cyber-coral gyroid interference grid v3 with traveling pulse waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GYROID", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.4, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.72, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.06, 0.88, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

float gyroidF(vec3 p) {
  return dot(sin(p), cos(p.yzx));
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float g1 = gyroidF(vec3(uv * uScale, t * 0.95));
  float g2 = gyroidF(vec3(uv * (uScale * 1.45) + 1.8, -t * 0.72));

  float c1 = exp(-abs(g1) * 24.0) + exp(-abs(g1) * 5.8) * 0.42;
  float c2 = exp(-abs(g2) * 26.0) + exp(-abs(g2) * 6.2) * 0.36;
  float node = exp(-(abs(g1) + abs(g2)) * 16.0) * (0.85 + 0.65 * uAudioHigh);
  float wave = 0.48 + 0.52 * sin(length(uv) * 7.5 - t * 3.0);

  vec3 col = uColorA.rgb * c1 * wave * 1.15
           + uColorB.rgb * c2 * (1.2 - 0.5 * wave) * 1.05
           + mix(uColorC.rgb, vec3(1.0), 0.45) * node * 1.25;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.26);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
