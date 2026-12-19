/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian Tangent Circle Fractal Gasket",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float lowPulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * (uScale + lowPulse * 0.3);
  p += vec2(cos(loopTau), sin(loopTau)) * 0.15;

  float s = 1.0;
  float fold = 0.5 + uFoldOffset + sin(loopTau) * 0.08;
  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + fold));
    float d2 = max(dot(p, p), 0.0002);
    p /= d2;
    s *= d2;
  }

  // Tangent-circle SDF rings
  float d = abs(length(p) - 1.0) / max(s, 0.001);
  float ring = uGlow / (d + 0.003);

  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colGold = vec3(1.0, 0.75, 0.2);
  vec3 col = mix(colCyan, colGold, sin(length(uv) * 12.0 - loopTau) * 0.5 + 0.5) * ring;
  col += vec3(1.0, 1.0, 1.0) * pow(clamp(ring * 0.3, 0.0, 1.0), 3.0) * 1.5;
  col *= (1.0 + lowPulse * 1.4);

  // Black floor clipping to keep pure negative space
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
