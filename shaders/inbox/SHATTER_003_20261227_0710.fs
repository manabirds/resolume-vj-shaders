/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Voronoi impact-glass fracture veins with glowing cyan/white cracks, 3D perspective shard wireframe, and transparent black interiors.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 c) {
  return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

mat3 rotEuler3(float ax, float ay, float az) {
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

float radialVoronoiEdge(vec2 uv, float scale, float animAng) {
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  vec2 warped = vec2(log(max(r, 0.04)) * 1.65, a * 2.5 / PI) * (scale * 0.55);
  warped += vec2(0.08 * sin(animAng), 0.0);

  vec2 iCell = floor(warped);
  vec2 fCell = fract(warped);

  float f1 = 8.0;
  float f2 = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 rnd = hash22(iCell + neighbor);
      vec2 pt = neighbor + 0.5 + 0.38 * sin(animAng + TAU * rnd) - fCell;
      float d = length(pt);
      if (d < f1) {
        f2 = f1;
        f1 = d;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }
  return f2 - f1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float medEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float splitOff = 0.004 * highEnv;
  float eR = radialVoronoiEdge(uv + vec2(splitOff, 0.0), uScale, animAng);
  float eG = radialVoronoiEdge(uv, uScale, animAng);
  float eB = radialVoronoiEdge(uv - vec2(splitOff, 0.0), uScale, animAng);

  float fw = max(fwidth(eG), 0.0025);
  float w = uCrackWidth * (1.0 + 0.35 * bassEnv);

  vec3 crackMask = vec3(
    smoothstep(w + fw, w * 0.12, eR),
    smoothstep(w + fw, w * 0.12, eG),
    smoothstep(w + fw, w * 0.12, eB)
  );
  float coreWhite = smoothstep(w * 0.32 + fw * 0.5, 0.0, eG);

  float r = length(uv);
  float shockwave = pow(0.5 + 0.5 * sin(r * 16.0 - animAng * 3.0 - bassEnv * 4.0), 3.0);
  vec3 cyanCrack = vec3(0.22, 0.74, 0.97);
  vec3 deepIce = vec3(0.18, 0.42, 0.98);
  vec3 crackTint = mix(deepIce, cyanCrack, 0.5 + 0.5 * cos(r * 5.0 + animAng));

  vec3 col = crackMask * crackTint * (0.65 + 0.95 * shockwave) * uGlow;
  col += vec3(0.95, 0.98, 1.0) * coreWhite * (0.7 + 0.8 * bassEnv) * uGlow;

  mat3 shardCam = rotEuler3(0.38 * sin(animAng), animAng, 0.25 * cos(animAng));
  float railMask = 0.0;
  float apexHotspot = 0.0;

  const int N_SHARDS = 7;
  for (int i = 0; i < N_SHARDS; i++) {
    float fi = float(i);
    float a0 = fi * TAU / float(N_SHARDS) + 0.2 * medEnv;
    float a1 = (fi + 1.0) * TAU / float(N_SHARDS) + 0.2 * medEnv;
    float rad = 0.46 + 0.12 * sin(fi * 2.1 + animAng);

    vec3 p0 = shardCam * vec3(rad * cos(a0), rad * sin(a0), 0.22 * cos(fi * 1.7 + animAng));
    vec3 p1 = shardCam * vec3(rad * cos(a1), rad * sin(a1), -0.22 * cos(fi * 1.7 + animAng));
    vec3 pApex = shardCam * vec3(0.16 * cos(a0), 0.16 * sin(a0), 0.34 * sin(animAng));

    float z0 = 2.5 + p0.z;
    float z1 = 2.5 + p1.z;
    float za = 2.5 + pApex.z;

    vec2 s0 = p0.xy * (2.1 / max(z0, 0.5));
    vec2 s1 = p1.xy * (2.1 / max(z1, 0.5));
    vec2 sa = pApex.xy * (2.1 / max(za, 0.5));

    float atten = 1.5 / (1.0 + 0.42 * z0);
    float dEdge = segDist(uv, s0, s1);
    float dSpoke = segDist(uv, s0, sa);
    railMask += smoothstep(0.004 + fwidth(dEdge), 0.0006, dEdge) * atten;
    railMask += smoothstep(0.003 + fwidth(dSpoke), 0.0006, dSpoke) * atten * 0.5;

    float dwell = pow(0.5 + 0.5 * sin(animAng * 2.0 - fi * 0.897), 3.0);
    apexHotspot += exp(-length(uv - s0) * 42.0) * (0.35 + 1.15 * dwell) * atten;
  }

  col += vec3(0.28, 0.85, 1.0) * railMask * 0.5 * uGlow;
  col += vec3(0.95, 0.98, 1.0) * apexHotspot * (0.5 + 0.8 * highEnv) * uGlow;

  col = acesApprox(col * 1.35) * 1.55;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
