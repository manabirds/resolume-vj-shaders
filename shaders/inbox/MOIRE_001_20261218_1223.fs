/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));

  float audio = pow(clamp(max(uAudioFFT, audioHigh), 0.0, 1.0), 2.5);
  vec2 centerA = tCirc * uOffset * 0.4;
  vec2 centerB = -tCirc * uOffset * 0.4;

  float d1 = length(uv - centerA);
  float d2 = length(uv - centerB);

  float rotA = t * 0.25;
  mat2 rotMat = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
  vec2 uvRot = rotMat * uv;

  float wave1 = sin(d1 * uDensity - t * 2.0);
  float wave2 = sin(d2 * uDensity + t * 2.0);
  float gridLine = sin(uvRot.x * (uDensity * 0.8) + uvRot.y * (uDensity * 0.3));

  float interference = (wave1 + wave2) * 0.5 + gridLine * 0.5;
  float sharpness = uSharpness + audio * 15.0;
  float line = exp(-abs(interference) * sharpness);
  line = smoothstep(0.05, 0.95, line / (fwidth(interference) * sharpness * 0.4 + 1.0));

  vec3 colA = vec3(0.0, 0.9, 1.0);
  vec3 colB = vec3(1.0, 0.1, 0.6);
  vec3 col = mix(colA, colB, 0.5 + 0.5 * sin(d1 * 6.0 + hueShift * 6.28318));
  col *= line * 1.5;
  col += vec3(0.9, 0.95, 1.0) * pow(line, 4.0) * 0.8;

  float luma = max(col.r, max(col.g, col.b));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.08, luma));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
