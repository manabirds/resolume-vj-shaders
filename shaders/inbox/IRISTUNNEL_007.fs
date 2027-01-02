/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_007: Gold-Emerald DSLR Aperture Stack with 5 concentric overlapping 7-blade curved iris shutter stages, machined gold bevel edges, deep emerald radial LED backlight fins, crisp central optical cavity, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Shutter Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uBlades", "LABEL": "Blade Count", "TYPE": "float", "DEFAULT": 7.0, "MIN": 5.0, "MAX": 12.0 },
    { "NAME": "uGlowGain", "LABEL": "Optic Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);
  float nB = max(floor(uBlades + 0.5), 5.0);

  vec3 emerald = vec3(0.12, 1.56, 0.88);
  vec3 gold = vec3(1.62, 1.24, 0.30);
  vec3 darkBlade = vec3(0.018, 0.032, 0.028);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Emerald LED radial backlight fins
  float finBar = smoothstep(0.24, 0.04, abs(fract((a + PI) / (2.0 * PI) * 32.0) - 0.5));
  vec3 col = vec3(0.005, 0.012, 0.010);
  col += emerald * finBar * exp(-abs(r - 0.36) * 4.5) * (0.75 + 0.25 * sin(r * 26.0 - t * 4.0)) * hiBoost;

  // 5 concentric overlapping curved aperture shutter stages
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float z = fract(t * 0.38 + fi * 0.2);
    float rad = mix(0.09, 0.92, z * z);
    float twist = t * (0.35 + fi * 0.08) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0);
    float seg = 2.0 * PI / nB;
    float ba = mod(a + twist + PI, seg) - seg * 0.5;
    // Polygonal slightly curved shutter aperture edge
    float polyR = rad / max(cos(ba * 0.88), 0.45);
    float dEdge = r - polyR;
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.84, 1.0, z));
    float ringBand = smoothstep(0.09 * z + 0.01, 0.0, abs(dEdge - 0.035 * z));
    float seam = smoothstep(0.06, 0.0, abs(ba + seg * 0.45)) * step(0.0, dEdge) * smoothstep(0.16 * z, 0.0, dEdge);
    float goldEdge = (1.0 - smoothstep(0.0, px * 2.0, abs(dEdge) - 0.003)) + exp(-abs(dEdge) * 44.0) * 0.52;
    col = mix(col, darkBlade, ringBand * fade * 0.72);
    col += gold * (goldEdge + seam * 0.75) * fade * hiBoost;
  }

  // Deep central lens aperture core ring
  col += gold * exp(-abs(r - 0.14) * 46.0) * (1.1 + uAudioBass * 0.45);
  col *= smoothstep(0.04, 0.10, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
