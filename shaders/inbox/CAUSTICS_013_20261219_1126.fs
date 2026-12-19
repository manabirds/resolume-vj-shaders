/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Crystal Caustics",
  "DESCRIPTION": "Optical crystal caustics and dispersion visuals",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticField(vec2 p, float t) {
  vec2 p0 = p;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    p0 += vec2(
      sin(p0.y * fi + t + 0.3 * fi),
      cos(p0.x * fi - t + 0.5 * fi)
    ) * (0.35 / fi) * uWarp;
  }
  return length(sin(p0) * cos(p0.yx));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float cR = causticField(p + vec2(uDispersion, 0.0), loopT);
  float cG = causticField(p, loopT);
  float cB = causticField(p - vec2(uDispersion, 0.0), loopT);

  vec3 intensity = vec3(
    pow(0.12 / (abs(cR - 0.5) + 0.05), uGlow),
    pow(0.12 / (abs(cG - 0.5) + 0.05), uGlow),
    pow(0.12 / (abs(cB - 0.5) + 0.05), uGlow)
  );

  vec3 baseTint = 0.5 + 0.5 * cos(vec3(0.0, 1.2, 2.4) + hueShift * 6.283);
  vec3 col = intensity * baseTint * (1.0 + kick * 1.2);
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
