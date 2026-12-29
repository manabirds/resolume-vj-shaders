/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami architectural wall with analytical facet normal lighting, glowing mountain/valley creases, and 3D perspective rigging wireframe.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat3 rotCam(float ax, float ay, float az) {
  float cx = cos(ax), sx = sin(ax);
  float cy = cos(ay), sy = sin(ay);
  float cz = cos(az), sz = sin(az);
  return mat3(cy * cz, -cy * sz, sy,
              cx * sz + sx * sy * cz, cx * cz - sx * sy * sz, -sx * cy,
              sx * sz - cx * sy * cz, sx * cz + cx * sy * sz, cx * cy);
}

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float foldAmp = uFoldDepth * (0.75 + 0.45 * sin(animAng + uv.x * 2.2) + 0.65 * bassEnv);
  vec2 gridUv = uv * uCellScale;

  float rowIdx = floor(gridUv.y);
  float rowParity = mod(rowIdx, 2.0) * 2.0 - 1.0;
  float rowLocalY = fract(gridUv.y) - 0.5;

  float zigzagShear = 0.38 * rowParity * rowLocalY;
  float xSheared = gridUv.x + zigzagShear;
  float colIdx = floor(xSheared);
  float colParity = mod(colIdx, 2.0) * 2.0 - 1.0;
  float colLocalX = fract(xSheared) - 0.5;

  float diagCrease = abs(abs(colLocalX) - 0.5);
  float horizCrease = abs(abs(rowLocalY) - 0.5);
  float midSpine = abs(colLocalX);

  float waveMod = 0.6 + 0.4 * sin(animAng * 2.0 - (colIdx * 0.45 + rowIdx * 0.35));
  vec3 facetNormal = normalize(vec3(
    colParity * foldAmp * 1.15 * waveMod,
    rowParity * colParity * foldAmp * 0.52 * waveMod,
    1.0
  ));

  float lightAz = animAng + midEnv * 1.8;
  vec3 lightPos = vec3(1.4 * cos(lightAz), 1.1 * sin(lightAz), 1.8);
  vec3 fragPos = vec3(uv, 0.0);
  vec3 lDir = normalize(lightPos - fragPos);
  vec3 vDir = normalize(vec3(-uv * 0.4, 1.0));
  vec3 hVec = normalize(lDir + vDir);

  float diff = max(dot(facetNormal, lDir), 0.0);
  float spec = pow(max(dot(facetNormal, hVec), 0.0), 28.0);
  float fresnel = pow(1.0 - max(dot(facetNormal, vDir), 0.0), 3.0);

  vec3 metalBase = mix(vec3(0.035, 0.048, 0.075), vec3(0.11, 0.14, 0.21), 0.5 + 0.5 * colParity * rowParity);
  vec3 col = metalBase * (0.35 + 1.15 * diff) + vec3(0.45, 0.72, 1.0) * spec * 0.85 + vec3(0.18, 0.45, 0.85) * fresnel * 0.45;

  float fwD = max(fwidth(diagCrease), 0.004);
  float fwH = max(fwidth(horizCrease), 0.004);
  float fwM = max(fwidth(midSpine), 0.004);

  float mountainLine = smoothstep(0.025 + fwD, 0.002, diagCrease) + smoothstep(0.022 + fwH, 0.002, horizCrease);
  float valleyLine = smoothstep(0.018 + fwM, 0.002, midSpine);

  vec3 mountainCol = mix(vec3(0.12, 0.92, 1.0), vec3(1.0, 0.52, 0.18), 0.5 + 0.5 * sin(animAng + colIdx * 0.4));
  vec3 valleyCol = vec3(0.55, 0.28, 1.0);
  col += (mountainCol * mountainLine + valleyCol * valleyLine * 0.75) * uCreaseGlow * (0.75 + 0.9 * highEnv);

  mat3 rigCam = rotCam(0.32 * sin(animAng), animAng * 0.5, 0.22 * cos(animAng));
  float rigRail = 0.0;
  float rigVertex = 0.0;

  const int N_TRUSS = 6;
  for (int i = 0; i < N_TRUSS; i++) {
    float fi = float(i);
    float ang0 = fi * TAU / float(N_TRUSS);
    float ang1 = (fi + 1.0) * TAU / float(N_TRUSS);
    float rad = 0.52 + 0.08 * sin(animAng + fi);

    vec3 a = rigCam * vec3(rad * cos(ang0), rad * 0.68 * sin(ang0), 0.18 * cos(fi * 2.0 + animAng));
    vec3 b = rigCam * vec3(rad * cos(ang1), rad * 0.68 * sin(ang1), 0.18 * cos((fi + 1.0) * 2.0 + animAng));
    vec3 c = rigCam * vec3(0.0, 0.0, 0.28 * sin(animAng));

    float za = 2.6 + a.z;
    float zb = 2.6 + b.z;
    float zc = 2.6 + c.z;

    vec2 pa = a.xy * (2.1 / max(za, 0.6));
    vec2 pb = b.xy * (2.1 / max(zb, 0.6));
    vec2 pc = c.xy * (2.1 / max(zc, 0.6));

    float atten = 1.4 / (1.0 + 0.4 * za);
    float dRim = segDist(uv, pa, pb);
    float dSpoke = segDist(uv, pa, pc);

    rigRail += smoothstep(0.0045 + fwidth(dRim), 0.0006, dRim) * atten;
    rigRail += smoothstep(0.0032 + fwidth(dSpoke), 0.0006, dSpoke) * atten * 0.55;

    float dwell = pow(0.5 + 0.5 * cos(animAng * 2.0 - fi * 1.047), 3.0);
    rigVertex += exp(-length(uv - pa) * 40.0) * (0.4 + 1.1 * dwell) * atten;
  }

  col += vec3(0.35, 0.95, 0.92) * rigRail * (0.35 + 0.5 * uCreaseGlow);
  col += vec3(1.0, 0.85, 0.55) * rigVertex * (0.5 + 0.8 * highEnv);

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
