/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp anti-aliased LED matrix dots swell and vanish under cross-propagating interference waves, carving fluid Moiré patterns out of surrounding blackness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);

  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellGv = fract(gridUV) - 0.5;

  vec2 normPos = cellId / uGridScale;
  float w1 = sin(normPos.x * uWaveFreq * 6.283 + loopT);
  float w2 = cos(normPos.y * uWaveFreq * 5.12 - loopT * 1.3);
  float w3 = sin((normPos.x + normPos.y) * uWaveFreq * 3.8 + loopT * 0.8);
  float amp = (w1 + w2 + w3) / 3.0 * 0.5 + 0.5;
  amp = clamp(amp + kick * 0.35, 0.0, 1.0);

  float maxR = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float dist = length(cellGv);
  float dR = max(fwidth(dist), 0.001);
  float disk = smoothstep(maxR, maxR - dR * 1.5, dist);

  vec3 cyan = vec3(0.08, 0.88, 0.95);
  vec3 white = vec3(1.0, 1.0, 1.0);
  vec3 magenta = vec3(0.95, 0.15, 0.7);

  vec3 col = mix(cyan, magenta, amp);
  col = mix(col, white, pow(amp, 3.0) + kick * 0.5);
  col *= disk * (amp * 1.3 + 0.2);

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
