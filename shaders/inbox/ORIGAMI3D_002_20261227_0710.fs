/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami wall with analytical facet normal lighting, neon crease edges, and bilateral stepped architectural arch framing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME / 8.0);
  float loopPhase = 6.2831853 * loopT * max(floor(uSpeed * 2.0 + 0.5), 1.0);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  vec2 muv = vec2(abs(uv.x), uv.y);
  vec2 gp = muv * uCellScale;
  float rowId = floor(gp.y);
  float rowLocal = fract(gp.y);
  float zigShift = 0.35 * (abs(fract(gp.y * 0.5) * 2.0 - 1.0) * 2.0 - 1.0);
  float colCoord = gp.x + zigShift;
  float colId = floor(colCoord);
  float colLocal = fract(colCoord);

  float sx = (mod(colId, 2.0) < 0.5) ? 1.0 : -1.0;
  float sy = (mod(rowId, 2.0) < 0.5) ? 1.0 : -1.0;

  float foldWave = 0.65 + 0.35 * sin(loopPhase - length(muv) * 2.8 + colId * 0.35);
  float amp = uFoldDepth * foldWave * (1.0 + 0.75 * bass);
  vec3 N = normalize(vec3(sx * amp * 1.15, sy * amp * 0.85, 1.0));

  float lightAng = loopPhase + med * 2.4;
  vec3 L = normalize(vec3(cos(lightAng) * 0.9, sin(lightAng) * 0.7, 1.15));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);

  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(N, H), 0.0), 28.0);
  float rim = pow(clamp(1.0 - max(dot(N, V), 0.0), 0.0, 1.0), 2.2);

  float dX = min(colLocal, 1.0 - colLocal);
  float dY = min(rowLocal, 1.0 - rowLocal);
  float creaseDist = min(dX, dY);
  float aa = max(fwidth(creaseDist), 0.004);
  float creaseLine = smoothstep(0.045 + aa, 0.008, creaseDist);
  float mountainValley = mix(0.3, 1.0, step(0.5, mod(colId + rowId, 2.0)));

  float archTier = floor(muv.x * 6.0) / 6.0;
  float archMetric = max(muv.x, abs(muv.y) * 0.85 + 0.14 * archTier);
  float archFrame = smoothstep(0.34, 0.78, archMetric);
  float archRib = exp(-abs(archMetric - 0.11 * floor(archMetric * 9.0 + 0.5)) * 38.0) * archFrame;
  float sweepY = fract(loopT * 2.0 + archTier * 0.18) * 1.7 - 0.85;
  float edgeSweep = exp(-abs(muv.y - sweepY) * 15.0) * smoothstep(0.4, 0.72, muv.x);

  vec3 metalBase = mix(vec3(0.04, 0.06, 0.12), vec3(0.16, 0.24, 0.36), diff);
  vec3 specCol = vec3(0.75, 0.9, 1.0) * spec * 0.95 + vec3(0.35, 0.18, 0.75) * rim * 0.45;
  vec3 creaseCol = mix(vec3(0.05, 0.88, 1.0), vec3(1.0, 0.42, 0.22), mountainValley);
  vec3 sweepCol = mix(vec3(0.1, 0.82, 1.0), vec3(1.0, 0.75, 0.28), 0.5 + 0.5 * sin(loopPhase));

  vec3 col = metalBase + specCol;
  col += creaseCol * creaseLine * uCreaseGlow * (0.85 + 0.9 * high);
  col += sweepCol * (archRib * 0.65 + edgeSweep * 0.95) * (0.5 + 0.5 * uCreaseGlow);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
