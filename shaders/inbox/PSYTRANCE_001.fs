/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYTRANCE_001: Full-On Psytrance 12-Fold UV Mandala with rapid beat-synced chromatic inversion strobe, radial neon laser spokes, bass-pumping concentric ring explosions, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYTRANCE", "PSYCHEDELIC", "TRANCE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "BPM Flow", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uStrobeAmt", "LABEL": "Acid Strobe", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uGlowGain", "LABEL": "UV Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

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

  float beat = fract(t * 1.9);
  float punch = exp(-beat * 6.5);
  vec2 p = uv * (1.0 - uAudioBass * 0.16 - punch * 0.08);
  float r = max(length(p), 0.004);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.008, 0.004, 0.022);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // 12-fold pulsing psytrance petal explosions
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.65 + fi * 0.25);
    float rad = mix(0.05, 0.92, z * z);
    float petal = 1.0 + 0.28 * abs(sin((a + t * 0.4 * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0)) * 6.0));
    float dP = abs(r - rad * petal) - 0.005 * mix(0.6, 1.8, z);
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.78, 1.0, z));
    vec3 cP = cosPalette(fi * 0.24 + z - t * 0.35, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
    col += cP * ((1.0 - smoothstep(0.0, px * 1.8, dP)) * 1.25 + exp(-max(dP, 0.0) * 26.0) * 0.55) * fade * hiBoost;
  }

  // 24 razor UV laser spokes radiating outward
  float spokeWave = abs(sin((a + t * 0.25) * 12.0)) * r;
  float spoke = (1.0 - smoothstep(0.0, px * 2.2, spokeWave - 0.003)) * smoothstep(0.08, 0.28, r);
  col += cosPalette(a / (2.0 * PI) - t * 0.5, vec3(0.62), vec3(0.45), vec3(1.0), vec3(0.3, 0.6, 0.9)) * spoke * 0.82 * hiBoost;

  // Controlled psychedelic hue-invert flash on strong beats
  float inv = step(0.72, fract(floor(t * 1.9) * 0.618)) * punch * uStrobeAmt * 0.65;
  col = mix(col, vec3(1.1) - col.bgr * 0.78, inv);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
