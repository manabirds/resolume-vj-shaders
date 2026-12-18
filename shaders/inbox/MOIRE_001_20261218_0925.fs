/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High contrast Moire interference laser pattern",
  "CREDIT": "Resolume Expert",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float fft = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);

  float r1 = length(uv - vec2(sin(t) * uOffset, cos(t) * uOffset * 0.5));
  float circWave = sin(r1 * uDensity - t * 2.0);

  float rotAngle = t * 0.5;
  mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
  vec2 rotUV = rot * uv;
  float lineGrid = sin(rotUV.x * uDensity);

  float interference = circWave * lineGrid;
  float beam = exp(-abs(interference) * (uSharpness + fft * 15.0));

  vec3 col = vec3(0.1, 0.8, 1.0) * beam * 1.5;
  col += vec3(0.9, 0.2, 0.8) * pow(beam, 3.0) * (1.0 + fft * 2.0);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
