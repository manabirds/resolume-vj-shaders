/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial Astrolabe Compass",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);

  // Concentric calibrated rings
  float r1 = abs(r - 0.42);
  float r2 = abs(r - 0.38);
  col += vec3(0.9, 0.75, 0.3) * (smoothstep(0.006, 0.0, r1) + smoothstep(0.004, 0.0, r2));

  // Outer degree ticks
  float tick = abs(fract(a * uTicks / 6.2831853 + 0.5) - 0.5);
  if (r > 0.38 && r < 0.42) {
    col += vec3(1.0, 0.85, 0.5) * smoothstep(0.12, 0.0, tick) * 1.5;
  }

  // 4 Tilted counter-rotating celestial ellipses
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float rot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (0.6 + fi * 0.2);
    float c = cos(rot);
    float s = sin(rot);
    vec2 ep = mat2(c, -s, s, c) * uv;
    ep.y /= (1.0 - uTilt * 0.7);

    float eDist = abs(length(ep) - (0.22 + fi * 0.05));
    float ringGlow = exp(-eDist * 45.0) * (1.0 + audioBoost * 2.0);
    vec3 ringCol = mix(vec3(0.1, 0.85, 1.0), vec3(1.0, 0.8, 0.2), fi * 0.3);
    col += ringCol * ringGlow * 0.7;
  }

  // 8-Way Star Pointer
  float starA = abs(sin(a * 4.0));
  float pointer = exp(-abs(starA * r - 0.005) * 80.0) * smoothstep(0.44, 0.0, r);
  col += vec3(1.0) * pointer * 1.5;

  // Black floor clipping
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
