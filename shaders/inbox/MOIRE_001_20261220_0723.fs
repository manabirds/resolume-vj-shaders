/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric Circular Laser Moire",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float fftPulse = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);

  vec2 c1 = vec2(cos(t) * uOffset, sin(t) * uOffset * 0.6);
  vec2 c2 = -c1;

  float r1 = length(uv - c1);
  float r2 = length(uv - c2);

  float w1 = sin(r1 * uDensity - t * 2.0);
  float w2 = sin(r2 * uDensity + t * 2.0);
  float moire = w1 * w2;

  float beam = exp(-abs(moire) * uSharpness);
  beam *= (1.0 + fftPulse * 1.5);

  vec3 col1 = vec3(0.0, 0.8, 1.0);
  vec3 col2 = vec3(0.9, 0.1, 0.6);
  vec3 col = mix(col1, col2, fract(r1 * 2.0 + hueShift)) * beam;

  float edge = smoothstep(1.3, 0.3, length(uv));
  col *= edge;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
