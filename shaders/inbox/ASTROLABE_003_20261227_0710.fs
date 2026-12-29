/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial multi-axis astrolabe gimbal rings with hexagonal lattice backdrop, fwidth degree ticks, star pointers, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 c) {
  return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

mat3 tiltMatrix(float rx, float ry, float rz) {
  float cx = cos(rx), sx = sin(rx);
  float cy = cos(ry), sy = sin(ry);
  float cz = cos(rz), sz = sin(rz);
  return mat3(cy * cz, -cy * sz, sy,
              cx * sz + sx * sy * cz, cx * cz - sx * sy * sz, -sx * cy,
              sx * sz - cx * sy * cz, sx * cz + cx * sy * sz, cx * cy);
}

vec2 hexLatticeDist(vec2 p) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  float edge = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
  vec2 id = p - gv;
  return vec2(edge, hash21(floor(id * 2.0 + 0.5)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioReact;
  float midEnv = shapedFft(audioMed) * uAudioReact;
  float highEnv = shapedFft(audioHigh) * uAudioReact;

  float safeGap = max(uCenterGap, 0.35);
  float rDist = length(uv);
  float centerMask = smoothstep(safeGap, safeGap + 0.045, rDist);

  float entropySeed = fract(RENDERSIZE.x * 0.00137 + 0.25 * sin(animAng * 0.5));
  vec2 hexRes = hexLatticeDist(uv * 9.5);
  float hexEdge = smoothstep(0.03 + fwidth(hexRes.x), 0.003, hexRes.x);
  float sparseGate = step(0.58, hexRes.y);
  float diagWave = pow(0.5 + 0.5 * sin((uv.x + uv.y) * 9.0 - animAng * 2.0), 4.0);

  vec3 col = vec3(0.14, 0.62, 0.92) * hexEdge * sparseGate * diagWave * 0.45 * uGlow;

  const int NUM_GIMBALS = 5;
  for (int i = 0; i < NUM_GIMBALS; i++) {
    float fi = float(i);
    float ringR = safeGap + 0.045 + fi * 0.064 + 0.015 * bassEnv;

    float tiltX = 0.28 * sin(animAng + fi * 1.15 + entropySeed * TAU);
    float tiltY = 0.28 * cos(animAng * 0.5 + fi * 0.95);
    float spinZ = animAng * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + fi * 0.7;
    mat3 m = tiltMatrix(tiltX, tiltY, spinZ);

    vec3 axisX = m[0];
    vec3 axisY = m[1];
    vec2 p2 = vec2(dot(uv, axisX.xy), dot(uv, axisY.xy));
    float projScale = max(length(axisX.xy), 0.45);
    float rProj = length(p2) / projScale;
    float angProj = atan(p2.y, p2.x);

    float dRing = abs(rProj - ringR);
    float fwRing = max(fwidth(dRing), 0.0018);
    float ringLine = smoothstep(0.0042 + fwRing, 0.0005, dRing);

    float tickFreq = 36.0 + fi * 12.0;
    float tickWave = abs(sin(angProj * tickFreq * 0.5));
    float tickMask = smoothstep(0.16, 0.02, tickWave) * smoothstep(0.018 + fwRing, 0.002, dRing);

    float arcTravel = pow(0.5 + 0.5 * cos(angProj * 2.0 - animAng * 3.0 - midEnv * 3.5 + fi), 5.0);
    float pointerSpot = exp(-abs(angProj) * 14.0) * smoothstep(0.028, 0.002, dRing) * (0.6 + 1.2 * highEnv);

    vec3 goldTint = vec3(0.98, 0.76, 0.34);
    vec3 cyanTint = vec3(0.18, 0.88, 1.0);
    vec3 ringColor = mix(goldTint, cyanTint, mod(fi, 2.0) * 0.85);

    col += ringColor * (ringLine * (0.45 + 0.95 * arcTravel) + tickMask * 0.55) * uGlow;
    col += vec3(1.0, 0.96, 0.9) * pointerSpot * uGlow;
  }

  col *= centerMask * uExposure;
  col = acesApprox(col * 1.3) * 1.5;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
