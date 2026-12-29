/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh, glowing diffraction lattice nodes, and 3D perspective Bravais-axis wireframe.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat3 rot3D(float ax, float ay, float az) {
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

vec3 crystalHue(float idx) {
  vec3 a = vec3(0.18, 0.88, 1.0);
  vec3 b = vec3(0.95, 0.72, 0.24);
  vec3 c = vec3(0.78, 0.32, 1.0);
  float w = 0.5 + 0.5 * sin(idx);
  return mix(mix(a, b, w), c, 0.5 + 0.5 * cos(idx * 1.618));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float breathScale = uScale * (1.0 + 0.14 * sin(animAng) + 0.18 * bassEnv);
  vec2 qUv = uv * breathScale;

  float waveSum = 0.0;
  float dualRidge = 0.0;
  float phasonBase = uPhasonShift + midEnv * 1.45;

  const int N_WAVES = 6;
  for (int k = 0; k < N_WAVES; k++) {
    float fk = float(k);
    float angle = fk * (PI / float(N_WAVES)) + 0.12 * sin(animAng);
    vec2 dir = vec2(cos(angle), sin(angle));
    float phason = phasonBase * cos(fk * 2.094395 + animAng);
    float wVal = cos(dot(qUv, dir) * PI + phason);
    waveSum += wVal;
    float fwW = max(fwidth(wVal), 0.01);
    dualRidge += smoothstep(0.11 + fwW, 0.008, abs(wVal));
  }

  float normSum = waveSum / float(N_WAVES);
  float fwSum = max(fwidth(normSum), 0.008);
  float contour = smoothstep(0.08 + fwSum, 0.004, abs(normSum));
  float starNode = pow(clamp(abs(normSum), 0.0, 1.0), 5.5) * (1.0 + 1.4 * highEnv);

  vec3 latticeCol = crystalHue(normSum * 5.0 + animAng) * (contour * 0.95 + dualRidge * 0.16);
  vec3 nodeCol = mix(vec3(1.0, 0.88, 0.55), vec3(0.55, 0.95, 1.0), 0.5 + 0.5 * cos(animAng + length(uv) * 4.0));
  vec3 col = latticeCol * uGlow + nodeCol * starNode * uNodeGain * uGlow;

  mat3 bravaisMat = rot3D(0.48 * sin(animAng), animAng, 0.36 * cos(animAng));
  float cageRails = 0.0;
  float cageHotspots = 0.0;

  const int N_DODEC = 12;
  for (int i = 0; i < N_DODEC; i++) {
    float fi = float(i);
    float a0 = fi * TAU / float(N_DODEC);
    float a1 = (fi + 1.0) * TAU / float(N_DODEC);
    float a5 = (fi + 5.0) * TAU / float(N_DODEC);

    float rad = 0.58 + 0.05 * bassEnv;
    float z0 = 0.18 * sin(fi * 3.0 + animAng);
    float z1 = 0.18 * sin((fi + 1.0) * 3.0 + animAng);

    vec3 p0 = bravaisMat * vec3(rad * cos(a0), rad * sin(a0), z0);
    vec3 p1 = bravaisMat * vec3(rad * cos(a1), rad * sin(a1), z1);
    vec3 p5 = bravaisMat * vec3(rad * 0.65 * cos(a5), rad * 0.65 * sin(a5), -z0);

    float camZ0 = 2.7 + p0.z;
    float camZ1 = 2.7 + p1.z;
    float camZ5 = 2.7 + p5.z;

    vec2 s0 = p0.xy * (2.25 / max(camZ0, 0.6));
    vec2 s1 = p1.xy * (2.25 / max(camZ1, 0.6));
    vec2 s5 = p5.xy * (2.25 / max(camZ5, 0.6));

    float atten0 = 1.55 / (1.0 + 0.4 * camZ0);
    float atten5 = 1.55 / (1.0 + 0.4 * camZ5);

    float dRim = segDist(uv, s0, s1);
    float dChord = segDist(uv, s0, s5);
    cageRails += smoothstep(0.0042 + fwidth(dRim), 0.0006, dRim) * atten0;
    cageRails += smoothstep(0.003 + fwidth(dChord), 0.0006, dChord) * atten5 * 0.45;

    float dwell = pow(0.5 + 0.5 * sin(animAng * 2.0 - fi * 0.5236), 3.5);
    cageHotspots += exp(-length(uv - s0) * 44.0) * (0.35 + 1.15 * dwell) * atten0;
  }

  col += vec3(0.32, 0.88, 1.0) * cageRails * 0.45 * uGlow;
  col += vec3(1.0, 0.9, 0.65) * cageHotspots * uNodeGain * (0.5 + 0.7 * highEnv);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
