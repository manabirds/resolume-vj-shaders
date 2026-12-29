/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-source squared-amplitude standing-wave field on a 3D perspective diamond-square wireframe lattice [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 ripRot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float standingWave5(vec2 p, float ph, float bassExp) {
  float sumAmp = 0.0;
  const int SOURCES = 5;
  for (int i = 0; i < SOURCES; i++) {
    float ang = float(i) * 1.25663706 + ph * 0.5;
    float rad = 0.58 + 0.28 * bassExp + 0.12 * sin(ph + float(i));
    vec2 src = vec2(cos(ang), sin(ang)) * rad;
    float dist = length(p - src);
    sumAmp += sin(dist * 16.0 - ph * 2.0);
  }
  float norm = sumAmp / float(SOURCES);
  return norm * norm;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float spin = TIME * uSpeed * 0.78539816339;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  vec3 ro = vec3(0.0, -1.25, 1.38);
  vec3 rd = normalize(vec3(uv, -1.32));
  float pitch = 0.42 + 0.08 * sin(loopPhase);
  rd.yz = ripRot(pitch) * rd.yz;
  rd.xy = ripRot(0.25 * sin(loopPhase) + spin * 0.2) * rd.xy;

  float hitT = -ro.z / min(rd.z, -0.18);
  vec2 planeP = ro.xy + rd.xy * hitT;
  float depthAtten = exp(-hitT * 0.34);

  vec2 diamondUV = ripRot(0.78539816 + spin * 0.15) * planeP * uScale;
  vec2 cellID = floor(diamondUV);
  vec2 cellCenter = (cellID + 0.5) / uScale;
  vec2 worldCell = ripRot(-(0.78539816 + spin * 0.15)) * cellCenter;

  float cellEnergy = standingWave5(worldCell, loopPhase + spin * 0.4, bass);
  float rawEnergy = standingWave5(planeP, loopPhase + spin * 0.4, bass);
  float collapse = clamp(uCellCollapse + med * 0.35, 0.0, 1.0);
  float quantEnergy = mix(rawEnergy, cellEnergy, collapse);

  vec2 fGrid = abs(fract(diamondUV) - 0.5);
  float edgeDist = 0.5 - max(fGrid.x, fGrid.y);
  float gridAA = max(fwidth(edgeDist), 1e-4);
  float railMask = smoothstep(0.08 + gridAA, max(0.02 - gridAA, 0.0), edgeDist);

  float vertexDist = length(fract(diamondUV + 0.5) - 0.5);
  float vertexHotspot = exp(-vertexDist * 11.0) * (0.4 + quantEnergy * 1.4);

  vec3 cyan = vec3(0.08, 0.92, 1.0);
  vec3 magenta = vec3(0.98, 0.22, 0.85);
  float fringe = 0.5 + 0.5 * sin(quantEnergy * 9.0 + high * 4.0 + loopPhase);
  vec3 railCol = mix(cyan, magenta, fringe) * (railMask * (0.35 + quantEnergy * 1.55) + vertexHotspot * 1.25);

  float safeGap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(safeGap, safeGap + 0.07, length(uv));
  float vignette = smoothstep(1.08, 0.45, length(uv));
  vec3 col = railCol * depthAtten * centerMask * vignette * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
