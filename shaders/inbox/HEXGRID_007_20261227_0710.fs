/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal energy-wave grid with segmented DMX-style perimeter chase, quantized cell phase hash, and multi-layer core-halo bloom.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexSDF(vec2 p) {
  vec2 ap = abs(p);
  return max(dot(ap, normalize(vec2(1.0, 1.73205))), ap.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME / 8.0);
  float loopPhase = 6.2831853 * loopT * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float midDrive = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 p = uv * uScale;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 localHex = (dot(a, a) < dot(b, b)) ? a : b;
  vec2 cellId = p - localHex;

  float cellHash = fract(sin(dot(cellId, vec2(127.1, 311.7))) * 43758.5453);
  float quantHash = floor(cellHash * 8.0) / 8.0;
  float borderDist = abs(hexSDF(localHex) - (0.5 - uEdgeWidth * 0.5));

  float cellAngle = atan(localHex.y, localHex.x) + 3.1415926;
  float dmxSeg = floor(cellAngle * 6.0 / 6.2831853) / 6.0;
  float dmxChase = pow(0.5 + 0.5 * sin((dmxSeg + quantHash) * 6.2831853 - loopPhase * 2.0), 5.0);

  float radialWave = 0.5 + 0.5 * sin(length(cellId) * 0.85 - loopPhase * 2.0);
  float diagWave = 0.5 + 0.5 * sin((cellId.x + cellId.y) * 0.7 - loopPhase * 2.0);
  float waveMix = mix(radialWave, diagWave, uWaveMode);
  float waveGate = pow(waveMix, 3.0);

  float coreBloom = exp(-borderDist * (28.0 / max(uEdgeWidth * 18.0, 0.25)));
  float haloBloom = exp(-borderDist * 9.5) * 0.42;
  float cellFlash = smoothstep(0.45, 0.05, hexSDF(localHex)) * pow(cellHash, 2.0) * midDrive * 0.9;

  vec3 cyan = vec3(0.08, 0.88, 1.0);
  vec3 iceBlue = vec3(0.35, 0.65, 1.0);
  vec3 magenta = vec3(0.95, 0.22, 0.86);
  vec3 waveCol = mix(mix(iceBlue, cyan, waveMix), magenta, dmxChase * 0.65 + midDrive * 0.35);

  vec3 col = waveCol * (coreBloom * (0.45 + 0.95 * waveGate + 0.85 * dmxChase) + haloBloom * waveGate);
  col += mix(cyan, vec3(1.0), 0.5) * cellFlash;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float rawAlpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  float alpha = uAlphaMode ? rawAlpha : 1.0;
  gl_FragColor = vec4(col, alpha);
}
