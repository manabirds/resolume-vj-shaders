/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "TORII_003: Cyber-Shrine Neon Torii Gate featuring a bold iconic hero torii gate silhouette glowing with hot magenta and cyan neon edge outlines, retro perspective floor laser grid, sweeping radial sunbeams, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "JAPANESE", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Grid Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBeamAmt", "LABEL": "Laser Rays", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  vec3 magenta = vec3(1.64, 0.16, 0.96);
  vec3 cyan = vec3(0.14, 1.52, 1.66);
  vec3 indigo = vec3(0.014, 0.010, 0.036);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = indigo;

  // Radial cyber laser beams rising from shrine horizon
  float a = atan(p.y + 0.08, p.x);
  float rays = pow(abs(sin(a * 12.0 - t * 0.4)), 14.0) * smoothstep(-0.18, 0.25, p.y);
  col += magenta * rays * 0.48 * uBeamAmt * hiBoost;

  // Perspective cyan floor grid
  if (p.y < -0.10) {
    float z = 0.24 / max(-p.y - 0.06, 0.02);
    vec2 guv = vec2(p.x * z, z + t * 2.2);
    vec2 g = abs(fract(guv * 1.4 - 0.5) - 0.5);
    float gLine = 1.0 - smoothstep(0.0, 0.06, min(g.x, g.y));
    col += cyan * gLine * smoothstep(-0.10, -0.22, p.y) * exp(-z * 0.16) * 0.92 * hiBoost;
  }

  // Bold hero neon Torii gate silhouette + glowing outline
  float dPil = sdBox(vec2(abs(p.x) - 0.25, p.y + 0.02), vec2(0.034, 0.30));
  float dNuki = sdBox(vec2(p.x, p.y - 0.16), vec2(0.38, 0.024));
  float curve = 0.08 * p.x * p.x;
  float dKas = sdBox(vec2(p.x, p.y - 0.28 - curve), vec2(0.46, 0.034));
  float dPlq = sdBox(vec2(p.x, p.y - 0.22), vec2(0.032, 0.052));
  float dTorii = min(min(dPil, dNuki), min(dKas, dPlq));
  float maskT = 1.0 - smoothstep(0.0, px * 2.0, dTorii);
  float edgeT = 1.0 - smoothstep(0.0, px * 2.4, abs(dTorii) - 0.005);

  col = mix(col, vec3(0.04, 0.01, 0.05), maskT * 0.92);
  col += magenta * (edgeT * 1.25 + exp(-max(dTorii, 0.0) * 28.0) * 0.65) * hiBoost;
  col += cyan * exp(-length(p - vec2(0.0, 0.02)) * 8.5) * (0.95 + uAudioBass * 0.45);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
