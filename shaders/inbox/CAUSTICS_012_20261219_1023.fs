/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical Caustics & Crystal Refraction Loop",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticOctave(vec2 p, vec2 tc) {
  vec2 v = p;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += vec2(
      sin(v.y * fi + tc.x * 1.5 + fi * 1.3) / fi,
      cos(v.x * fi + tc.y * 1.5 + fi * 0.9) / fi
    ) * 0.7;
  }
  return length(sin(v) - cos(v * 1.3));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tc = vec2(cos(t), sin(t));

  float audioKick = pow(clamp(uAudioLow > 0.0 ? uAudioLow : audioBass, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale * (1.0 - 0.1 * audioKick);
  p += vec2(sin(p.y * 1.5 + tc.x), cos(p.x * 1.5 + tc.y)) * uWarp;

  vec3 col = vec3(0.0);
  float dR = causticOctave(p + vec2(uDispersion, 0.0), tc);
  float dG = causticOctave(p, tc);
  float dB = causticOctave(p - vec2(uDispersion, 0.0), tc);

  col.r = pow(1.0 / (abs(dR) + 0.015), uGlow * 0.4) * 0.05;
  col.g = pow(1.0 / (abs(dG) + 0.015), uGlow * 0.4) * 0.05;
  col.b = pow(1.0 / (abs(dB) + 0.015), uGlow * 0.4) * 0.05;

  vec3 tint = mix(vec3(0.1, 0.6, 1.0), vec3(0.9, 0.3, 0.8), 0.5 + 0.5 * sin(t + length(uv) * 2.0));
  col *= tint * (1.2 + 1.5 * audioKick);
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
