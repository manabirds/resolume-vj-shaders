/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_001: Neon Julia Kaleidoscope with continuous orbiting Julia set fractal, smooth orbit-trap luminous filaments, electric UV Cosine Palette, chromatic edge shimmer, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Trip Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uZoom", "LABEL": "Fractal Zoom", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.7, "MAX": 2.4 },
    { "NAME": "uGlowGain", "LABEL": "UV Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 z = uv * (uZoom - uAudioBass * 0.25) * rot2(t * 0.14);
  // Classic mesmerizing Julia orbit near dendrite/spiral boundary
  vec2 c = vec2(0.355 + 0.08 * cos(t * 0.37), 0.355 + 0.09 * sin(t * 0.29)) + vec2(0.03 * uAudioBass, -0.02 * uAudioBass);

  float trap = 1e5;
  float trapRing = 1e5;
  float iter = 0.0;
  for (int i = 0; i < 36; i++) {
    z = vec2(z.x * z.x - z.y * z.y, 2.0 * z.x * z.y) + c;
    float d2 = dot(z, z);
    trap = min(trap, abs(length(z) - 0.72));
    trapRing = min(trapRing, min(abs(z.x), abs(z.y)));
    if (d2 > 24.0) break;
    iter += 1.0;
  }

  float smoothIter = iter - log2(max(log2(max(dot(z, z), 1.001)), 0.001));
  float hue = smoothIter * 0.085 - t * 0.24 + trap * 0.6;
  vec3 uvPal = cosPalette(hue, vec3(0.56, 0.50, 0.62), vec3(0.50, 0.50, 0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 acidEdge = cosPalette(hue + 0.42, vec3(0.62), vec3(0.45), vec3(1.0), vec3(0.18, 0.52, 0.85));

  float hiBoost = 1.0 + uAudioHigh * 0.85;
  float body = smoothstep(35.0, 0.0, iter) * 0.75;
  float filament = exp(-trap * 16.0) * 1.15 + exp(-trapRing * 22.0) * 0.65;
  float edgeSpark = (1.0 - smoothstep(0.0, max(px * 6.0, 0.012), trap)) * 0.85 * hiBoost;

  vec3 col = vec3(0.008, 0.004, 0.022);
  col += uvPal * body * (0.65 + 0.35 * sin(smoothIter * 1.5 - t * 2.0));
  col += acidEdge * (filament + edgeSpark) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
