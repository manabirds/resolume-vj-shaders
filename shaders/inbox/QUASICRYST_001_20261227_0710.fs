/*{
  "DESCRIPTION": "QUASICRYST v3 - 7-fold aperiodic quasicrystal interference lattice with iridescent ridge luminescence",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["QUASICRYST", "Sacred", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float sum = 0.0;

  for (int i = 0; i < 7; i++) {
    float a = float(i) * 3.14159265 / 7.0 + t * 0.12;
    vec2 dir = vec2(cos(a), sin(a));
    sum += cos(dot(uv, dir) * uScale + t * 1.15);
  }

  float v = sum / 7.0;
  float ridge = exp(-abs(v) * 14.0);
  float peak = pow(max(0.0, abs(v)), 2.2) * 1.8;
  vec3 col = pal(v * 0.65 + length(uv) * 0.22 + t * 0.07) * (ridge * 1.25 + peak);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
