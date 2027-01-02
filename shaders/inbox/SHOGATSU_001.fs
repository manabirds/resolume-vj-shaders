/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SHOGATSU_001: Hatsuhinode Rising Sunburst with auspicious vermilion and gold New Year sun rays radiating behind a stylized indigo Mt. Fuji silhouette, golden horizon haze, and drifting gold-leaf kinpaku confetti, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHOGATSU", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Ray Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRayCount", "LABEL": "Sun Rays", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 28.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 sunC = vec2(0.0, -0.06 + uAudioBass * 0.03);
  vec2 p = uv - sunC;
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  float nR = max(floor(uRayCount + 0.5), 8.0);
  float ray = smoothstep(-0.08, 0.14, sin(a * nR - t * 0.35));

  vec3 vermilion = vec3(1.58, 0.18, 0.12);
  vec3 gold = vec3(1.62, 1.26, 0.32);
  vec3 cream = vec3(1.62, 1.50, 1.22);
  vec3 indigo = vec3(0.04, 0.06, 0.18);
  vec3 deepLac = vec3(0.09, 0.015, 0.015);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Sunburst rays background
  vec3 col = mix(deepLac, mix(vermilion, gold, 0.42), ray * (0.48 + 0.52 * smoothstep(1.1, 0.1, r)));
  // Blazing rising sun disk
  float sunRad = 0.23 + uAudioBass * 0.03;
  float sunMask = 1.0 - smoothstep(sunRad - px * 2.0, sunRad + px * 2.0, r);
  col = mix(col, mix(vermilion * 1.15, cream, smoothstep(sunRad, 0.02, r) * 0.45), sunMask);
  col += gold * exp(-abs(r - sunRad) * 26.0) * 0.72 * hiBoost;

  // Stylized Mt. Fuji silhouette with snow cap
  float fujiSlope = -0.38 + 0.42 * exp(-abs(uv.x) * 3.8) - 0.04 * smoothstep(0.06, 0.0, abs(uv.x));
  float fujiMask = smoothstep(fujiSlope + px * 2.0, fujiSlope - px * 2.0, uv.y);
  float snowLine = -0.055 + 0.025 * sin(uv.x * 46.0);
  float snowMask = smoothstep(snowLine - px * 2.0, snowLine + px * 2.0, uv.y) * fujiMask;
  col = mix(col, indigo, fujiMask);
  col = mix(col, cream * (0.95 + 0.15 * hiBoost), snowMask);
  col += gold * exp(-abs(uv.y - fujiSlope) * 65.0) * 0.65 * hiBoost;

  // Drifting golden kinpaku leaf sparkles
  vec2 gp = uv * 11.0 + vec2(sin(t * 0.6) * 0.4, -t * 0.55);
  vec2 gc = floor(gp);
  vec2 gf = fract(gp) - 0.5;
  float gh = hash21(gc);
  float flake = smoothstep(0.14, 0.03, length(gf - (vec2(gh, fract(gh * 13.7)) - 0.5) * 0.55)) * step(0.80, gh);
  col += gold * flake * (0.75 + 0.35 * sin(t * 5.0 + gh * 24.0)) * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
