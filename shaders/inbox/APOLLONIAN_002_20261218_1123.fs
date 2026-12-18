/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(float t, float shift) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(shift, shift + 0.33, shift + 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioLow + audioBass * 0.6, 0.0, 1.0), 2.5);
  float beatLocked = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;
  float beat = audioKick + beatLocked;

  float tLoop = mod(TIME * uSpeed * 0.125, 1.0) * 6.2831853;
  mat2 rot = mat2(cos(tLoop), -sin(tLoop), sin(tLoop), cos(tLoop));

  vec2 p = uv * (uScale - beat * 0.25);
  p = rot * p;

  float s = 1.0;
  float dMin = 1000.0;
  vec2 fold = vec2(uFoldOffset) + vec2(cos(tLoop * 2.0), sin(tLoop * 2.0)) * 0.08;

  for (int i = 0; i < 8; i++) {
    p = abs(p - floor(p + 0.5 + fold)) - fold;
    float r2 = max(dot(p, p), 0.0001);
    float inv = (1.15 + beat * 0.2) / r2;
    p *= inv;
    s *= inv;
    dMin = min(dMin, abs(length(p) - 0.6) / s);
  }

  float ring = uGlow / max(dMin, 0.0003);
  vec3 col = pal(dMin * 2.0 + tLoop * 0.15, hueShift) * ring;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (1.0 + col * 0.3);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
