/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DMTPORTAL_001: Hyper-Dimensional All-Seeing Eye Portal with fluttering sacred almond eyelids, blazing rainbow iris filaments, contracting dark void pupil, floating geometric halo triangles, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DMTPORTAL", "PSYCHEDELIC", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBlinkAmt", "LABEL": "Lid Breath", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.3 },
    { "NAME": "uGlowGain", "LABEL": "Portal Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

float sdEqTriangle(vec2 p, float r) {
  const float k = 1.7320508;
  p.x = abs(p.x) - r;
  p.y = p.y + r / k;
  if (p.x + k * p.y > 0.0) p = vec2(p.x - k * p.y, -k * p.x - p.y) / 2.0;
  p.x -= clamp(p.x, -2.0 * r, 0.0);
  return -length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.010, 0.004, 0.024);
  vec3 gold = vec3(1.58, 1.18, 0.28);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Floating rotating sacred triangles behind eye
  for (int i = 0; i < 2; i++) {
    float fi = float(i);
    vec2 tp = p * rot2(t * (fi == 0.0 ? 0.18 : -0.14) + fi * PI);
    float dTri = abs(sdEqTriangle(tp, 0.42 + fi * 0.06)) - 0.005;
    col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dTri)) * 1.05 + exp(-max(dTri, 0.0) * 28.0) * 0.42) * hiBoost;
  }

  // Almond eyelid contour (breathing open/close)
  float lidOpen = 0.25 + 0.06 * sin(t * 1.8) * uBlinkAmt + uAudioBass * 0.04;
  float curve = max(0.0, 1.0 - (p.x * p.x) / 0.22);
  float lidY = lidOpen * sqrt(curve);
  float insideEye = smoothstep(lidY + 0.01, lidY - 0.01, abs(p.y)) * step(abs(p.x), 0.468);
  float dLid = abs(abs(p.y) - lidY);

  // Blazing radial rainbow iris filaments inside almond eye
  float irisR = 0.175 + uAudioBass * 0.025;
  float pupilR = 0.072 - uAudioBass * 0.018;
  float fil = 0.5 + 0.5 * sin(a * 48.0 + sin(r * 24.0 - t * 3.0) * 1.8);
  vec3 irisCol = cosPalette(a / (2.0 * PI) * 2.0 + r * 2.2 - t * 0.42, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  float inIris = smoothstep(irisR + 0.01, irisR - 0.01, r) * smoothstep(pupilR, pupilR + 0.018, r);
  col += irisCol * (0.45 + 1.05 * fil) * inIris * insideEye * hiBoost;

  // Sclera glow rings & sacred almond rim
  float dIrisRim = abs(r - irisR) - 0.005;
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dIrisRim)) + exp(-max(dIrisRim, 0.0) * 28.0) * 0.48) * insideEye * hiBoost;
  float lidMask = step(abs(p.x), 0.47);
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dLid - 0.006)) * 1.2 + exp(-max(dLid, 0.0) * 28.0) * 0.55) * lidMask * hiBoost;

  // Void pupil + tiny star glint
  col *= 1.0 - smoothstep(pupilR + 0.004, pupilR - 0.004, r) * 0.96;
  col += vec3(1.62) * exp(-length(p - vec2(0.032, 0.032)) * 34.0) * insideEye * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
