/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SHOGATSU_003: Gold-Leaf Zuiun Cloud & Kamon Ring with layered auspicious golden lacquer wave bands, rotating circular Japanese crest framing, vermilion sun seal accents, and twinkling gold-leaf flakes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHOGATSU", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Cloud Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "LABEL": "Wave Layers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Lacquer Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  vec3 gold = vec3(1.62, 1.26, 0.30);
  vec3 vermilion = vec3(1.60, 0.18, 0.14);
  vec3 darkLac = vec3(0.025, 0.012, 0.008);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = darkLac;

  // Layered rolling gold-leaf auspicious cloud bands (Zuiun)
  float nL = floor(uLayers + 0.5);
  for (int i = 0; i < 8; i++) {
    if (float(i) >= nL) break;
    float fi = float(i);
    float baseY = -0.36 + fi * 0.14;
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float curl = 0.055 * sin(p.x * 7.5 + t * 0.9 * dir + fi * 1.6) + 0.025 * cos(p.x * 15.0 - t * 1.4);
    float yLine = baseY + curl;
    float edge = abs(p.y - yLine);
    float band = smoothstep(0.032, 0.0, edge);
    float rim = 1.0 - smoothstep(0.0, px * 2.2, abs(p.y - (yLine + 0.022)) - 0.004);
    vec3 lCol = mod(fi, 3.0) < 1.0 ? gold : (mod(fi, 3.0) < 2.0 ? vermilion * 0.85 : vec3(1.42, 1.16, 0.58));
    col = mix(col, lCol * 0.52, band * 0.65);
    col += gold * rim * 0.95 * hiBoost;
  }

  // Rotating circular Kamon crest centerpiece
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);
  float dRing = abs(r - (0.28 + uAudioBass * 0.02)) - 0.012;
  float petal = abs(r - (0.18 + 0.05 * cos(a * 8.0 + t * 0.8))) - 0.005;
  col = mix(col, darkLac * 1.4, smoothstep(0.28 + px, 0.27, r) * 0.86);
  col += gold * ((1.0 - smoothstep(0.0, px * 2.0, dRing)) * 1.25 + exp(-max(dRing, 0.0) * 32.0) * 0.5) * hiBoost;
  col += vermilion * (1.0 - smoothstep(0.0, px * 2.0, petal)) * 1.15 * hiBoost;
  col += gold * exp(-r * 16.0) * (0.95 + uAudioBass * 0.45);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
