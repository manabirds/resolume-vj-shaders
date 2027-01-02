/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SACREDGEO_002: Flower of Life Prismatic Bloom with overlapping hexagonal lattice circles, iridescent thin-film interference fringes, soft rotating radial bloom, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SACREDGEO", "SACRED", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Bloom Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uDensity", "LABEL": "Lattice Scale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.8, "MAX": 5.5 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (uDensity - uAudioBass * 0.45) * rot2(t * 0.14);
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  float dMin = 1e5;
  float overlap = 0.0;

  for (int i = 0; i < 3; i++) {
    vec2 off = (i == 0) ? vec2(0.0) : ((i == 1) ? vec2(0.5, 0.288675) : vec2(-0.5, 0.288675));
    vec2 q = p + off;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 g = dot(a, a) < dot(b, b) ? a : b;
    float d = abs(length(g) - (0.57735 + 0.04 * sin(t * 1.5 + float(i) * 2.0)));
    dMin = min(dMin, d);
    overlap += 1.0 - smoothstep(0.0, max(px * uDensity * 2.0, 0.03), length(g) - 0.57735);
  }

  float rad = length(uv);
  vec3 pal = cosPalette(rad * 1.4 + overlap * 0.28 - t * 0.28, vec3(0.54, 0.52, 0.60), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  float hiBoost = 1.0 + uAudioHigh * 0.85;
  float line = 1.0 - smoothstep(0.0, max(px * uDensity * 1.9, 0.015), dMin - 0.012);
  float glow = exp(-dMin * 24.0) * 0.78;
  float mask = smoothstep(0.52, 0.38, rad);

  vec3 col = vec3(0.008, 0.006, 0.020);
  col += pal * (line * 1.15 + glow + overlap * 0.14) * mask * hiBoost;
  col += vec3(1.58, 1.42, 0.92) * (1.0 - smoothstep(0.0, px * 2.2, abs(rad - 0.44) - 0.003)) * 0.75 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
