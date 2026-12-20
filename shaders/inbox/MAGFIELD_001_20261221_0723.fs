/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Analytic Dipole Magnetic Field Flux [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) / uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = shapeAudio(uAudioLow);

  vec2 p1 = uv - vec2(0.0, uPoleDist * 0.5);
  vec2 p2 = uv + vec2(0.0, uPoleDist * 0.5);
  float r1 = length(p1);
  float r2 = length(p2);

  float psi = (p1.y / max(r1, 0.02) - p2.y / max(r2, 0.02)) * 0.5;
  float streamCoord = psi * uFieldDensity;
  float streamFrac = abs(fract(streamCoord) - 0.5);
  float fw = max(fwidth(streamCoord), 0.02);
  float lineAA = smoothstep(fw * 1.5, 0.0, streamFrac);

  float potential = 1.0 / max(r1, 0.05) - 1.0 / max(r2, 0.05);
  float pulse = sin(potential * 2.0 - t * uPulseRate) * 0.5 + 0.5;
  pulse = pow(pulse, 6.0) * (1.0 + kick * 2.2);

  vec3 baseCol = mix(vec3(0.05, 0.3, 0.9), vec3(0.0, 0.95, 1.0), abs(psi));
  vec3 col = baseCol * lineAA * uGlow;
  col += vec3(0.9, 0.98, 1.0) * pulse * lineAA * 1.5;

  float poleFlare = 0.015 / max(r1, 0.01) + 0.015 / max(r2, 0.01);
  col += vec3(0.3, 0.8, 1.0) * poleFlare * (1.0 + kick);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
