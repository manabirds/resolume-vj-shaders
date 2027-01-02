/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KALEIDO_009: Solar Flare Mandala Kaleidoscope with 16-fold high-symmetry lotus/flame teardrop petals, blazing white-gold sun core, counter-spinning inner/outer shells, magenta/orange/gold flame palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flare Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Petal Fold", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "uGlowGain", "LABEL": "Solar Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float zoom = 1.0 - uAudioBass * 0.14;
  uv *= zoom;

  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);

  // Burgundy-black solar base
  vec3 col = vec3(0.022, 0.005, 0.008);
  vec3 solarOrange = vec3(1.56, 0.54, 0.10);
  vec3 magentaFlame = vec3(1.48, 0.16, 0.48);
  vec3 moltenGold = vec3(1.60, 1.24, 0.32);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // 3 counter-spinning lotus/flame mandala shells
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float fold = max(uSymmetry - fi * 4.0, 6.0);
    float shellA = a + t * (0.14 + fi * 0.06) * dir + sin(r * 4.0 - t * 0.8) * 0.14 * dir;
    float petal = abs(sin(shellA * fold * 0.5));
    float baseR = 0.16 + fi * 0.18 + uAudioBass * 0.04;
    float waveR = baseR + (0.10 + fi * 0.05) * pow(petal, 0.75);
    float dPetal = abs(r - waveR) - 0.0055;
    float core = (1.0 - smoothstep(0.0, px * 1.8, dPetal)) * hiBoost;
    float glow = exp(-max(dPetal, 0.0) * 26.0);
    vec3 sCol = i == 0 ? moltenGold : (i == 1 ? solarOrange : magentaFlame);
    col += sCol * (core * 1.2 + glow * 0.52) * (1.0 - fi * 0.16);
  }

  // Outward corona spark wave
  float sparkSeg = floor((a + PI) / (2.0 * PI) * 48.0);
  float srnd = hash21(vec2(sparkSeg, 8.7));
  float pulse = fract(r * 2.2 - t * (0.9 + srnd * 0.6) + srnd);
  float sparkDot = smoothstep(0.08, 0.0, abs(pulse - 0.5)) * smoothstep(0.08, 0.0, abs(fract((a + PI) / (2.0 * PI) * 48.0) - 0.5));
  col += moltenGold * sparkDot * smoothstep(0.16, 0.36, r) * hiBoost * 0.65;

  // Blazing white-gold sun core
  col += mix(moltenGold, vec3(1.62, 1.56, 1.38), exp(-r * 9.0)) * exp(-r * 5.2) * (0.85 + uAudioBass * 0.45);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
