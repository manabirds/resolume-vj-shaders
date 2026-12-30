/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dozens of hair-thin platinum-white and ice-cyan filament threads sweep diagonally across deep obsidian emptiness, undulating gently together like luminous silk caught in a laminar crosswind.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_THREADS = 16;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float midAudio = shapeAudio(uAudioMid) * 1.5 + shapeAudio(audioMed) * 1.2;
  float bassAudio = shapeAudio(uAudioLow) * 1.2 + shapeAudio(audioBass) * 1.0;

  vec3 col = vec3(0.0);
  float amp = uWaveAmp * (1.0 + midAudio * 0.6);

  for (int i = 0; i < NUM_THREADS; i++) {
    float fi = float(i);
    float pOffset = fi * uPhaseSpread;
    float strandY = (fi - 7.5) * 0.012;
    float wave = sin(uv.x * 2.8 + t * 2.0 + pOffset) * amp;
    wave += cos(uv.x * 5.2 - t * 1.5 + pOffset * 1.4) * (amp * 0.35);
    strandY += wave + (uv.x * 0.12 * uTwist);

    float dist = abs(uv.y - strandY);
    float filament = exp(-dist * 130.0) * 1.5;
    filament += exp(-dist * 22.0) * 0.25;

    vec3 threadCol = mix(vec3(0.85, 0.95, 1.0), vec3(0.2, 0.6, 0.95), fi / 16.0);
    col += threadCol * filament;
  }

  col *= (1.0 + bassAudio * 0.8) * uGlow;
  float edge = 0.5 * (RENDERSIZE.x / min(RENDERSIZE.x, RENDERSIZE.y));
  col *= smoothstep(edge, edge - 0.18, abs(uv.x));
  col *= smoothstep(0.48, 0.15, abs(uv.y));
  col = col / (1.0 + col);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
