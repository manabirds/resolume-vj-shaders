/*{
  "CREDIT": "Kiwami VJ-Deck / Auto-Gen PENROSE",
  "DESCRIPTION": "Single-pass aperiodic 5-fold Penrose quasicrystal lattice via de Bruijn pentagrid (L3 overlay)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENROSE", "GEOMETRIC"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uFacetGlow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

// 5-axis pentagrid coordinates (constant loop, zero recursion)
// NOTE: Do NOT emit #extension GL_OES_standard_derivatives — fwidth is core in WebGL2 / ES 3.00.
vec3 reinhardTone(vec3 c) {
  return (vec3(1.0) - exp(-c * 1.3));
}

void main() {
  vec2 res = max(RENDERSIZE, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed;

  // Gentle rotation & zoom breathing
  float ang = t * 0.08;
  mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
  vec2 p = rot * uv * uScale;

  float edgeAcc = 0.0;
  float cellHash = 0.0;
  float ringWave = 0.0;
  float phase = uShift * 2.0 + t * 0.12;

  for (int i = 0; i < 5; i++) {
    float a = float(i) * (6.2831853 / 5.0);
    vec2 dir = vec2(cos(a), sin(a));
    float d = dot(p, dir) + phase + sin(a * 2.0 + t * 0.25) * 0.18;
    float g = abs(fract(d) - 0.5);
    float w = max(fwidth(d) * 1.35, uLineWidth);
    float line = 1.0 - smoothstep(w * 0.2, w, g);
    edgeAcc = max(edgeAcc, line);
    cellHash += floor(d) * (1.37 + float(i) * 0.73);
    ringWave += cos(6.2831853 * (d - r * 0.65 - t * 0.35));
  }

  // Center logo-safe aperture + outer soft vignette
  float centerMask = smoothstep(uCenterGap * 0.72, uCenterGap + 0.18, r);
  float outerMask = 1.0 - smoothstep(0.68, 1.05, r);
  float mask = centerMask * outerMask;

  // Subtle quasicrystal facet color modulation (no blown-out whites)
  float facet = 0.5 + 0.5 * sin(cellHash * 0.9 + t * 0.4 + ringWave * 0.18);
  vec3 colCyan = vec3(0.0, 0.92, 1.0);
  vec3 colMag  = vec3(0.86, 0.08, 1.0);
  vec3 colBlue = vec3(0.16, 0.34, 1.0);
  vec3 baseCol = mix(colBlue, mix(colCyan, colMag, facet), 0.72);

  float audioPulse = 1.0 + clamp(0.15 * uAudioGain * (0.5 + 0.5 * sin(t * 2.4)), 0.0, 0.65);
  vec3 color = baseCol * (edgeAcc * 1.25 * audioPulse + facet * uFacetGlow * 0.22) * mask;

  // Reinhard tonemapping + black-floor alpha clip for Layer 3 overlay
  color = reinhardTone(max(color, vec3(0.0)));
  float lum = max(color.r, max(color.g, color.b));
  float alpha = smoothstep(0.015, 0.12, lum) * mask;
  gl_FragColor = vec4(color * alpha, alpha);
}
