/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "PENROSE: 5-fold aperiodic Penrose quasicrystal obsidian glass lattice with hexagonal sub-folding, diagonal luminous phase sweep, and golden-ratio ridges. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float cellHash(vec2 p) {
  p = fract(p * vec2(234.17, 789.43));
  p += dot(p, p + 31.7);
  return fract(p.x * p.y);
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float penroseWaves(vec2 p, float phaseDrift, out float contourDist, out float altSeam) {
  float sumW = 0.0;
  contourDist = 10.0;
  altSeam = 0.0;
  const int K_WAVES = 5;
  for (int k = 0; k < K_WAVES; k++) {
    float ang = 1.25663706144 * float(k);
    vec2 dir = vec2(cos(ang), sin(ang));
    float ph = dot(p, dir) + phaseDrift + 0.45 * float(k);
    float w = cos(ph);
    sumW += w;
    float fw = max(fwidth(ph), 0.01);
    float seam = abs(w) / fw;
    contourDist = min(contourDist, seam);
    altSeam += smoothstep(1.6, 0.0, abs(fract(ph * 0.15915494) - 0.5) / max(fw * 0.16, 0.005));
  }
  return sumW * 0.2;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float scaleDyn = uScale * (1.0 + 0.08 * bass);
  vec2 p = uv * scaleDyn;
  float phaseDrift = 0.65 * sin(loop8) + tMotion * 1.15 + med * 1.5;

  float contourDist, altSeam;
  float qField = penroseWaves(p, phaseDrift, contourDist, altSeam);

  vec2 hexP = vec2(p.x * 1.1547, p.y + p.x * 0.57735);
  vec2 hexId = floor(hexP);
  vec2 hexF = fract(hexP) - 0.5;
  float hexEdge = max(abs(hexF.x), abs(hexF.x * 0.5 + hexF.y * 0.8660254));
  float sparseCell = step(0.62, cellHash(hexId));

  float sweepCoord = dot(uv, vec2(0.83867, 0.54464));
  float sweepPos = 0.9 * sin(loop8 + tMotion * 0.4);
  float diagWave = exp(-pow(abs(sweepCoord - sweepPos), 1.5) * 7.5);

  vec3 obsidian = vec3(0.0196, 0.0275, 0.0706);
  vec3 electricCyan = vec3(0.0235, 0.7137, 0.8314);
  vec3 royalIndigo = vec3(0.3098, 0.2745, 0.8980);
  vec3 champagneGold = vec3(0.9608, 0.7686, 0.4118);

  float facetShade = 0.5 + 0.5 * qField;
  vec3 col = mix(obsidian, royalIndigo * 0.55, pow(max(facetShade, 0.0), 2.2));
  col += royalIndigo * 0.22 * sparseCell * smoothstep(0.38, 0.49, hexEdge);

  float primarySeam = smoothstep(1.35, 0.0, contourDist);
  float ridgeGlow = exp(-contourDist * 0.85) * 0.55 * uGlow;

  vec3 ridgeCol = mix(electricCyan, champagneGold, clamp(uGoldMix + 0.35 * bass, 0.0, 1.0));
  col += ridgeCol * (primarySeam * (0.9 + 0.9 * bass) + ridgeGlow);
  col += electricCyan * clamp(altSeam * 0.14, 0.0, 0.65) * (0.4 + 0.8 * high);
  col += mix(electricCyan, champagneGold, 0.6) * diagWave * (0.28 + 0.65 * primarySeam + 0.35 * uGlow);

  col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.5);
  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
