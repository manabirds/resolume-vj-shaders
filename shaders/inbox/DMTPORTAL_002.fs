/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DMTPORTAL_002: Infinite Gothic Kaleidoscope Palace using log-polar recursive tiling, stained-glass UV magenta/gold/cyan/emerald light arches receding infinitely, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DMTPORTAL", "PSYCHEDELIC", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Dive Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Arch Count", "TYPE": "float", "DEFAULT": 10.0, "MIN": 6.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Palace Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.004);
  float a = atan(p.y, p.x);

  // Recursive log-polar coordinate tiling
  float arches = floor(uSymmetry + 0.5);
  vec2 lp = vec2(a / (2.0 * PI) * arches, log(r) * 1.45 - t * (0.85 + uAudioBass * 0.38));
  vec2 cid = floor(lp);
  vec2 f = fract(lp) - vec2(0.5, 0.0);

  // Pointed gothic arch SDF in log-polar cell
  float archX = abs(f.x);
  float archCurve = 0.92 - archX * archX * 3.4 - archX * 0.35;
  float dArch = abs(f.y - archCurve);
  float dPillar = abs(archX - 0.44);
  float dJewel = length(vec2(f.x, f.y - 0.38)) - 0.13;
  float dOrn = min(min(dArch, dPillar), abs(dJewel));

  float rnd = hash21(cid + 17.3);
  vec3 glassCol = cosPalette(cid.y * 0.22 + rnd * 0.4 - t * 0.18, vec3(0.56), vec3(0.48), vec3(1.0), vec3(0.85, 0.20, 0.55));
  vec3 goldTrim = vec3(1.58, 1.22, 0.34);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  float fill = smoothstep(archCurve, archCurve - 0.08, f.y) * smoothstep(0.44, 0.36, archX);
  float trim = (1.0 - smoothstep(0.0, max(px * 12.0, 0.032), dOrn)) + exp(-dOrn * 22.0) * 0.48;

  vec3 col = vec3(0.008, 0.004, 0.018);
  col += glassCol * fill * (0.35 + 0.65 * smoothstep(0.25, 0.0, abs(dJewel)));
  col += goldTrim * trim * 0.95 * hiBoost;
  col *= smoothstep(0.015, 0.12, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
