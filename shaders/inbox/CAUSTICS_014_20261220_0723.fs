/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Optical Crystal Caustics & Chromatic Dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticChannel(vec2 p, float t) {
  vec2 pW = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    pW += vec2(sin(pW.y * fi + t * 0.8), cos(pW.x * fi - t * 0.8)) * (0.35 / fi);
  }
  float d = sin(pW.x + pW.y) * cos(pW.x - pW.y);
  return pow(0.035 / (abs(d) + 0.015), 1.1);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float disp = uDispersion * (1.0 + bass * 0.5);

  float r = causticChannel(p * (1.0 + disp) + vec2(cos(t), sin(t)) * 0.2, t);
  float g = causticChannel(p + vec2(cos(t * 1.1), sin(t * 1.1)) * 0.2, t);
  float b = causticChannel(p * (1.0 - disp) - vec2(cos(t), sin(t)) * 0.2, t);

  vec3 col = vec3(r, g, b) * uGlow * 0.3;
  col = pow(col, vec3(1.2)) * (1.0 + bass * 1.2);

  vec3 deepSea = vec3(0.01, 0.04, 0.12);
  col += deepSea;
  col = mix(col, col.brg, hueShift);

  col *= smoothstep(1.5, 0.3, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
