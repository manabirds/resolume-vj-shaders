/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_006: Apollonian Circle-Inversion Lattice with iterative sphere-folding fractal arcs, pearlescent iridescent interference rings, glowing crystalline core dots, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Fold Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Invert Scale", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.8, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (2.2 - uAudioBass * 0.32) * rot2(t * 0.12);
  float s = uScale + 0.14 * sin(t * 0.42);
  float scaleAcc = 1.0;
  float minArc = 1e5;
  float minDot = 1e5;
  float foldSum = 0.0;

  for (int i = 0; i < 6; i++) {
    p = mod(p + 1.0, 2.0) - 1.0;
    float r2 = max(dot(p, p), 0.002);
    float k = clamp(s / r2, 1.0, 4.5);
    p *= k;
    scaleAcc *= k;
    foldSum += k * 0.25;
    float dC = abs(length(p) - 0.90) / scaleAcc;
    float dP = length(p) / scaleAcc;
    minArc = min(minArc, dC);
    minDot = min(minDot, dP);
  }

  vec3 irid = cosPalette(foldSum * 0.42 - t * 0.32 + length(uv) * 0.9, vec3(0.55, 0.42, 0.68), vec3(0.52), vec3(1.0), vec3(0.02, 0.35, 0.72));
  vec3 gold = vec3(1.60, 1.16, 0.28);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.004, 0.018);
  float arcLine = (1.0 - smoothstep(0.0, max(px * 2.2, 0.003), minArc)) * 1.15;
  float arcGlow = exp(-minArc * 190.0) * 0.92;
  float nodeGlow = exp(-minDot * 110.0) * 0.85;
  col += irid * (arcLine + arcGlow) * hiBoost;
  col += gold * nodeGlow * (0.65 + 0.35 * sin(t * 3.0 + foldSum)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
