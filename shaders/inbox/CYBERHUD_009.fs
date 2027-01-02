/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_009: Hazard Breach Override HUD with crimson and white diagonal caution border strips, blinking hexagonal alert cells, sweeping warning ring, heavy split-frame strobe distortion, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Alert Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uStrobeAmt", "LABEL": "Strobe Gain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Alert Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float pulse = 0.65 + 0.35 * sin(t * 7.5);
  vec3 crimson = vec3(1.66, 0.14, 0.18);
  vec3 crispWhite = vec3(1.58, 1.54, 1.50);
  float hiBoost = 1.0 + uAudioHigh * 0.90;

  vec3 col = vec3(0.018, 0.004, 0.006);

  // Diagonal caution border stripes top & bottom
  float borderBand = smoothstep(0.32, 0.35, abs(p.y));
  float diag = smoothstep(0.45, 0.52, fract((p.x + p.y * 0.8) * 9.0 - t * 3.5));
  col += mix(crimson, crispWhite, 0.25 * uStrobeAmt) * diag * borderBand * 1.15 * hiBoost;
  col += crispWhite * (1.0 - smoothstep(0.0, px * 2.2, abs(abs(p.y) - 0.32) - 0.004)) * hiBoost;

  // Blinking hex alert grid inside safe zone
  vec2 gp = p * 5.2;
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(gp, r) - h;
  vec2 b = mod(gp - h, r) - h;
  vec2 ia = floor(gp / r);
  vec2 ib = floor((gp - h) / r);
  bool useA = dot(a, a) < dot(b, b);
  vec2 gv = useA ? a : b;
  vec2 id = useA ? ia * 2.0 : ib * 2.0 + vec2(1.0);
  float rnd = hash21(id + floor(t * 4.0));
  float hd = hexDist(gv);
  float hexEdge = 1.0 - smoothstep(0.42, 0.48, abs(hd - 0.02));
  float activeCell = step(0.66, rnd) * (1.0 - smoothstep(0.42, 0.46, hd));
  float innerZone = 1.0 - borderBand;
  col += crimson * (hexEdge * 0.22 + activeCell * 0.65 * pulse) * innerZone * hiBoost;

  // Central hazard diamond frame + sweeping X slash
  float dDia = abs((abs(p.x) + abs(p.y)) * 0.7071 - (0.21 + uAudioBass * 0.03)) - 0.006;
  float dX = min(abs(p.x - p.y), abs(p.x + p.y)) - 0.004;
  float xMask = smoothstep(0.16, 0.12, length(p));
  col += crispWhite * ((1.0 - smoothstep(0.0, px * 2.0, dDia)) * 1.25 + (1.0 - smoothstep(0.0, px * 2.0, dX)) * xMask * 1.1) * hiBoost;
  col += crimson * exp(-max(dDia, 0.0) * 32.0) * 0.72 * pulse * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
