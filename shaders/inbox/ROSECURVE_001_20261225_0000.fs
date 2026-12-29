/*{ "ISFVSN": "2.0", "CATEGORIES": [ "ROSECURVE" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Rose Curve Lotus Mandala Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.25, 8.0) / 8.0 * 6.28318;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float radius = 0.35 + audioMod * 0.15;
  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) continue;
    float fi = float(i);
    float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
    float curTheta = theta + t * dir * (fi + 1.0);
    float rose = radius * abs(cos(uPetals * curTheta));
    float dist = abs(r - rose);
    float intensity = uGlow / (dist + 0.001);
    vec3 layerCol = vec3(sin(fi + t), cos(fi * 2.0), 1.0 - fi * 0.2);
    col += layerCol * intensity;
  }
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
