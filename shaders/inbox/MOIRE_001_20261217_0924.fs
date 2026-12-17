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
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  vec2 center1 = vec2(sin(t) * uOffset, cos(t) * uOffset * 0.5);
  float r1 = length(uv - center1);
  float wave1 = sin(r1 * uDensity - t * 2.0);

  vec2 rotUV = rot(t * 0.4) * uv;
  float grid = sin(rotUV.x * uDensity + t);

  float audioBoost = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);
  float pattern = wave1 * grid;
  float beam = exp(-abs(pattern) * (uSharpness + audioBoost * 15.0));

  vec3 colorA = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.1, 0.5), 0.5 + 0.5 * sin(t + hueShift * 6.2831));
  vec3 colorB = mix(vec3(0.9, 0.9, 0.2), vec3(0.2, 0.5, 1.0), 0.5 + 0.5 * cos(t * 0.7));
  vec3 col = mix(colorA, colorB, clamp(r1 * 1.5, 0.0, 1.0)) * beam;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
