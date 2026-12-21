/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Optical crystal caustics and chromatic dispersion loop for full-frame immersion.",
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
  vec2 v = p;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += vec2(sin(v.y * 1.5 + t * 0.7 + fi), cos(v.x * 1.5 - t * 0.5 + fi)) * uWarp * 0.5;
  }
  return sin(v.x * 2.0) * cos(v.y * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.9, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  vec3 col = vec3(0.0);
  
  float dR = causticField(p + vec2(uDispersion, -uDispersion), tLoop);
  float dG = causticField(p, tLoop);
  float dB = causticField(p - vec2(uDispersion, -uDispersion), tLoop);
  
  col.r = pow(1.0 / (abs(dR) + 0.04), uGlow * 0.6);
  col.g = pow(1.0 / (abs(dG) + 0.04), uGlow * 0.6);
  col.b = pow(1.0 / (abs(dB) + 0.04), uGlow * 0.6);
  
  col *= (0.25 + kick * 0.8);
  
  vec3 tint = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + hueShift * 6.28318);
  col = col * tint;
  col = col / (col + vec3(1.0));
  
  gl_FragColor = vec4(col, 1.0);
}
