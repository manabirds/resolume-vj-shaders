/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope photoelastic isochromatic stress fringe rings with 2.5D analytical SDF normals and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(vec3 c) {
  return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

float stressField(vec2 uv, float rotAng, float bassCompress) {
  float loadR = 0.62 - 0.06 * bassCompress;
  float totalStress = 0.0;
  const int N_DIPOLES = 4;
  for (int i = 0; i < N_DIPOLES; i++) {
    float a = rotAng + float(i) * (PI * 0.5);
    vec2 pole = loadR * vec2(cos(a), sin(a));
    vec2 d = uv - pole;
    float r2 = max(dot(d, d), 0.008);
    float cos2t = (d.x * d.x - d.y * d.y) / r2;
    totalStress += (1.0 + 0.45 * cos2t) / (r2 + 0.06);
  }
  return totalStress * 0.12;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float rDist = length(uv);
  float centerMask = smoothstep(safeGap, safeGap + 0.055, rDist);

  float rotAng = animAng + midEnv * 1.4;
  float s0 = stressField(uv, rotAng, bassEnv);
  vec2 eps = vec2(0.004, 0.0);
  float sx = stressField(uv + eps.xy, rotAng, bassEnv) - s0;
  float sy = stressField(uv + eps.yx, rotAng, bassEnv) - s0;
  vec3 surfN = normalize(vec3(-sx * 24.0, -sy * 24.0, 1.0));

  float freq = uFringeFreq * (1.0 + 0.22 * bassEnv);
  float fringeOrder = s0 * freq;
  vec3 birefringence = 0.5 + 0.5 * cos(fringeOrder * vec3(1.0, 1.15, 1.32) + animAng);
  vec3 sharpened = pow(birefringence, vec3(3.2));

  float fwN = max(fwidth(fringeOrder) * 0.25, 0.02);
  float isochromaticMask = smoothstep(0.15 - fwN, 0.65 + fwN, max(sharpened.r, max(sharpened.g, sharpened.b)));

  vec3 cCyan = vec3(0.12, 0.88, 1.0);
  vec3 cViolet = vec3(0.62, 0.28, 1.0);
  vec3 cGold = vec3(0.96, 0.82, 0.54);
  vec3 fringeTint = mix(mix(cCyan, cViolet, sharpened.b), cGold, sharpened.r * 0.65);

  vec3 lightPos = vec3(0.85 * cos(animAng * 2.0), 0.85 * sin(animAng * 2.0), 1.25);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hVec = normalize(lDir + vDir);

  float spec = pow(max(dot(surfN, hVec), 0.0), 32.0);
  float fresnelRim = pow(1.0 - max(dot(surfN, vDir), 0.0), 2.5);

  float frameBand = smoothstep(safeGap - 0.02, safeGap + 0.14, rDist) * exp(-max(rDist - safeGap - 0.18, 0.0) * 2.4);
  vec3 col = fringeTint * sharpened * isochromaticMask * frameBand * (0.85 + 0.65 * uGlow);
  col += (vec3(0.95, 0.88, 1.0) * spec + vec3(0.35, 0.85, 1.0) * fresnelRim) * isochromaticMask * frameBand * (0.55 + 1.1 * highEnv) * uGlow;

  col *= centerMask;
  col = acesApprox(col * 1.4) * 1.6;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
