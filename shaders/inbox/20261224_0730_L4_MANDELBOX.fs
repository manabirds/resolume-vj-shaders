/*{
  "DESCRIPTION": "[Layer4 / Main Visual] Single-pass lightweight Mandelbox KIFS raymarched interior (L4 Full-Frame)",
  "CREDIT": "vj-workspace auto patch Batch 21",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDELBOX", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 acesApprox(vec3 x) {
  const float a = 2.51;
  const float b = 0.03;
  const float c = 2.43;
  const float d = 0.59;
  const float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec2 mapMandelbox(vec3 p, float foldScale) {
  vec4 z = vec4(p, 1.0);
  vec4 c = vec4(p, 1.0);
  float minTrap = 1e4;
  for (int i = 0; i < 5; i++) {
    z.xyz = clamp(z.xyz, -1.0, 1.0) * 2.0 - z.xyz;
    float r2 = dot(z.xyz, z.xyz);
    if (r2 < 0.25) {
      z *= 4.0;
    } else if (r2 < 1.0) {
      z /= r2;
    }
    z = z * foldScale + c;
    minTrap = min(minTrap, length(z.xz));
  }
  float d = (length(z.xyz) - 1.2) / max(abs(z.w), 0.0001);
  return vec2(d, minTrap);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;

  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;

  vec3 ro = vec3(0.0, 0.0, mod(t * 0.65, 4.0) - 2.0);
  vec3 rd = normalize(vec3(uv, 1.25));

  float foldScale = clamp(uScale + 0.05 * sin(t * 0.8) * (0.3 + midEnv) + 0.04 * bassEnv, 1.5, 3.2);
  float dist = 0.0;
  float trap = 1.0;
  float glowAcc = 0.0;

  for (int i = 0; i < 42; i++) {
    vec3 p = ro + rd * dist;
    vec2 h = mapMandelbox(p, foldScale);
    float d = max(h.x, 0.0015);
    glowAcc += exp(-d * 18.0) * 0.032;
    trap = h.y;
    if (d < 0.003 || dist > 14.0) break;
    dist += d * 0.72;
  }

  vec3 cCyan = vec3(0.08, 0.82, 1.0);
  vec3 cMag = vec3(0.95, 0.16, 0.88);
  vec3 cIndigo = vec3(0.06, 0.07, 0.22);
  float k = clamp(trap * 0.42 + uOrbitTint * 0.2, 0.0, 1.0);
  vec3 col = mix(cCyan, cMag, smoothstep(0.15, 0.85, k));
  col = mix(cIndigo, col, clamp(glowAcc * (uGlow + bassEnv * 0.35) * 1.4, 0.0, 1.0));
  col *= exp(-dist * 0.14);
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
