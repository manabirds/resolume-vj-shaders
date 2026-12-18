/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float folds = floor(uFolds);
  float sector = 6.2831853 / folds;
  a = mod(a + t * 0.1, sector) - sector * 0.5;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r * uScale;

  float audio = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  float d = 1e5;
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    p = abs(p) - vec2(0.3 + 0.05 * sin(t + fi), 0.2 + 0.05 * cos(t * 0.5 + fi));
    float rot = t * 0.2 + fi * 0.785398;
    p = mat2(cos(rot), -sin(rot), sin(rot), cos(rot)) * p;
    float box = max(abs(p.x), abs(p.y)) - (0.2 + fi * 0.08);
    d = min(d, abs(box));
  }

  float line = 0.008 / (d + 0.004);
  line *= (1.0 + audio * 1.5);

  vec3 colA = vec3(0.0, 0.85, 1.0);
  vec3 colB = vec3(1.0, 0.2, 0.85);
  vec3 col = mix(colA, colB, 0.5 + 0.5 * sin(r * 4.0 - t + hueShift * 6.28318));
  col *= line * uGlow;
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(line * 0.25, 0.0, 1.0), 3.0);

  float luma = max(col.r, max(col.g, col.b));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.08, luma));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
