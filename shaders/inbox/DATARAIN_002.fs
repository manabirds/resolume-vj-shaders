/*{
  "DESCRIPTION": "DATARAIN_002 - Full-bleed diagonal hyper-speed neon meteor rain v3 in ice-cyan, rose-magenta, and electric gold",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATARAIN", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 12.0, "MAX": 52.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.08, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.68, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.34, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dynamic diagonal slant (34 degrees) for hyper-speed meteor shower energy
  vec2 p = rot2(0.58) * uv;
  float colScaled = (p.x + 1.5) * uDensity;
  float colId = floor(colScaled);
  float fx = abs(fract(colScaled) - 0.5);

  float rnd = hash11(colId * 1.37 + 5.1);
  float rnd2 = hash11(colId * 2.83 + 13.7);
  float fallSpeed = 0.65 + 1.25 * rnd;

  // Long luminous comet tail + blazing white-gold head
  float tailPos = fract(p.y * (0.75 + 0.55 * rnd2) + t * fallSpeed + rnd * 11.0);
  float tail = pow(tailPos, 3.2) * (1.0 - smoothstep(0.92, 1.0, tailPos));
  float head = exp(-abs(tailPos - 0.90) * 32.0);
  float laneCore = exp(-fx * 26.0);
  float laneHalo = exp(-fx * 7.5) * 0.32;

  vec3 meteorCol = mix(uColorA.rgb, uColorB.rgb, rnd2);
  vec3 col = meteorCol * (laneCore * tail * 1.22 + laneHalo * tail);
  col += mix(uColorGold.rgb, vec3(1.0), 0.55) * laneCore * head * (1.35 + 0.65 * uAudioHigh);

  // Secondary slower background drizzle layer
  float bgColId = floor((p.x + 2.5) * (uDensity * 0.62));
  float bgFx = abs(fract((p.x + 2.5) * (uDensity * 0.62)) - 0.5);
  float bgPos = fract(p.y * 0.65 + t * (0.4 + 0.5 * hash11(bgColId + 41.0)) + hash11(bgColId * 2.1));
  float bgTail = pow(bgPos, 4.0) * (1.0 - smoothstep(0.92, 1.0, bgPos));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * exp(-bgFx * 22.0) * bgTail * 0.42;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
