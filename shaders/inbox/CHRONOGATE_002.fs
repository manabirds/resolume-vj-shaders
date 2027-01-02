/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CHRONOGATE_002: Cyber Chrono Wormhole Portal with counter-rotating segmented time-zone arcs at 3 speeds, radial cyan/magenta warp ticks, pulsing singularity iris core, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHRONOGATE", "PORTAL", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uRingCount", "LABEL": "Ring Layers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uGlowGain", "LABEL": "Portal Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.004);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.008, 0.006, 0.024);
  vec3 cyan = vec3(0.08, 1.26, 1.62);
  vec3 magenta = vec3(1.56, 0.18, 0.88);
  vec3 whiteHot = vec3(1.52, 1.56, 1.64);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // Counter-rotating segmented time-zone arcs
  for (int i = 0; i < 9; i++) {
    float fi = float(i);
    if (fi >= uRingCount) break;
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float rad = 0.13 + fi * 0.058 + uAudioBass * 0.02;
    float ra = a + t * (0.45 + fi * 0.16) * dir;
    float arcM = smoothstep(-0.35, -0.15, sin(ra * (2.0 + mod(fi, 4.0)) + fi * 1.9));
    float dRing = abs(r - rad) - (0.008 - fi * 0.0004);
    float core = (1.0 - smoothstep(0.0, px * 1.8, dRing)) * hiBoost;
    float glow = exp(-max(dRing, 0.0) * 32.0);
    vec3 rCol = mod(fi, 2.0) < 0.5 ? cyan : magenta;
    col += rCol * (core * 1.18 * arcM + glow * 0.48 * (0.25 + 0.75 * arcM));
  }

  // Forward zooming radial chrono ticks
  float tickZ = fract(r * 3.0 - t * 1.2);
  float tickM = smoothstep(0.82, 0.96, abs(sin(a * 24.0 + t * 0.5)));
  float band = smoothstep(0.08, 0.0, abs(tickZ - 0.5));
  col += whiteHot * tickM * band * smoothstep(0.14, 0.35, r) * 0.45 * hiBoost;

  // Pulsing singularity core eye
  float eyeR = 0.085 + 0.02 * sin(t * 3.0) + uAudioBass * 0.025;
  float dEye = abs(r - eyeR) - 0.004;
  col += whiteHot * ((1.0 - smoothstep(0.0, px * 1.8, dEye)) + exp(-max(dEye, 0.0) * 24.0) * 0.72);
  col *= smoothstep(0.03, eyeR * 0.88, r);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
