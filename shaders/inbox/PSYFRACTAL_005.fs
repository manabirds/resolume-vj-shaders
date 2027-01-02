/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_005: Burning Ship Pyro-Neon Kaleidoscope with mirrored abs-fold quadratic fractal, fiery magenta/orange/cyan striations, glowing orbit-trap spines, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uFoldSym", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uGlowGain", "LABEL": "Pyro Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x) + t * 0.16;
  float seg = 2.0 * PI / max(floor(uFoldSym + 0.5), 3.0);
  a = abs(mod(a + seg * 0.5, seg) - seg * 0.5);
  vec2 kp = vec2(cos(a), sin(a)) * r * (1.8 - uAudioBass * 0.32);

  vec2 c = vec2(-0.56 + 0.09 * cos(t * 0.31), -0.62 + 0.09 * sin(t * 0.27)) + kp * 0.48;
  vec2 z = vec2(0.0);
  float iter = 0.0;
  float trap = 1e5;
  float spine = 1e5;

  for (int i = 0; i < 32; i++) {
    z = abs(z);
    z = vec2(z.x * z.x - z.y * z.y, 2.0 * z.x * z.y) + c;
    trap = min(trap, length(z - vec2(0.35, 0.25)));
    spine = min(spine, abs(z.x - z.y));
    if (dot(z, z) > 20.0) break;
    iter += 1.0;
  }

  float sm = iter - log2(max(log2(max(dot(z, z), 1.001)), 0.001));
  float hue = sm * 0.11 - t * 0.22 + r * 0.45;
  vec3 pyro = cosPalette(hue, vec3(0.58, 0.42, 0.52), vec3(0.52, 0.48, 0.48), vec3(1.0), vec3(0.0, 0.18, 0.58));
  vec3 cyan = vec3(0.18, 1.48, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.009, 0.004, 0.015);
  float body = smoothstep(31.0, 1.0, iter);
  float ridge = exp(-trap * 9.0) * 1.15;
  float razor = (1.0 - smoothstep(0.0, max(px * 8.0, 0.018), spine)) * 0.72;
  col += pyro * body * (0.45 + 0.65 * ridge);
  col += cyan * exp(-spine * 18.0) * 0.75 * hiBoost + pyro * razor * 0.9 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
