/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsl2rgb(float h, float s, float l) {
  vec3 rgb = clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return l + s * (rgb - 0.5) * (1.0 - abs(2.0 * l - 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioFFT + audioBass * 0.6, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed * 0.125, 1.0) * 6.2831853;

  vec2 center1 = vec2(-uOffset * sin(tLoop), 0.0);
  vec2 center2 = vec2(uOffset * sin(tLoop), 0.0);

  float d1 = length(uv - center1);
  float d2 = length(uv - center2);

  float wave1 = sin(d1 * (uDensity + audioKick * 8.0) - tLoop * 2.0);
  float wave2 = sin(d2 * (uDensity + audioKick * 8.0) + tLoop * 2.0);
  float moire = wave1 * wave2;

  float line = exp(-abs(moire) * uSharpness);
  vec3 col = hsl2rgb(fract(hueShift + d1 * 0.5 + tLoop * 0.1), 0.95, 0.6) * line;
  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
