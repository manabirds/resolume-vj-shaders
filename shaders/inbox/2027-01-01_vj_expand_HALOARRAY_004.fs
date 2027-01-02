/*{
  "DESCRIPTION": "HALOARRAY_004 - Transparent orbiting segmented halo arcs & beacon ticks v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HALOARRAY", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.08, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 1.2, "MAX": 5.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.40, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.08, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.85, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.38, 1.0] }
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
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float rad = 0.48 + fi * 0.42 + 0.06 * sin(t * 1.4 + fi * 1.9) * (0.5 + uAudioLow);
    float ringD = abs(r - rad);
    float arcMask = 0.5 + 0.5 * sin(a * (3.0 + fi) + t * (0.85 - fi * 0.22) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));
    float seg = exp(-ringD * 34.0) * smoothstep(0.32, 0.78, arcMask);
    float glow = exp(-ringD * 9.0) * smoothstep(0.38, 0.82, arcMask) * 0.35;
    vec3 arcCol = mix(uColorA.rgb, uColorB.rgb, fi / 3.0);
    col += arcCol * (seg * 1.35 + glow);


    // Beacon tick marks along the outer edge of each halo ring
    float tickAng = abs(sin(a * (12.0 + fi * 4.0) - t * 0.5));
    float tick = exp(-ringD * 22.0) * exp(-tickAng * 26.0);
    col += mix(uColorGold.rgb, vec3(1.0), 0.35) * tick * (0.85 + 0.65 * uAudioHigh);
  }


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}