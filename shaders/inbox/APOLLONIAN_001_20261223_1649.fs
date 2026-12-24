/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Apollonian gasket fractal with beat-synced inversion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float ang = loopProg * 6.2831853;
  vec2 tRot = vec2(cos(ang), sin(ang));
  
  vec2 p = uv * uScale;
  p = mat2(tRot.x, -tRot.y, tRot.y, tRot.x) * p;
  
  float bassKick = shapeAudio(max(uAudioLow, audioBass));
  float s = 1.0;
  float minD = 1e5;
  
  for (int i = 0; i < 8; i++) {
    p = abs(p - floor(p + 0.5)) - (0.5 + uFoldOffset * 0.2);
    float r2 = max(dot(p, p), 0.0001);
    float k = (1.25 + 0.2 * bassKick) / r2;
    p *= k;
    s *= k;
    float circleDist = abs(length(p) - 0.85) / s;
    minD = min(minD, circleDist);
  }
  
  float beam = uGlow / (minD * minD * 40.0 + uGlow);
  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colGold = vec3(1.0, 0.75, 0.15);
  vec3 col = mix(colCyan, colGold, sin(ang + length(uv) * 3.0) * 0.5 + 0.5) * beam * 1.5;
  col += vec3(0.9, 0.95, 1.0) * pow(beam, 3.0) * 0.8;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
