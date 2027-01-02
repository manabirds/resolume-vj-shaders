/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SACREDGEO_003: Sri Yantra Neon Shrine with 9 counter-scaled interlocking sacred triangles, lotus petal ring, outer bhupura square gate in blazing crimson/gold/cyan, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SACREDGEO", "SACRED", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRingTwist", "LABEL": "Lotus Twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Shrine Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdEqTri(vec2 p, float r) {
  const float k = 1.7320508;
  p.x = abs(p.x) - r;
  p.y = p.y + r / k;
  if (p.x + k * p.y > 0.0) p = vec2(p.x - k * p.y, -k * p.x - p.y) * 0.5;
  p.x -= clamp(p.x, -2.0 * r, 0.0);
  return -length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  vec3 crimson = vec3(1.62, 0.16, 0.28);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  vec3 cyan = vec3(0.16, 1.44, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.010, 0.005, 0.016);

  // Interlocking upward & downward triangles
  float dTri = 1e5;
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float s = 0.09 + fi * 0.044 + uAudioBass * 0.012;
    vec2 tp = p * rot2(sin(t * 0.45 + fi) * 0.04);
    float up = abs(sdEqTri(tp - vec2(0.0, -0.02 + fi * 0.01), s));
    float dn = abs(sdEqTri(vec2(tp.x, -tp.y) - vec2(0.0, -0.02 + fi * 0.01), s * 0.94));
    dTri = min(dTri, min(up, dn));
  }

  // Lotus petal ring
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x) + t * 0.22 * uRingTwist;
  float petal = 0.345 + 0.028 * abs(sin(a * 8.0));
  float dLotus = abs(r - petal) - 0.003;

  // Outer bhupura square gate
  vec2 sp = abs(p);
  float dBox = abs(max(sp.x, sp.y) - 0.43) - 0.0035;
  float dGate = abs(max(sp.x, sp.y) - 0.455) - 0.002;

  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dTri - 0.0022)) * 1.15 + exp(-dTri * 42.0) * 0.65) * hiBoost;
  col += crimson * ((1.0 - smoothstep(0.0, px * 1.8, dLotus)) * 1.05 + exp(-max(dLotus, 0.0) * 32.0) * 0.55) * hiBoost;
  col += cyan * ((1.0 - smoothstep(0.0, px * 1.8, dBox)) * 0.8 + (1.0 - smoothstep(0.0, px * 1.8, dGate)) * 0.45) * hiBoost;
  col += vec3(1.60, 1.48, 1.24) * exp(-r * 22.0) * (0.95 + uAudioBass * 0.5);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
