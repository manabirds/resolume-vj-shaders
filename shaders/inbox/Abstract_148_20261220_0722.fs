/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Neon Plasma Fluid Vortex",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioBoost", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float bassHit = pow(clamp(uAudioBoost + audioBass, 0.0, 1.0), 2.5);
  float angleMod = a + uTwist * log(max(r, 0.05)) + sin(t + r * 2.0);
  vec2 st = vec2(r * uDensity - cos(t), angleMod);

  float v = 0.0;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += sin(st.x * fi + t + sin(st.y * 1.5)) / fi;
    v += cos(st.y * fi - t * 0.7 + cos(st.x * 1.2)) / fi;
  }
  v = v * 0.5 + 0.5;
  v = pow(v, 1.4) * (1.0 + bassHit * 0.5);

  vec3 col;
  col.r = sin(v * 4.0 + t + hueShift * 6.28) * 0.5 + 0.5;
  col.g = sin(v * 4.0 + t + 2.094 + hueShift * 6.28) * 0.5 + 0.5;
  col.b = sin(v * 4.0 + t + 4.188 + hueShift * 6.28) * 0.5 + 0.5;
  col = pow(col, vec3(1.8)) * uIntensity;

  float core = smoothstep(0.08, 0.0, r) * 0.6;
  col += vec3(core);
  col *= smoothstep(1.5, 0.3, r);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
