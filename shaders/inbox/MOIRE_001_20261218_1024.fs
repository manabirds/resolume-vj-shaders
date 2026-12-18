/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audio = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);

  vec2 c1 = vec2(-uOffset * sin(t), 0.0);
  vec2 c2 = vec2(uOffset * sin(t), 0.0);
  float r1 = length(uv - c1);
  float r2 = length(uv - c2);

  float ang = t * 0.5;
  mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
  vec2 rotUv = rot * uv;

  float wave1 = sin(r1 * uDensity - t * 3.0);
  float wave2 = sin(r2 * uDensity + t * 2.0);
  float grid = sin(rotUv.y * (uDensity * 0.75));

  float pattern = (wave1 + wave2 + grid) / 3.0;
  float laser = exp(-abs(pattern) * uSharpness);
  laser = smoothstep(0.0, 1.0, laser);

  vec3 colA = vec3(0.0, 0.9, 1.0);
  vec3 colB = vec3(1.0, 0.1, 0.6);
  vec3 col = mix(colA, colB, 0.5 + 0.5 * sin(t + r1 * 4.0)) * laser * (1.2 + audio * 1.5);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
