/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Rotating pulsar with shockwave rings [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float ringWave = sin(r * uRingFreq - t * 4.0);
  float rings = pow(max(ringWave, 0.0), 8.0) * exp(-r * 3.5);

  float beams = pow(abs(cos((theta - t) * uBeamCount)), uBeamTightness) * exp(-r * 2.0);
  float core = 0.018 / (r + 0.005);

  float kick = shapeAudio(uAudioLow) * 1.5;
  rings *= (1.0 + kick);
  core *= (1.0 + kick * 0.8);

  vec3 col = vec3(0.1, 0.55, 1.0) * rings * 2.0;
  col += vec3(0.85, 0.95, 1.0) * beams * 2.2;
  col += vec3(1.0, 0.7, 0.95) * core * 0.45;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
