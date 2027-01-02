/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SLIMEACID_002: Mutagen Bubble Vat with boiling domain-warped toxic green and UV-magenta ooze, analytic 2.5D normal specular highlights, glowing crater ring bursts, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SLIMEACID", "HORROR", "ACID", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Boil Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uMutate", "LABEL": "Warp Chaos", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Mutagen Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float gooH(vec2 p, float t, float mut) {
  vec2 q = p * 4.8;
  for (int i = 0; i < 3; i++) {
    float fi = float(i) + 1.0;
    q += (0.48 * mut / fi) * vec2(sin(q.y * fi * 1.25 + t * 1.15), cos(q.x * fi * 1.25 - t * 0.95));
  }
  return sin(q.x * 1.7 + q.y * 1.35) * 0.32 + cos(length(q) * 2.2 - t * 2.4) * 0.24;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float e = max(px * 1.8, 0.004);
  float hC = gooH(p, t, uMutate);
  float hX = gooH(p + vec2(e, 0.0), t, uMutate);
  float hY = gooH(p + vec2(0.0, e), t, uMutate);

  vec3 n = normalize(vec3((hC - hX) / e, (hC - hY) / e, 0.52));
  float spec = pow(max(dot(n, normalize(vec3(0.45, 0.65, 0.85))), 0.0), 64.0);
  float fresnel = pow(1.0 - max(n.z, 0.0), 2.4);

  vec3 toxicGreen = vec3(0.32, 1.68, 0.16);
  vec3 uvMagenta = vec3(1.58, 0.12, 0.92);
  vec3 sludge = vec3(0.015, 0.022, 0.014);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  float ridge = smoothstep(-0.18, 0.32, hC);
  vec3 col = mix(sludge, mix(toxicGreen * 0.75, uvMagenta * 0.92, smoothstep(-0.1, 0.4, hC)), ridge);
  col += toxicGreen * fresnel * 0.95 * hiBoost + vec3(1.62, 1.68, 1.50) * spec * 1.45 * hiBoost;

  // Bursting boiling bubble rings
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 bc = vec2(hash21(vec2(fi, 4.1)) - 0.5, hash21(vec2(fi, 8.7)) - 0.5) * 1.1;
    float ph = fract(t * (0.55 + 0.25 * fi * 0.2) + fi * 0.17);
    float rad = mix(0.02, 0.18 + uAudioBass * 0.05, ph);
    float dB = abs(length(p - bc) - rad) - 0.005;
    col += toxicGreen * ((1.0 - smoothstep(0.0, px * 2.0, dB)) + exp(-max(dB, 0.0) * 30.0) * 0.45) * (1.0 - ph) * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
