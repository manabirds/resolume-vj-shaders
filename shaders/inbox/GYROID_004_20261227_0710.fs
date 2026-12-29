/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Triply periodic gyroid minimal-surface thin shell with bilateral architectural arch framing, Fresnel rims, and black-floor transparency.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float gyroidField(vec3 p, float gScale, float thick, float twistAmt) {
  p.xy = rot2(p.z * twistAmt) * p.xy;
  vec3 gp = p * gScale;
  float rawG = abs(dot(sin(gp), cos(gp.yzx))) / max(gScale, 0.5);
  return rawG - thick;
}

vec3 gyroidNormal(vec3 p, float gScale, float thick, float twistAmt) {
  vec2 e = vec2(0.004, 0.0);
  float d = gyroidField(p, gScale, thick, twistAmt);
  vec3 n = vec3(
    gyroidField(p + e.xyy, gScale, thick, twistAmt) - d,
    gyroidField(p + e.yxy, gScale, thick, twistAmt) - d,
    gyroidField(p + e.yyx, gScale, thick, twistAmt) - d
  );
  return normalize(n);
}

float layer3Alpha(vec3 c) {
  return clamp(max(c.r, max(c.g, c.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float bassEnv = shapedFft(audioBass) * uAudioGain;
  float midEnv = shapedFft(audioMed) * uAudioGain;
  float highEnv = shapedFft(audioHigh) * uAudioGain;

  vec2 mirrorUv = vec2(abs(uv.x), uv.y);
  float archStep = floor(mirrorUv.x * 5.0) / 5.0;
  float archLine = abs(length(vec2(mirrorUv.x - 0.12, max(mirrorUv.y, 0.0))) - (0.48 + 0.08 * archStep));
  float archEdge = smoothstep(0.012 + fwidth(archLine), 0.001, archLine);
  float edgePulse = pow(0.5 + 0.5 * sin(uv.y * 14.0 - animAng * 3.0), 4.0) * smoothstep(0.25, 0.65, mirrorUv.x);

  float gScale = uScale * (1.0 + 0.12 * sin(animAng) + 0.18 * bassEnv);
  float thick = uThickness * (1.0 + 0.32 * bassEnv);
  float twistAmt = 0.22 * sin(animAng) + 0.35 * midEnv;

  vec3 ro = vec3(0.0, 0.15 * sin(animAng), 2.2 * sin(animAng * 0.5) - bassEnv * 0.35);
  vec3 rd = normalize(vec3(mirrorUv.x * 0.92, uv.y, 1.35));

  float t = 0.1;
  float minD = 10.0;
  bool hit = false;

  const int MAX_STEPS = 56;
  const float HIT_EPSILON = 0.0025;

  for (int i = 0; i < MAX_STEPS; i++) {
    vec3 pos = ro + rd * t;
    float d = gyroidField(pos, gScale, thick, twistAmt);
    minD = min(minD, abs(d));
    if (abs(d) < HIT_EPSILON || t > 5.5) {
      hit = (abs(d) < HIT_EPSILON * 2.0);
      break;
    }
    t += clamp(abs(d) * 0.68, 0.012, 0.18);
  }

  vec3 col = vec3(0.0);
  if (hit) {
    vec3 hitPos = ro + rd * t;
    vec3 n = gyroidNormal(hitPos, gScale, thick, twistAmt);
    float fresnel = pow(1.0 - max(dot(n, -rd), 0.0), 2.8);
    float depthFade = exp(-t * 0.38);

    float hueArg = animAng + hitPos.z * 0.8 + dot(n, vec3(1.0, 0.5, -0.5));
    vec3 rimTint = 0.5 + 0.5 * cos(hueArg + vec3(0.0, 2.094, 4.188));
    vec3 shellTint = mix(vec3(0.12, 0.78, 1.0), rimTint, 0.65);

    vec3 dispEdge = vec3(
      pow(fresnel, 1.1),
      pow(fresnel, 1.0),
      pow(fresnel, 0.9)
    );
    col += shellTint * dispEdge * (1.2 + 0.9 * highEnv) * depthFade * uGlow;
  }

  float halo = exp(-minD * 42.0) * (0.28 + 0.35 * highEnv);
  col += vec3(0.22, 0.68, 0.98) * halo * uGlow;
  col += mix(vec3(0.2, 0.85, 1.0), vec3(0.95, 0.55, 0.85), 0.5 + 0.5 * sin(animAng)) * (archEdge * 0.45 + edgePulse * 0.35) * uGlow;

  if (uCenterGap > 0.01) {
    float safeR = max(uCenterGap, 0.35);
    col *= smoothstep(safeR, safeR + 0.06, length(uv));
  }

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
