/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Layer 3 transparent Club Neon Laser Fan & Pulsing Shockwave Ring overlay (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["NEON", "LASER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sweep Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uGlowGain", "LABEL": "Laser Gain", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;


  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.08, 0.98, 1.55);
  vec3 magenta = vec3(1.52, 0.12, 0.78);
  vec3 lime = vec3(0.32, 1.50, 0.24);


  // Sweeping laser beams
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float ang = sin(t * (0.9 + fi * 0.18) + fi * 1.1) * 1.45;
    float beam = exp(-abs(sin(a - ang)) * r * 36.0);
    vec3 bc = i < 2 ? cyan : (i < 4 ? magenta : lime);
    col += bc * beam * (0.48 + uAudioHigh * 0.72) * uGlowGain;
  }


  // Concentric neon shockwave rings
  for (int j = 0; j < 3; j++) {
    float fj = float(j);
    float phase = fract(t * 0.45 + fj / 3.0);
    float ringR = 0.12 + phase * 1.25;
    float ring = exp(-abs(r - ringR) * 32.0) * (1.0 - phase);
    col += mix(cyan, magenta, fj * 0.45) * ring * (0.75 + uAudioBass * 0.85) * uGlowGain;
  }


  col = 1.0 - exp(-col * 1.28);
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.22, luma);


  gl_FragColor = vec4(col, alpha);
}
