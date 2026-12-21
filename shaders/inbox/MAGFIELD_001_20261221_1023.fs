/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dipole Magnetic Field Flux",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float t = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float audioKick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  // Twin Magnetic Poles
  vec2 p1 = uv - vec2(0.0, uPoleDist * 0.5);
  vec2 p2 = uv + vec2(0.0, uPoleDist * 0.5);
  float r1 = length(p1);
  float r2 = length(p2);

  // Analytic Dipole Stream Function
  float stream = (p1.x / max(r1, 0.01) - p2.x / max(r2, 0.01));
  float fieldLines = fract(stream * uFieldDensity * 0.5);
  float d = abs(fieldLines - 0.5);
  float aa = max(fwidth(d), 0.001);
  float fluxArc = smoothstep(aa * 2.0, 0.0, d);

  // Traveling charge pulses along curves
  float potential = (1.0 / max(r1, 0.04) - 1.0 / max(r2, 0.04));
  float charge = sin(potential * 8.0 - t * uPulseRate);
  charge = pow(max(charge, 0.0), 4.0) * (1.0 + audioKick * 2.0);

  // Cosine palette: Electric cyan -> Cobalt -> Violet
  vec3 colGrad = 0.5 + 0.5 * cos(stream * 3.14159 + vec3(0.0, 1.2, 2.5) + t);
  vec3 col = colGrad * (fluxArc * 1.2 + exp(-d * 30.0) * uGlow);
  col += vec3(0.9, 0.95, 1.0) * charge * fluxArc * 2.5;

  // Smooth floor clipping
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
