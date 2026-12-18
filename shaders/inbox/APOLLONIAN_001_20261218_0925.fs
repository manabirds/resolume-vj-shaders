/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Apollonian Gasket fractal overlay",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float s = 1.0;
  float d = 1e5;

  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
    float r2 = dot(p, p);
    float k = (1.15 + kick * 0.25) / max(r2, 0.001);
    p *= k;
    s *= k;
    d = min(d, (length(p) - 0.45) / s);
  }

  float beam = uGlow / (abs(d) + 0.0008);
  vec3 col = vec3(0.0);
  vec3 c1 = vec3(0.0, 0.9, 1.0);
  vec3 c2 = vec3(1.0, 0.8, 0.2);
  float blend = sin(t + length(uv) * 4.0) * 0.5 + 0.5;
  col = mix(c1, c2, blend) * beam;
  col += vec3(0.8, 0.95, 1.0) * pow(beam * 0.12, 2.0);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
