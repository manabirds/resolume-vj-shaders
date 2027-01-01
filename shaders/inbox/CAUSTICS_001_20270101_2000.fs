/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Intersecting refractive light webs ripple across a translucent crystal floor with high-contrast chromatic edges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * 0.5;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  for (int i = 0; i < 3; i++) {
    p.x += sin(p.y + t) * uWarp;
    p.y += cos(p.x - t) * uWarp;
  }
  
  float v = abs(sin(p.x) + cos(p.y));
  float cR = pow(1.0 / (v + 0.01 + uDispersion), uGlow);
  float cG = pow(1.0 / (v + 0.01), uGlow);
  float cB = pow(1.0 / (v + 0.01 - uDispersion), uGlow);
  
  vec3 col = vec3(cR, cG, cB) * (0.2 + audioKick * 0.5);
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
