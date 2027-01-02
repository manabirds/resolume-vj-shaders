/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_004: Newton Basin Electric Vortex with 5th-order Newton root convergence fractal (z^5 - 1 = 0), twisted log-polar swirl, razor neon basin boundaries, UV Cosine Palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Vortex Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uZoom", "LABEL": "Basin Zoom", "TYPE": "float", "DEFAULT": 1.45, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

vec2 cMul(vec2 a, vec2 b) {
  return vec2(a.x * b.x - a.y * b.y, a.x * b.y + a.y * b.x);
}

vec2 cDiv(vec2 a, vec2 b) {
  float d = max(dot(b, b), 0.0001);
  return vec2(a.x * b.x + a.y * b.y, a.y * b.x - a.x * b.y) / d;
}

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float r0 = max(length(uv), 0.0005);
  vec2 z = uv * (uZoom - uAudioBass * 0.28) * rot2(t * 0.22 + 0.55 * sin(r0 * 2.2 - t * 0.6));
  vec2 relax = vec2(1.0 + 0.14 * sin(t * 0.7), 0.22 * cos(t * 0.55));
  float iter = 0.0;
  float minStep = 1e5;

  for (int i = 0; i < 24; i++) {
    vec2 z2 = cMul(z, z);
    vec2 z4 = cMul(z2, z2);
    vec2 f = cMul(z4, z) - vec2(1.0, 0.0);
    vec2 df = 5.0 * z4;
    vec2 stepZ = cDiv(f, df);
    float sm = length(stepZ);
    minStep = min(minStep, sm);
    z -= cMul(relax, stepZ);
    if (sm < 0.002) break;
    iter += 1.0;
  }

  float ang = atan(z.y, z.x) / 6.283185 + 0.5;
  float smoothI = iter / 24.0;
  vec3 pal = cosPalette(ang * 1.6 + smoothI * 1.8 - t * 0.28, vec3(0.54, 0.48, 0.60), vec3(0.52, 0.50, 0.48), vec3(1.0), vec3(0.05, 0.36, 0.72));
  vec3 hiPal = cosPalette(ang + 0.45 + t * 0.35, vec3(0.65), vec3(0.45), vec3(1.0), vec3(0.22, 0.58, 0.88));

  float hiBoost = 1.0 + uAudioHigh * 0.88;
  float boundary = smoothstep(0.18, 0.85, smoothI);
  float glowLine = exp(-minStep * 28.0) * (0.45 + 0.85 * boundary);
  float coreEdge = (1.0 - smoothstep(0.0, max(px * 5.0, 0.015), abs(sin(smoothI * 18.0 - t * 2.5)))) * 0.55 * boundary;

  vec3 col = vec3(0.008, 0.005, 0.020);
  col += pal * (0.28 + 0.92 * smoothI * (0.7 + 0.3 * cos(ang * 31.4159 - t * 2.0)));
  col += hiPal * (glowLine * 0.55 + coreEdge * hiBoost) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
