/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Violent energy shockwaves detonate outward in jagged Mach-spike rings, splitting sharply into lagging red, green, and cyan dispersion bands as explosive expansion slows across pitch darkness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float jaggedHarmonics(float theta, float seed) {
  float h = sin(theta * 12.0 + seed) * 0.5;
  h += sin(theta * 24.0 - seed * 2.0) * 0.3;
  h += abs(sin(theta * 36.0 + seed * 3.0)) * 0.2;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float beatBlast = shapeAudio(uAudioLow) * 2.0;
  vec3 accumColor = vec3(0.0);
  const int MAX_WAVES = 4;

  for (int i = 0; i < MAX_WAVES; i++) {
    if (float(i) >= uWaves) continue;
    float fi = float(i);
    float phaseOff = fi * 0.28;
    float waveProg = fract(TIME * uSpeed * 0.4 + phaseOff);
    // Decelerating blast expansion
    float waveRadius = sqrt(waveProg) * 1.35;
    float waveFade = (1.0 - waveProg) * exp(-waveRadius * 1.5) * (1.0 + beatBlast);

    float spikes = jaggedHarmonics(theta, fi * 4.31) * uJaggedness * waveProg;

    // RGB separated dispersion annuluses
    float dR = abs(r - (waveRadius + spikes + uDispersion));
    float dG = abs(r - (waveRadius + spikes));
    float dB = abs(r - (waveRadius + spikes - uDispersion));

    float ringR = exp(-dR * 60.0);
    float ringG = exp(-dG * 60.0);
    float ringB = exp(-dB * 60.0);

    accumColor.r += ringR * waveFade * 1.8;
    accumColor.g += ringG * waveFade * 1.6;
    accumColor.b += ringB * waveFade * 2.2;
  }

  accumColor = accumColor / (1.0 + accumColor);
  float luma = max(accumColor.r, max(accumColor.g, accumColor.b));
  accumColor *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumColor, alpha);
}
