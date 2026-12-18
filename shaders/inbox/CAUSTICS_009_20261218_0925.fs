/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical crystal caustics with chromatic dispersion",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticChannel(vec2 uv, float t, float offset) {
  vec2 p = uv + vec2(offset, -offset);
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * fi + t + offset) * uWarp / fi,
      cos(p.x * fi + t - offset) * uWarp / fi
    );
  }
  float d = sin(p.x + p.y);
  return pow(1.0 / (abs(d) + 0.015), uGlow);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float r = causticChannel(p, t, 0.0);
  float g = causticChannel(p, t, uDispersion);
  float b = causticChannel(p, t, uDispersion * 2.0);

  vec3 col = vec3(r, g, b) * 0.04;
  col *= vec3(0.4, 0.9, 1.0);
  col += vec3(0.2, 0.6, 1.0) * kick * 0.8;

  gl_FragColor = vec4(col, 1.0);
}
