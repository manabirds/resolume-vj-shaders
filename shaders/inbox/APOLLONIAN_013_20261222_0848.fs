/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Apollonian Gasket Tangent Circles",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 1.0, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  vec2 tCirc = vec2(cos(t), sin(t));

  float audioPulse = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.4;
  vec2 p = uv * (uScale + audioPulse * 0.5) + tCirc * 0.08;

  float s = 1.0;
  float dMin = 1000.0;

  for (int i = 0; i < 8; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
    float d2 = max(dot(p, p), 0.0001);
    p /= d2;
    s *= (1.0 / d2);
    dMin = min(dMin, length(p) / s);
  }

  float ringDist = abs(dMin - 0.06);
  float glow = (uGlow * 0.5 + audioPulse * 0.01) / (ringDist + 0.003);

  vec3 col = primaryColor.rgb * glow * 1.5;
  col += vec3(1.0, 0.8, 0.3) * pow(max(1.0 - ringDist * 18.0, 0.0), 4.0);

  // Black floor cut
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
