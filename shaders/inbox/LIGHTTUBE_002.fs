/*{
  "DESCRIPTION": "LIGHTTUBE_002 - Full-bleed diagonal crisscrossing festival LED truss cage v3 with rotating diamond chase strobes",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIGHTTUBE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.5, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.24, 0.72, 1.0] },
    { "NAME": "uColorWhite", "TYPE": "color", "DEFAULT": [1.0, 0.90, 0.52, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual diagonal LED tube lattices forming an animated festival truss cage
  float a1 = 0.785398 + sin(t * 0.35) * 0.14;
  vec2 d1 = vec2(cos(a1), sin(a1));
  vec2 d2 = vec2(-sin(a1), cos(a1));

  float s1 = dot(uv, d1) * uDensity - t * 0.95;
  float s2 = dot(uv, d2) * uDensity + t * 0.78;
  float idx1 = floor(s1), idx2 = floor(s2);
  float f1 = abs(fract(s1) - 0.5);
  float f2 = abs(fract(s2) - 0.5);

  float tube1 = exp(-f1 * 34.0) + exp(-f1 * 8.0) * 0.42;
  float tube2 = exp(-f2 * 34.0) + exp(-f2 * 8.0) * 0.42;

  // DMX LED chase pulses racing along each physical bar
  float chase1 = 0.32 + 0.68 * pow(0.5 + 0.5 * sin(dot(uv, d2) * 8.0 - t * 5.2 + idx1 * 1.4), 4.0);
  float chase2 = 0.32 + 0.68 * pow(0.5 + 0.5 * sin(dot(uv, d1) * 8.0 + t * 4.8 + idx2 * 1.7), 4.0);

  // Hot white-gold flare at truss joints
  float joint = exp(-length(vec2(f1, f2)) * 18.0) * (0.75 + 0.85 * uAudioHigh);

  vec3 col = uColorA.rgb * tube1 * chase1 * 1.15
           + uColorB.rgb * tube2 * chase2 * 1.15
           + uColorWhite.rgb * joint * 1.35;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
