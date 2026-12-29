/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Acoustic cavitation sonoluminescence fluid chamber with collapsing shockwave shells, incandescent star-like plasma core, polar micro-filaments, and 3D transducer wireframe.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 41.23);
  return fract(p.x * p.y);
}

float valueNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float polarFbm(vec2 p) {
  float sum = 0.0;
  float amp = 0.5;
  mat2 m = mat2(0.8, -0.6, 0.6, 0.8);
  const int OCT = 4;
  for (int i = 0; i < OCT; i++) {
    sum += amp * valueNoise(p);
    p = m * p * 2.05;
    amp *= 0.5;
  }
  return sum;
}

mat3 rotMatrix3(float rx, float ry, float rz) {
  float cx = cos(rx), sx = sin(rx);
  float cy = cos(ry), sy = sin(ry);
  float cz = cos(rz), sz = sin(rz);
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
  vec2 p = uv / max(uScale, 0.25);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float r = length(p);
  float theta = atan(p.y, p.x);

  float collapseCycle = pow(0.5 + 0.5 * sin(animAng * 2.0 - 0.5), 3.0);
  float bubbleR = mix(0.24, 0.13, collapseCycle) * (1.0 + 0.25 * bassEnv);

  vec3 chamberBg = mix(vec3(0.012, 0.022, 0.055), vec3(0.004, 0.008, 0.022), smoothstep(0.0, 0.85, r));
  vec3 col = chamberBg;

  float shockWave = sin(r * uShockFreq - animAng * 4.0 - midEnv * 3.0);
  float shockRing = pow(max(0.0, shockWave), 6.0) * exp(-abs(r - bubbleR) * 3.8);
  vec3 shockRgb = vec3(
    pow(max(0.0, sin((r + 0.012) * uShockFreq - animAng * 4.0)), 6.0),
    shockRing,
    pow(max(0.0, sin((r - 0.012) * uShockFreq - animAng * 4.0)), 6.0)
  ) * exp(-abs(r - bubbleR) * 2.4);
  col += shockRgb * vec3(0.32, 0.72, 1.1) * (0.5 + 0.8 * midEnv) * uGlow;

  float wallDist = abs(r - bubbleR);
  float fwWall = max(fwidth(wallDist), 0.002);
  float fresnelRim = smoothstep(0.022 + fwWall, 0.001, wallDist) * (0.7 + 0.6 * cos(theta * 2.0 + animAng));
  float innerRefract = exp(-wallDist * 28.0) * smoothstep(bubbleR * 0.4, bubbleR, r);
  col += vec3(0.25, 0.82, 1.0) * (fresnelRim * 1.1 + innerRefract * 0.55) * uGlow;

  vec2 polarCoord = vec2(log(max(r, 0.015)) * 2.5 - animAng * 0.5, theta * 3.0 / PI);
  float filamentNoise = polarFbm(polarCoord * 2.2 + vec2(0.0, animAng * 0.25));
  float starRays = pow(0.5 + 0.5 * cos(theta * 6.0 + filamentNoise * 4.2 + animAng), 4.0);
  float tendrils = pow(clamp(filamentNoise, 0.0, 1.0), 2.4) * (0.45 + 0.85 * starRays) * exp(-r * 6.2);
  float flashCore = exp(-r * (14.0 - 5.5 * collapseCycle)) * (0.75 + 1.45 * collapseCycle + 1.2 * bassEnv);

  vec3 plasmaPalette = mix(vec3(0.35, 0.65, 1.0), vec3(1.0, 0.82, 0.62), clamp(flashCore * 0.8, 0.0, 1.0));
  col += plasmaPalette * (flashCore + tendrils * (1.2 + 1.5 * highEnv)) * uPlasmaGain * uGlow;

  mat3 camMat = rotMatrix3(0.55 + 0.2 * sin(animAng), animAng, 0.35 * cos(animAng));
  float railGlow = 0.0;
  float dwellGlow = 0.0;

  const int N_NODES = 10;
  for (int i = 0; i < N_NODES; i++) {
    float fi = float(i);
    float lat = (mod(fi, 2.0) - 0.5) * 0.95;
    float lon0 = fi * TAU / float(N_NODES);
    float lon1 = (fi + 1.0) * TAU / float(N_NODES);
    float cageR = 0.44 + 0.04 * bassEnv;

    vec3 v0 = camMat * vec3(cageR * cos(lon0) * cos(lat), cageR * sin(lat), cageR * sin(lon0) * cos(lat));
    vec3 v1 = camMat * vec3(cageR * cos(lon1) * cos(-lat), cageR * sin(-lat), cageR * sin(lon1) * cos(-lat));
    vec3 v2 = camMat * vec3(cageR * cos(lon0 + 1.256) * cos(lat), cageR * sin(lat), cageR * sin(lon0 + 1.256) * cos(lat));

    float z0 = 2.4 + v0.z;
    float z1 = 2.4 + v1.z;
    float z2 = 2.4 + v2.z;

    vec2 s0 = v0.xy * (2.0 / max(z0, 0.5));
    vec2 s1 = v1.xy * (2.0 / max(z1, 0.5));
    vec2 s2 = v2.xy * (2.0 / max(z2, 0.5));

    float atten0 = 1.5 / (1.0 + 0.45 * z0);
    float atten1 = 1.5 / (1.0 + 0.45 * z1);

    float dA = segDist(p, s0, s1);
    float dB = segDist(p, s0, s2);
    railGlow += smoothstep(0.0048 + fwidth(dA), 0.0007, dA) * atten0;
    railGlow += smoothstep(0.0038 + fwidth(dB), 0.0007, dB) * atten1 * 0.6;

    float dwell = pow(0.5 + 0.5 * sin(animAng * 3.0 - fi * 0.628), 3.0);
    dwellGlow += exp(-length(p - s0) * 38.0) * (0.35 + 1.15 * dwell) * atten0;
  }

  col += vec3(0.28, 0.68, 1.0) * railGlow * (0.45 + 0.45 * midEnv) * uGlow;
  col += vec3(0.95, 0.85, 0.65) * dwellGlow * (0.5 + 0.9 * highEnv) * uGlow;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
