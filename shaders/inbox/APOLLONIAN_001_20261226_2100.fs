/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An Apollonian gasket fractal renders infinite nested tangent-circle rings glowing with faint cyan luminescence around a vast pitch-black negative space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv * uScale;
  float t = mod(TIME * uSpeed, 8.0);
  float accum = 0.0;
  for (int i = 0; i < 7; i++) {
    p = abs(p) / max(dot(p, p), 0.0001) - vec2(1.0 + uFoldOffset);
    accum += sin(p.x + t + float(i));
  }
  float ring = smoothstep(0.05, 0.0, abs(accum));
  vec3 col = vec3(0.0, 0.8, 1.0) * ring * uGlow * 20.0;
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
