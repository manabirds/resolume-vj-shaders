/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticField(vec2 p, float t) {
  for(int i = 1; i < 4; i++) {
    float fi = float(i);
    p += vec2(sin(p.y * fi + t * 0.7 + fi), cos(p.x * fi - t * 0.5 + fi)) * 0.35;
  }
  return length(sin(p) + cos(p.yx));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  float glow = uGlow * (1.0 + kick * 0.8);
  
  float r = causticField(p + vec2(uDispersion, 0.0) * uWarp, t);
  float g = causticField(p, t);
  float b = causticField(p - vec2(uDispersion, 0.0) * uWarp, t);
  
  vec3 col;
  col.r = pow(1.0 / (abs(r - 1.2) + 0.02), glow) * 0.04;
  col.g = pow(1.0 / (abs(g - 1.2) + 0.02), glow) * 0.04;
  col.b = pow(1.0 / (abs(b - 1.2) + 0.02), glow) * 0.04;
  
  col *= (1.0 + kick * 1.5);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
