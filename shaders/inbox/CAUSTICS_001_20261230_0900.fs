/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Luminous interconnected webs of aquatic caustic lines drift and refocus across deep water darkness, separating into chromatic fringes along bright shimmering nodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticPattern(vec2 p, float t) {
  vec2 q = p;
  for (int i = 0; i < 3; i++) {
    p += cos(p.yx * uWarp + t + float(i)) * 0.5;
  }
  float d = length(sin(p) + cos(p.yx));
  return pow(1.0 / (abs(d) + 0.05), uGlow);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  col.r = causticPattern(p + vec2(uDispersion), t);
  col.g = causticPattern(p, t);
  col.b = causticPattern(p - vec2(uDispersion), t);
  
  col *= (0.2 + audioKick * 0.8);
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
