/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_010: Tri-Wall Plasma Conduits with rotating equilateral triangle industrial tunnel frames, glowing emerald and acid-lime corner plasma pipes, segmented metal bulkheads, strobe depth gates, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uRollAmt", "LABEL": "Camera Roll", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Plasma Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * rot2(t * 0.28 * uRollAmt) * (1.0 - uAudioBass * 0.12);
  float dBase = max(abs(sdEqTri(p, 0.0)) + 0.02, 0.015);
  float r = max(length(p), 0.012);
  float a = atan(p.y, p.x);

  vec3 emerald = vec3(0.14, 1.62, 0.88);
  vec3 acidLime = vec3(0.72, 1.66, 0.16);
  vec3 darkMetal = vec3(0.012, 0.024, 0.018);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // 3 corner plasma rails radiating straight down shaft
  float seg = 2.0 * PI / 3.0;
  float ca = abs(mod(a - PI * 0.5 + seg * 0.5, seg) - seg * 0.5);
  float dRail = ca * r;
  float rail = (1.0 - smoothstep(0.0, px * 2.2, dRail - 0.005)) + exp(-dRail * 38.0) * 0.65;

  vec3 col = darkMetal + acidLime * rail * 0.78 * smoothstep(0.03, 0.16, r) * hiBoost;

  // 5 flying equilateral triangle bulkhead gates
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float gz = fract(t * 0.45 + fi * 0.2);
    float rad = mix(0.06, 1.15, gz * gz) * (1.0 + uAudioBass * 0.06);
    float dTri = abs(sdEqTri(p * rot2(fi * 0.04 * uRollAmt), rad)) - mix(0.003, 0.016, gz);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.82, 1.0, gz));
    vec3 gc = mod(fi, 2.0) < 0.5 ? emerald : acidLime;
    col += gc * ((1.0 - smoothstep(0.0, px * 2.0, dTri)) * 1.2 + exp(-max(dTri, 0.0) * 32.0) * 0.52) * fade * hiBoost;
  }

  col += emerald * exp(-dBase * 18.0) * (0.85 + uAudioBass * 0.5);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
