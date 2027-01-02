/*{
  "DESCRIPTION": "FRESNEL_004 - Transparent concentric stepped Fresnel prism rings & glare arcs v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["FRESNEL", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.06, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 1.2, "MAX": 5.0 },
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
  // 5 stepped optical Fresnel rings with rotating specular arcs
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float rad = 0.42 + fi * 0.36 + 0.05 * sin(t * 1.3 + fi * 1.7) * (0.6 + uAudioLow);
    float dRing = abs(r - rad);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;


    float wire = exp(-dRing * 34.0);
    float glareMask = 0.5 + 0.5 * sin(a * 2.0 + t * dir * 0.95 + fi * 1.4);
    float glare = exp(-dRing * 12.0) * pow(max(0.0, glareMask), 3.0) * 0.85;


    vec3 tint = mix(uColorA.rgb, uColorB.rgb, fi * 0.25);
    col += tint * (wire * 1.25 + glare);
  }


  // Fine crosshair optical calibration ticks
  float tickA = exp(-abs(sin(a * 8.0 - t * 0.4)) * 32.0);
  float tickR = exp(-abs(fract(r * 2.2 - t * 0.3) - 0.5) * 18.0);
  col += mix(uColorGold.rgb, vec3(1.0), 0.38) * tickA * tickR * (0.95 + 0.65 * uAudioHigh);


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}