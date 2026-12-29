/*{
  "DESCRIPTION": "[Layer4 / Main Visual] Single-pass raymarched gyroid minimal surface lattice sculpted in dark obsidian with cyan, indigo, and magenta rim normal shading (L4 Full-Frame)",
  "CREDIT": "vj-workspace auto patch Batch 24",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GYROID", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.2, "MAX": 4.0 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * TAU);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

float mapGyroid(vec3 p, float breath) {
  vec3 q = p * (uScale * (1.0 + 0.04 * breath));
  float g = dot(sin(q), cos(q.zxy)) / max(uScale, 0.5);
  return abs(g) - uThickness;
}

vec3 calcNormal(vec3 p, float breath) {
  vec2 e = vec2(0.008, 0.0);
  return normalize(vec3(
    mapGyroid(p + e.xyy, breath) - mapGyroid(p - e.xyy, breath),
    mapGyroid(p + e.yxy, breath) - mapGyroid(p - e.yxy, breath),
    mapGyroid(p + e.yyx, breath) - mapGyroid(p - e.yyx, breath)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 0.8), 2.0) * uAudioGain;

  float t = TIME * uSpeed + 0.35 * midEnv;
  vec3 ro = vec3(0.18 * sin(t * 0.4), 0.18 * cos(t * 0.3), t * 0.85);
  float tw = 0.25 * sin(t * 0.25) + 0.08 * midEnv;
  float ct = cos(tw), st = sin(tw);
  vec3 rd = normalize(vec3(mat2(ct, -st, st, ct) * uv, 1.15));

  float dist = 0.0;
  float glow = 0.0;
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * dist;
    float d = mapGyroid(p, bassEnv);
    glow += exp(-abs(d) * 24.0) * 0.025;
    if (d < 0.004 || dist > 10.0) break;
    dist += max(d * 0.45, 0.015);
  }

  vec3 col = vec3(0.02, 0.03, 0.07);
  if (dist < 10.0) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, bassEnv);
    float fres = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
    vec3 lightDir = normalize(vec3(0.4 * sin(t), 0.6, -0.7));
    float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 24.0);
    vec3 cCyan = vec3(0.024, 0.714, 0.831);
    vec3 cIndigo = vec3(0.216, 0.188, 0.639);
    vec3 cMagenta = vec3(0.851, 0.275, 0.937);
    vec3 rimCol = mix(mix(cIndigo, cCyan, 0.5 + 0.5 * n.x), cMagenta, 0.5 + 0.5 * sin(p.z * 0.9 + t));
    col = vec3(0.03, 0.04, 0.10) + rimCol * fres * (1.15 + 0.35 * bassEnv) * uGlow;
    col += vec3(0.75, 0.92, 1.0) * spec * (0.45 + 0.65 * highEnv) * uGlow;
  }
  float pulse = 0.82 + 0.18 * sin(t * 2.5) + 0.28 * bassEnv;
  col += vec3(0.18, 0.55, 1.0) * glow * uGlow * pulse;
  col *= exp(-dist * 0.22);
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
