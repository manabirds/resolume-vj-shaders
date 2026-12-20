/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Polar Rose Mandala",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float flash = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 1.5;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) break;
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rot = theta + dir * (t * 0.3 + fi * 0.4);
    float radius = 0.2 + fi * 0.07 + flash * 0.05;
    float d = abs(r - radius * abs(cos(uPetals * rot)));
    float glow = (uGlow * (1.0 + flash)) / (d * d * 80.0 + 0.0035);
    vec3 layerCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + fi * 1.2 + hueShift * 6.2831853);
    col += layerCol * glow;
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
