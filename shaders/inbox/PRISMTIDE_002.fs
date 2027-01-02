/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PRISMTIDE_002: Iridescent Spectrum Ocean with undulating 3D-perspective rainbow wireframe wave ridges rushing toward the viewer under a glowing prismatic crescent halo, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PRISMTIDE", "PSYCHEDELIC", "PRISM", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Ocean Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSwell", "LABEL": "Wave Swell", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Spectrum Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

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

  vec3 col = mix(vec3(0.025, 0.008, 0.048), vec3(0.004, 0.004, 0.014), smoothstep(0.0, 0.55, abs(uv.y - 0.06)));
  float hiBoost = 1.0 + uAudioHigh * 0.84;

  // Prismatic crescent halo above horizon
  vec2 sunP = uv - vec2(0.0, 0.16);
  float dHalo = abs(length(sunP) - 0.22) - 0.006;
  vec3 haloCol = cosPalette(atan(sunP.y, sunP.x) / 6.28318 + t * 0.2, vec3(0.62), vec3(0.46), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += haloCol * ((1.0 - smoothstep(0.0, px * 2.0, dHalo)) * 1.1 + exp(-max(dHalo, 0.0) * 24.0) * 0.58) * step(-0.02, uv.y) * hiBoost;

  // Stacked perspective rainbow wave ridges (14 lines)
  for (int i = 0; i < 14; i++) {
    float fi = float(i);
    float z = fract(fi / 14.0 - t * 0.24);
    float yLine = mix(0.02, -0.48, z * z);
    float amp = mix(0.012, 0.095, z * z) * uSwell * (1.0 + uAudioBass * 0.45);
    float freq = mix(10.0, 3.8, z);
    float w = sin(uv.x * freq + fi * 1.7 + t * 1.4) * amp + cos(uv.x * freq * 1.7 - t * 0.9) * amp * 0.35;
    float d = abs(uv.y - (yLine + w));
    float line = (1.0 - smoothstep(0.0, px * 1.9, d - 0.0025 * z)) * hiBoost;
    float glow = exp(-d * 34.0) * 0.42;
    vec3 wCol = cosPalette(z * 1.2 + uv.x * 0.3 - t * 0.2, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.92, 1.0, z));
    col += wCol * (line * 1.15 + glow) * fade;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
