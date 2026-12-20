/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Optical Crystal Caustic Refraction",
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
  vec2 pWarp = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    pWarp += vec2(
      sin(pWarp.y * fi + t * 0.6 + fi * 1.3) * uWarp,
      cos(pWarp.x * fi + t * 0.6 + fi * 0.9) * uWarp
    );
  }
  float d = sin(pWarp.x) * cos(pWarp.y);
  return pow(1.0 / (abs(d) + 0.015), uGlow * 0.35);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kickAttack = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  
  // Chromatic dispersion offsets
  float r = causticField(p * (1.0 + uDispersion), t);
  float g = causticField(p, t);
  float b = causticField(p * (1.0 - uDispersion), t);
  
  vec3 col = vec3(r, g, b) * 0.08;
  
  // Ocean sapphire & emerald trance tinting
  col.r *= 0.7;
  col.g *= 0.95;
  col.b *= 1.25;
  col *= (1.0 + kickAttack * 1.6);
  
  // Center glow and depth compression
  col *= smoothstep(1.3, 0.25, length(uv));
  col = col / (1.0 + col * 0.45);
  
  gl_FragColor = vec4(col, 1.0);
}
