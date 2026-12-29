/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "CRT phosphor oscilloscope ring morphing between circle and N-point star with hexagonal lattice outer halo and center safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float cellHash(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float hexEdgeDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

float scopeShapeSDF(vec2 p, float nPts, float morph, float baseRad, float rot) {
  float r = length(p);
  float a = atan(p.y, p.x) + rot;
  float sector = 6.2831853 / nPts;
  float foldA = mod(a + sector * 0.5, sector) - sector * 0.5;
  float starRad = baseRad * (0.76 + 0.24 * cos(foldA * nPts * 0.65));
  float targetR = mix(baseRad, starRad, morph);
  return abs(r - targetR);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float spin = TIME * uSpeed * 0.78539816339;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float rUV = length(uv);
  float centerMask = smoothstep(safeGap, safeGap + 0.05, rUV);

  float nPts = floor(uPoints + 0.5);
  float morphEnv = clamp(uMorph + bass * 0.35 + 0.15 * sin(loopPhase), 0.0, 1.0);
  vec3 amberGold = vec3(1.0, 0.702, 0.278);
  vec3 elecCyan = vec3(0.133, 0.827, 0.933);

  vec3 scopeCol = vec3(0.0);
  const int ECHOES = 4;
  for (int i = 0; i < ECHOES; i++) {
    float fi = float(i);
    float decay = exp(-fi * 0.55);
    float echoRot = spin * 0.45 - fi * (0.14 + med * 0.18) + loopPhase * 0.5;
    float echoRad = safeGap + 0.14 + fi * 0.042 + 0.03 * bass;
    float d = scopeShapeSDF(uv, nPts, morphEnv, echoRad, echoRot);
    float aa = max(fwidth(d), 1e-4);
    float line = smoothstep(0.009 + aa, max(0.002 - aa, 0.0), d);
    float halo = exp(-d * 62.0);
    vec3 traceHue = mix(amberGold, elecCyan, fi / float(ECHOES - 1));
    scopeCol += traceHue * (line * 1.45 + halo * 0.45) * decay;
  }

  vec2 hexScale = uv * 8.5;
  vec2 rVec = vec2(1.0, 1.7320508);
  vec2 h = rVec * 0.5;
  vec2 aGrid = mod(hexScale, rVec) - h;
  vec2 bGrid = mod(hexScale - h, rVec) - h;
  vec2 gv = (dot(aGrid, aGrid) < dot(bGrid, bGrid)) ? aGrid : bGrid;
  vec2 hexID = floor(hexScale - gv + 0.5);

  float sparsity = smoothstep(0.45, 0.78, cellHash(hexID));
  float hexWire = smoothstep(0.44, 0.49, hexEdgeDist(gv));
  float diagWave = pow(0.5 + 0.5 * sin(dot(uv, vec2(0.7071, 0.7071)) * 7.5 - loopPhase * 2.0), 3.0);
  vec3 hexCol = mix(elecCyan, amberGold, diagWave) * hexWire * sparsity * (0.25 + diagWave * 0.95 + high * 0.8);

  float outerFade = smoothstep(1.0, 0.65, rUV);
  vec3 col = (scopeCol + hexCol * 0.48) * centerMask * outerFade * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
