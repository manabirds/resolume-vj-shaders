/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DMTPORTAL_003: Hyper-Torus Dimensional Gate with 4D-projected intertwined glowing Hopf-like elliptical torus rings pulsing inside a rainbow radial vortex, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DMTPORTAL", "PSYCHEDELIC", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Gate Speed", "TYPE": "float", "DEFAULT": 1.08, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRings", "LABEL": "Torus Rings", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 18.0 },
    { "NAME": "uGlowGain", "LABEL": "Hyper Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  vec3 col = vec3(0.006, 0.004, 0.018);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Soft swirling vortex backdrop
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);
  vec3 bg = cosPalette(a / (2.0 * PI) + log(r) * 0.35 - t * 0.25, vec3(0.18), vec3(0.16), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += bg * smoothstep(0.9, 0.12, r) * 0.65;

  // 4D Hopf-projected intertwined glowing torus rings
  float count = floor(uRings + 0.5);
  for (int i = 0; i < 18; i++) {
    float fi = float(i);
    if (fi >= count) break;
    float ph = fi / count * 2.0 * PI;
    vec2 rp = p * rot2(ph + t * 0.32);
    float tilt = 0.42 + 0.26 * sin(ph * 2.0 + t * 0.85);
    vec2 off = vec2(cos(ph * 2.0 + t * 0.55), sin(ph + t * 0.55)) * (0.14 + uAudioBass * 0.05);
    float dEll = abs(length(vec2(rp.x - off.x, (rp.y - off.y) / max(tilt, 0.18))) - 0.28) * tilt;
    dEll -= 0.003;

    vec3 rCol = cosPalette(fi / count - t * 0.22, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
    float core = (1.0 - smoothstep(0.0, px * 1.8, dEll)) * hiBoost;
    float glow = exp(-max(dEll, 0.0) * 34.0);
    col += rCol * (core * 1.05 + glow * 0.38) * 0.72;
  }

  // Luminous dimensional center eye
  col += vec3(1.58, 1.54, 1.66) * exp(-r * 9.5) * (0.75 + uAudioBass * 0.45);

  col *= uGlowGain * 0.78;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
