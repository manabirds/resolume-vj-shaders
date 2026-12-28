/*{
  "DESCRIPTION": "L3_PENROSE_001 - Single-pass aperiodic 5-fold Penrose quasicrystal lattice via de Bruijn pentagrid",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENROSE", "GEOMETRIC", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.36, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uFacetGlow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.0, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.85, 0.08, 1.0, 1.0] }
  ]
}*/


vec3 reinhardTone(vec3 c) {
  return c / (vec3(1.0) + c);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed;


  float ang = t * 0.08;
  float ca = cos(ang);
  float sa = sin(ang);
  vec2 p = mat2(ca, -sa, sa, ca) * uv * (uScale - 0.35 * uAudioLow);


  float edgeAcc = 0.0;
  float cellHash = 0.0;
  float ringWave = 0.0;
  float phase = uShift * 2.0 + t * 0.12;


  for (int i = 0; i < 5; i++) {
    float a = float(i) * (6.28318530718 / 5.0);
    vec2 dir = vec2(cos(a), sin(a));
    float d = dot(p, dir) + phase + sin(a * 2.0 + t * 0.25) * 0.18;
    float g = abs(fract(d) - 0.5);
    float w = max(fwidth(d) * 1.35, uLineWidth);
    float line = 1.0 - smoothstep(w * 0.2, w, g);
    edgeAcc = max(edgeAcc, line);
    cellHash += floor(d) * (1.37 + float(i) * 0.73);
    ringWave += cos(6.28318530718 * (d - r * 0.65 - t * 0.35));
  }


  float centerMask = smoothstep(uCenterGap * 0.72, uCenterGap + 0.18, r);
  float outerMask = 1.0 - smoothstep(0.68, 1.05, r);
  float mask = centerMask * outerMask;


  float facet = 0.5 + 0.5 * sin(cellHash * 0.9 + t * 0.4 + ringWave * 0.18);
  vec3 colBlue = vec3(0.14, 0.34, 1.0);
  vec3 baseCol = mix(colBlue, mix(uColorA.rgb, uColorB.rgb, facet), 0.75);


  float pulse = 1.0 + 0.45 * uAudioLow + 0.25 * uAudioHigh;
  vec3 raw = baseCol * (edgeAcc * 1.25 * pulse + facet * uFacetGlow * 0.22) * mask;
  vec3 tone = reinhardTone(max(raw, vec3(0.0)));


  float lum = max(tone.r, max(tone.g, tone.b));
  float alpha = smoothstep(0.018, 0.16, lum) * mask;
  gl_FragColor = vec4(tone, alpha);
}
