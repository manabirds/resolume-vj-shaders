/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Gielis Superformula geometric emblem on pure black background.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(0.55, 0.75, 0.95) * t + vec3(0.1, 0.2, 0.45)));
}

float gielisR(float th, float m, float n1, float n2, float n3, float a, float b) {
  float part1 = pow(abs(cos(m * th * 0.25) / a), n2);
  float part2 = pow(abs(sin(m * th * 0.25) / b), n3);
  return pow(max(part1 + part2, 1e-5), -1.0 / max(n1, 1e-4));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = shapeAudio(uAudioLow) * 0.35;
  float mid = shapeAudio(uAudioMid) * 0.2;
  float hi = shapeAudio(uAudioHigh) * 0.15;

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv) / max(uScale * (1.0 + kick), 0.01);
  float th = atan(uv.y, uv.x) + sin(t) * 0.3;

  float m = floor(uLobes + 0.5);
  float morph = mix(0.2, 4.0, uMorph + 0.2 * sin(t));
  float n1 = mix(0.5, 3.0, 0.5 + 0.5 * cos(t * 2.0));
  float n2 = morph;
  float n3 = morph;

  float sfR = gielisR(th, m, n1, n2, n3, 1.0, 1.0);
  float baseD = r - sfR * 0.45;

  vec3 col = vec3(0.0);
  const int MAX_L = 8;
  for (int i = 0; i < MAX_L; i++) {
    if (float(i) >= uLayers) break;
    float fi = float(i);
    float offset = fi * 0.05 + mid * 0.1;
    float d = abs(baseD - offset);
    float lineW = abs(d) / max(fwidth(d), 1e-4);
    float stroke = clamp(1.0 - lineW * 0.45, 0.0, 1.0);
    float glow = 0.003 * uGlow / max(d * d + 0.0004, 1e-5);
    vec3 c = pal(fi * 0.15 + t * 0.1) * (stroke + glow);
    col += c;
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
