/*{
  "DESCRIPTION": "[Layer4 / Main Visual] Single-pass hyperbolic Poincare disc {3,8}/{4,6} tiling (L4 Full-Frame)",
  "CREDIT": "vj-workspace auto patch Batch 22",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POINCARE", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec2 invertCircle(vec2 p, vec2 center, float radius) {
  vec2 d = p - center;
  float r2 = max(dot(d, d), 1e-5);
  return center + d * (radius * radius / r2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;

  float zoomPulse = 1.0 - 0.06 * bassEnv;
  uv *= (2.15 * zoomPulse) / max(uScale, 0.25);

  float t = TIME * uSpeed;
  float ca = cos(t * 0.28);
  float sa = sin(t * 0.28);
  vec2 p = mat2(ca, -sa, sa, ca) * uv;

  float r = length(p);
  float discMask = smoothstep(1.02, 0.99, r);
  float rimGlow = exp(-abs(r - 1.0) * 34.0);

  vec2 z = p;
  if (r > 1.0) z /= max(r * r, 1e-4);

  // {4,6} hyperbolic reflection circle parameters
  vec2 invCenter = vec2(1.26, 0.0);
  float invRad = 0.77;
  int folds = 0;

  for (int i = 0; i < 16; i++) {
    z = abs(z);
    if (z.y > z.x) z = z.yx;
    vec2 d = z - invCenter;
    if (dot(d, d) < invRad * invRad) {
      z = invertCircle(z, invCenter, invRad);
      folds++;
    } else {
      break;
    }
  }

  float edgeDist = abs(length(z - invCenter) - invRad);
  float lineAA = max(fwidth(edgeDist), 0.004);
  float line = 1.0 - smoothstep(0.0, lineAA * 2.2, edgeDist);
  float pulse = 0.65 + 0.35 * sin(float(folds) * 1.3 - t * 3.5 * max(uAudioGain + midEnv * 0.3, 0.25));

  vec3 pal = 0.5 + 0.5 * cos(6.2831853 * (float(folds) * 0.14 * uHueStep + vec3(0.55, 0.75, 0.95) - t * 0.08));
  vec3 bg = vec3(0.02, 0.03, 0.10);
  vec3 col = mix(bg, pal * (0.35 + 1.35 * line * pulse) * uGlow, discMask);
  col += vec3(1.0, 0.78, 0.28) * rimGlow * (0.75 + 0.45 * uGlow + 0.25 * bassEnv);
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
