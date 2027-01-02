/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KUMIKO_004: Kagome-Kumiko Perspective Tunnel with receding hexagonal lattice corridor curving toward a blazing golden-white sanctuary glow, warm amber lacquer wood ribs, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KUMIKO", "JAPANESE", "TUNNEL", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTwist", "LABEL": "Spiral Twist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uGlowGain", "LABEL": "Sanctuary Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.012);
  float a = atan(p.y, p.x) + uTwist * (0.35 / max(r, 0.08));
  vec2 tuv = vec2(a / (2.0 * PI) * 8.0, 0.78 / r + t * (1.3 + uAudioBass * 0.45));

  vec2 hr = vec2(1.0, 1.7320508);
  vec2 hh = hr * 0.5;
  vec2 ga = mod(tuv, hr) - hh;
  vec2 gb = mod(tuv - hh, hr) - hh;
  vec2 gv = dot(ga, ga) < dot(gb, gb) ? ga : gb;

  float hd = hexDist(gv);
  float d0 = abs(gv.x);
  float d1 = abs(gv.x * 0.5 + gv.y * 0.8660254);
  float d2 = abs(gv.x * 0.5 - gv.y * 0.8660254);
  float dLat = min(abs(hd - 0.5), min(d0, min(d1, d2)) * 0.92);

  float lw = max(px * 6.0, 0.028);
  float line = 1.0 - smoothstep(0.0, lw, dLat);
  float glow = exp(-dLat * 24.0) * 0.58;
  float depthFade = smoothstep(0.03, 0.25, r);

  vec3 gold = vec3(1.62, 1.22, 0.30);
  vec3 ember = vec3(1.58, 0.36, 0.12);
  vec3 cream = vec3(1.62, 1.52, 1.26);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  float pulse = 0.5 + 0.5 * sin(tuv.y * 2.2 - t * 2.8);
  vec3 col = vec3(0.020, 0.009, 0.006);
  col += mix(ember, gold, pulse) * (line * 1.15 + glow) * depthFade * hiBoost;
  col += cream * exp(-r * 8.5) * (1.15 + uAudioBass * 0.5);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
