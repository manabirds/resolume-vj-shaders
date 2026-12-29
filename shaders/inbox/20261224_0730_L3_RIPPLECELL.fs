/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Single-pass multi-source squared-amplitude standing-wave interference quantized onto a diamond-square lattice.",
  "CREDIT": "vj-workspace auto patch Batch 21",
  "ISFVSN": "2.0",
  "CATEGORIES": ["RIPPLECELL", "ABSTRACT", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 acesApprox(vec3 x) {
  const float a = 2.51;
  const float b = 0.03;
  const float c = 2.43;
  const float d = 0.59;
  const float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * TAU);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;

  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 1.0), 2.0) * uAudioGain;

  // Rotating diamond-square lattice coordinates
  float rot = t * 0.18 + 0.78539816;
  float cr = cos(rot);
  float sr = sin(rot);
  mat2 rotMat = mat2(cr, -sr, sr, cr);
  mat2 invRotMat = mat2(cr, sr, -sr, cr);
  vec2 gridUv = (rotMat * uv) * uScale;
  vec2 cellId = floor(gridUv);
  vec2 cellLocal = fract(gridUv) - 0.5;
  vec2 sampleUv = invRotMat * ((cellId + 0.5) / uScale);

  // Sum 5 symmetric moving wave sources (constant loop)
  float waveSum = 0.0;
  float orbitR = 0.32 + 0.14 * bassEnv;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * (TAU / 5.0) + t * 0.55;
    vec2 src = vec2(cos(ang), sin(ang)) * orbitR;
    float d = length(sampleUv - src);
    waveSum += sin(d * 24.0 - t * 4.5);
  }
  waveSum /= 5.0;

  // Squared amplitude so cancellation nodes fall cleanly to pure black
  float sqAmp = waveSum * waveSum;

  // Anti-aliased diamond-square cell border and collapse factor
  float cellDist = max(abs(cellLocal.x), abs(cellLocal.y));
  float collapse = clamp(uCellCollapse * (0.65 + 0.35 * sqAmp) + midEnv * 0.25, 0.08, 0.98);
  float halfBox = 0.46 * collapse;
  float edgeDist = abs(cellDist - halfBox);
  float aa = max(fwidth(cellDist), 0.002);
  float border = 1.0 - smoothstep(0.0, aa * 2.0, edgeDist);
  float fill = (1.0 - smoothstep(halfBox - aa, halfBox + aa, cellDist)) * sqAmp * 1.4;

  // Chromatic cyan/magenta fringe driven by high frequencies
  float fringe = 0.08 * highEnv;
  vec3 cCyan = vec3(0.08, 0.88, 1.0);
  vec3 cMag = vec3(0.96, 0.18, 0.88);
  vec3 cellCol = mix(cCyan, cMag, clamp(sqAmp * 2.2 + fringe, 0.0, 1.0));
  vec3 col = cellCol * (fill + border * (0.45 + 0.55 * sqAmp)) * uGlow;

  // Edge vignette fade so background remains strictly transparent
  float edgeFade = 1.0 - smoothstep(0.62, 0.98, length(uv));
  col = acesApprox(col * edgeFade);

  float alpha = layer3Alpha(col, 0.02, 0.08) * edgeFade;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
