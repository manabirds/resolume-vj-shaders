/*{
  "DESCRIPTION": "PRISMTIDE_001 - Full-bleed Layer 4 chromatic ocean caustics and spectral wave refraction v3 hero shader with overlapping tidal interference crests, subsurface dispersion bands, and shimmering foam sparkles",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PRISMTIDE", "L4", "hero"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.00, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uWaveCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorDeep", "TYPE": "color", "DEFAULT": [0.05, 0.32, 0.88, 1.0] },
    { "NAME": "uColorCrest", "TYPE": "color", "DEFAULT": [0.08, 0.96, 1.0, 1.0] },
    { "NAME": "uColorPrism", "TYPE": "color", "DEFAULT": [0.98, 0.28, 0.84, 1.0] }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.5);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float tideField(vec2 p, float t, float waveLimit) {
  float sum = 0.0;
  float totalW = 0.0;
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float activeMask = 1.0 - smoothstep(waveLimit - 0.5, waveLimit + 0.5, fi);
    float ang = fi * 0.5235988 + sin(t * 0.14 + fi * 1.1) * 0.35;
    vec2 dir = vec2(cos(ang), sin(ang));
    float freq = 2.6 + fi * 0.85;
    float phase = t * (0.95 + 0.18 * fi) + fi * 1.7;
    float w = exp(-fi * 0.18) * activeMask;
    sum += sin(dot(p, dir) * freq + phase + 0.45 * cos(dot(p, dir.yx) * 1.8 - t * 0.6)) * w;
    totalW += w;
  }
  return sum / max(totalW, 0.001);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  float beat = 1.0 + 0.22 * uAudioLow;
  float waveLimit = clamp(uWaveCount, 3.0, 10.0);
  vec2 p = rot2(sin(t * 0.11) * 0.16) * (uv * uScale);


  // Chromatic dispersion offsets for spectral tidal refraction
  float disp = uDispersion * (0.85 + 0.45 * uAudioMid);
  vec2 shiftR = vec2(disp, -disp * 0.5) * 0.22;
  vec2 shiftB = vec2(-disp, disp * 0.5) * 0.22;


  float fR = tideField(p + shiftR, t, waveLimit);
  float fG = tideField(p, t, waveLimit);
  float fB = tideField(p + shiftB, t, waveLimit);


  // Exponential crest and caustic filament highlighting (no Reinhard)
  float crestR = exp(-abs(fR - 0.22) * 7.2);
  float crestG = exp(-abs(fG - 0.22) * 7.2);
  float crestB = exp(-abs(fB - 0.22) * 7.2);


  float ridgeR = exp(-abs(fR + 0.35) * 11.5);
  float ridgeG = exp(-abs(fG + 0.35) * 11.5);
  float ridgeB = exp(-abs(fB + 0.35) * 11.5);


  // Full-bleed luminous ocean base so 16:9 corners stay bright and detailed
  float baseSwell = 0.5 + 0.5 * fG;
  vec3 col = mix(uColorDeep.rgb, uColorCrest.rgb, baseSwell * 0.55) * (0.28 + 0.16 * beat);
  col += uColorPrism.rgb * (0.14 * (0.5 + 0.5 * sin(p.x * 2.4 - p.y * 2.1 + t * 0.55)));


  // Spectral wave crests
  vec3 crestCol = vec3(crestR, crestG, crestB);
  vec3 ridgeCol = vec3(ridgeR, ridgeG, ridgeB);
  col += crestCol * mix(uColorCrest.rgb, vec3(1.0), 0.35) * (1.25 + 0.40 * uAudioLow);
  col += ridgeCol * mix(uColorPrism.rgb, uColorCrest.rgb, 0.45) * (0.95 + 0.35 * uAudioMid);


  // Fine shimmering foam sparkles across full frame
  vec2 cellCoord = p * 9.0 + vec2(t * 0.18, t * 0.12);
  vec2 cid = floor(cellCoord);
  vec2 clf = fract(cellCoord) - 0.5;
  float cr = hash21(cid);
  float crestGate = smoothstep(0.10, 0.55, fG);
  float sparkleMask = step(0.76, cr) * (1.0 - smoothstep(0.06, 0.24, length(clf)));
  float twinkle = 0.5 + 0.5 * sin(t * 5.8 + cr * 41.0);
  float glint = exp(-length(clf) * 26.0) * sparkleMask * crestGate * twinkle;
  col += mix(vec3(1.0), uColorCrest.rgb, 0.30) * glint * (1.1 + 0.8 * uAudioHigh);


  // Final v3 exponential tone mapping (no Reinhard, no edge darkening)
  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}