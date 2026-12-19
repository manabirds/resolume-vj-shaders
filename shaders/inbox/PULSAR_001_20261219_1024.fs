/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cosmic Pulsar Shockwaves & Beams (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float kick = pow(clamp(uAudioLow > 0.0 ? uAudioLow : audioBass, 0.0, 1.0), 2.5);

  float ringWave = sin(r * uRingFreq - t * 4.0);
  float rings = pow(max(ringWave, 0.0), 8.0) * exp(-r * 2.2);

  float rot = t * 1.0;
  float beam = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness);
  beam *= smoothstep(1.2, 0.05, r);

  float core = 0.012 / (r + 0.012);
  vec3 coreCol = vec3(0.9, 0.95, 1.0) * core * (1.0 + 2.5 * kick);
  vec3 beamCol = vec3(0.0, 0.7, 1.0) * beam * 2.0;
  vec3 ringCol = vec3(0.2, 0.9, 1.0) * rings * (1.2 + 1.5 * kick);

  vec3 col = coreCol + beamCol + ringCol;
  col = col / (col + vec3(1.0));

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
