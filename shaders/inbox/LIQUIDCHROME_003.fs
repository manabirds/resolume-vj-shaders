/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LIQUIDCHROME_003: Molten Gold & Copper Magma Wave with heavy churning metallic heightmap, incandescent glowing trough veins, crisp golden specular crests, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIQUIDCHROME", "ABSTRACT", "CHROME", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Melt Speed", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uHeatAmt", "LABEL": "Magma Heat", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float magmaH(vec2 p, float t, float bass) {
  vec2 q = p * (5.2 - bass * 0.35);
  float w1 = sin(q.x * 1.7 + t * 0.9 + cos(q.y * 1.6 - t * 0.6));
  float w2 = cos(q.y * 2.1 - t * 0.7 + sin(q.x * 1.9 + t * 0.5));
  float w3 = sin((q.x + q.y) * 2.8 + t * 1.1) * 0.42;
  return (w1 + w2 + w3) * 0.16;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.11);
  float e = max(px * 2.0, 0.005);
  float hC = magmaH(p, t, uAudioBass);
  float hX = magmaH(p + vec2(e, 0.0), t, uAudioBass);
  float hY = magmaH(p + vec2(0.0, e), t, uAudioBass);

  vec3 n = normalize(vec3((hC - hX) / e, (hC - hY) / e, 0.85));
  vec3 lDir = normalize(vec3(0.6, 0.7, 0.55));
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, normalize(lDir + vec3(0.0, 0.0, 1.0))), 0.0), 56.0);
  float fresnel = pow(1.0 - max(n.z, 0.0), 2.5);

  vec3 darkBronze = vec3(0.045, 0.018, 0.008);
  vec3 moltenGold = vec3(1.58, 1.08, 0.22);
  vec3 emberRed = vec3(1.52, 0.28, 0.06);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Glowing incandescent veins in troughs + golden specular crests
  float vein = smoothstep(0.05, -0.22, hC) * uHeatAmt;
  vec3 col = darkBronze * (0.35 + 0.65 * diff);
  col += emberRed * vein * 1.15;
  col += moltenGold * (fresnel * 0.95 + spec * 1.35) * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
