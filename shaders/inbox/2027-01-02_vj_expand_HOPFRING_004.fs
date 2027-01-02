/*{
  "DESCRIPTION": "HOPFRING_004 - Transparent nested braided Hopf arc ribbons & traveling spark nodes v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HOPFRING", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.08, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.3, "MIN": 1.1, "MAX": 4.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.42, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.08, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.28, 0.88, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.40, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);


  vec3 col = vec3(0.0);
  // 5 braided orbital ribbons sweeping counter-directionally
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float baseR = 0.46 + fi * 0.34;
    float waveR = baseR + (0.12 + 0.06 * uAudioLow) * sin(a * 3.0 + t * dir * 0.85 + fi * 1.25);
    float d = abs(r - waveR);


    float ribbon = exp(-d * 30.0);
    float halo = exp(-d * 7.5) * 0.32;
    vec3 tint = mix(uColorA.rgb, uColorB.rgb, fi * 0.25);
    col += tint * (ribbon * 1.28 + halo);


    // Traveling spark nodes along each braided ribbon
    float sparkAng = fract(a * 0.47746 + t * dir * (0.28 + fi * 0.04) + fi * 0.2);
    float spark = exp(-d * 24.0) * exp(-abs(sparkAng - 0.5) * 26.0);
    col += mix(uColorGold.rgb, vec3(1.0), 0.40) * spark * (1.0 + 0.75 * uAudioHigh);
  }


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
