/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "NEONMECHA_001: Turbine Blade Rotor with counter-rotating sharp metallic jet fan blades over a roaring cyan/white afterburner core, machined steel rim ticks, hazard strobe accents, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["NEONMECHA", "MECHA", "CYBER", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "RPM Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBlades", "LABEL": "Blade Count", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uGlowGain", "LABEL": "Burner Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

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
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);
  float nB = max(floor(uBlades + 0.5), 6.0);

  // Foreground swept turbine fan blades
  float twist1 = r * 4.5 - t * 2.2;
  float blade1 = sin((a + twist1) * nB);
  float mBlade1 = smoothstep(-0.15, 0.25, blade1) * smoothstep(0.11, 0.14, r) * smoothstep(0.45, 0.42, r);
  float bevel1 = exp(-abs(blade1 - 0.25) * 14.0) * smoothstep(0.12, 0.14, r) * smoothstep(0.44, 0.42, r);

  // Counter-rotating deep stator blades
  float blade2 = sin((a - r * 3.0 + t * 1.4) * (nB + 4.0));
  float mBlade2 = smoothstep(0.1, 0.45, blade2) * smoothstep(0.08, 0.12, r) * smoothstep(0.44, 0.36, r);

  // Outer machined shroud ring + ticks
  float dShroud = abs(r - 0.445) - 0.012;
  float ticks = smoothstep(0.75, 0.92, sin(a * 36.0 + t * 0.4)) * (1.0 - smoothstep(0.0, px * 2.0, abs(r - 0.475) - 0.008));

  vec3 cyan = vec3(0.14, 1.48, 1.66);
  vec3 amber = vec3(1.62, 0.88, 0.16);
  vec3 steel = vec3(0.24, 0.28, 0.34);
  vec3 whiteHot = vec3(1.60, 1.64, 1.66);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.008, 0.010, 0.018);
  col += cyan * exp(-r * 6.5) * (1.45 + uAudioBass * 0.65);
  col += whiteHot * exp(-r * 16.0) * 1.25;
  col += vec3(0.08, 0.11, 0.16) * mBlade2 * 0.9;
  col = mix(col, steel * (0.35 + 0.65 * (0.5 + 0.5 * blade1)) + cyan * bevel1 * 0.55 * hiBoost, mBlade1 * 0.88);
  col += amber * ticks * 0.95 * hiBoost;
  col += cyan * (1.0 - smoothstep(0.0, px * 2.2, dShroud)) * 0.55 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
