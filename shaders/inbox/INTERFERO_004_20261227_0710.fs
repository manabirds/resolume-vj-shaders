/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder laser interferometer phase-shift fringes with 3D perspective optical cage rails, vertex dwell hotspots, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat3 rotEuler(float ax, float ay, float az) {
  float cx = cos(ax), sx = sin(ax);
  float cy = cos(ay), sy = sin(ay);
  float cz = cos(az), sz = sin(az);
  mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
  mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
  mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
  return rz * ry * rx;
}

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float denom = max(dot(ba, ba), 1e-5);
  float h = clamp(dot(pa, ba) / denom, 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 interferoPalette(float t) {
  vec3 c1 = vec3(0.05, 0.85, 0.98);
  vec3 c2 = vec3(0.18, 0.42, 1.0);
  vec3 c3 = vec3(0.95, 0.65, 0.25);
  return mix(mix(c1, c2, 0.5 + 0.5 * sin(t)), c3, 0.35 + 0.35 * cos(t * 1.7 + 1.1));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float safeRadius = max(uCenterGap, 0.35);
  float rDist = length(uv);
  float centerMask = smoothstep(safeRadius, safeRadius + 0.055, rDist);

  float beamAngle = 0.45 * sin(animAng) + midEnv * 0.65;
  vec2 beamDir = vec2(cos(beamAngle), sin(beamAngle));
  vec2 sphOrigin = vec2(0.18 * cos(animAng), 0.18 * sin(animAng));

  float waveK = uFringeDensity * (1.0 + 0.12 * bassEnv);
  float phiSphere = waveK * length(uv - sphOrigin);
  float phiPlane = waveK * dot(uv, beamDir) + animAng * 2.0 + bassEnv * 3.8;
  float deltaPhi = phiSphere - phiPlane;

  float dispAmt = clamp(uDispersion + highEnv * 0.32, 0.0, 1.2) * 0.14;
  vec3 lambdas = vec3(1.0 - dispAmt, 1.0, 1.0 + dispAmt);
  vec3 rawCos = 0.5 + 0.5 * cos(deltaPhi * lambdas);
  vec3 fringe = pow(rawCos, vec3(5.5));

  float aaStep = max(fwidth(deltaPhi) * 0.35, 0.015);
  float crestGate = smoothstep(0.18 - aaStep, 0.62 + aaStep, max(fringe.r, max(fringe.g, fringe.b)));
  vec3 fringeCol = fringe * crestGate * interferoPalette(deltaPhi * 0.15 + animAng);

  float radialWindow = smoothstep(safeRadius - 0.02, safeRadius + 0.14, rDist) * exp(-max(rDist - safeRadius, 0.0) * 1.85);
  vec3 col = fringeCol * radialWindow * (0.65 + 0.75 * uGlow);

  mat3 camMat = rotEuler(0.42 + 0.25 * sin(animAng), animAng, 0.28 * cos(animAng));
  float railAccum = 0.0;
  float hotspotAccum = 0.0;

  const int N_VERTS = 8;
  for (int i = 0; i < N_VERTS; i++) {
    float fi = float(i);
    float a0 = fi * TAU / float(N_VERTS);
    float a1 = (fi + 1.0) * TAU / float(N_VERTS);
    float ringR = safeRadius + 0.26 + 0.04 * sin(animAng + fi * 1.5);
    float zOff = 0.22 * sin(fi * 2.0 + animAng);

    vec3 p0 = camMat * vec3(ringR * cos(a0), ringR * sin(a0), zOff);
    vec3 p1 = camMat * vec3(ringR * cos(a1), ringR * sin(a1), -zOff);
    vec3 p2 = camMat * vec3(ringR * 0.84 * cos(a0 + 0.25), ringR * 0.84 * sin(a0 + 0.25), -zOff * 1.3);

    float zCam0 = 2.6 + p0.z;
    float zCam1 = 2.6 + p1.z;
    float zCam2 = 2.6 + p2.z;

    vec2 s0 = p0.xy * (2.2 / max(zCam0, 0.6));
    vec2 s1 = p1.xy * (2.2 / max(zCam1, 0.6));
    vec2 s2 = p2.xy * (2.2 / max(zCam2, 0.6));

    float depthAtten0 = 1.6 / (1.0 + 0.42 * max(zCam0, 0.5));
    float depthAtten1 = 1.6 / (1.0 + 0.42 * max(zCam1, 0.5));

    float dEdgeA = segDist(uv, s0, s1);
    float dEdgeB = segDist(uv, s0, s2);
    float fwA = max(fwidth(dEdgeA), 0.002);
    float fwB = max(fwidth(dEdgeB), 0.002);

    float lineA = smoothstep(0.0055 + fwA, 0.0008, dEdgeA) * depthAtten0;
    float lineB = smoothstep(0.0045 + fwB, 0.0008, dEdgeB) * depthAtten1;
    railAccum += (lineA + 0.65 * lineB);

    float dwell = 0.5 + 0.5 * sin(animAng * 2.0 - fi * 0.785);
    float dVert = length(uv - s0);
    hotspotAccum += exp(-dVert * 42.0) * (0.4 + 1.2 * pow(dwell, 3.0)) * depthAtten0;
  }

  vec3 railCol = mix(vec3(0.15, 0.92, 1.0), vec3(0.95, 0.78, 0.35), 0.35 + 0.35 * highEnv);
  col += railCol * railAccum * (0.55 + 0.55 * uGlow) * (0.8 + 0.5 * midEnv);
  col += vec3(0.92, 0.98, 1.0) * hotspotAccum * (0.6 + 0.8 * highEnv) * uGlow;

  col *= centerMask;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float floorCut = smoothstep(0.02, 0.08, luma);
  col *= floorCut;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
