/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOFLESH_001: Breathing Arterial Vein Membrane with domain-warped organic crimson vessel networks pulsing over wet glossy dark tissue, heartbeat bass contraction, specular slime highlights, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOFLESH", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Heartbeat Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uVeinAmt", "LABEL": "Vein Density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Tissue Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float fleshField(vec2 p, float t, float amt, float pulse) {
  vec2 q = p * (3.6 * amt) * (1.0 - pulse * 0.14);
  for (int i = 0; i < 3; i++) {
    float fi = float(i) + 1.0;
    q += (0.52 / fi) * vec2(sin(q.y * fi * 1.2 + t * 0.9), cos(q.x * fi * 1.1 - t * 0.7));
  }
  float ridge = abs(sin(q.x * 1.6 + q.y * 1.1));
  return 1.0 - pow(ridge, 0.45);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Double-thump heartbeat rhythm
  float hb = fract(t * 0.9);
  float pulse = exp(-hb * 9.0) + 0.6 * exp(-max(hb - 0.18, 0.0) * 12.0) * step(0.18, hb) + uAudioBass * 0.65;

  float e = max(px * 2.0, 0.005);
  float hC = fleshField(uv, t, uVeinAmt, pulse);
  float hX = fleshField(uv + vec2(e, 0.0), t, uVeinAmt, pulse);
  float hY = fleshField(uv + vec2(0.0, e), t, uVeinAmt, pulse);

  vec3 n = normalize(vec3((hC - hX) / e, (hC - hY) / e, 0.75));
  float diff = max(dot(n, normalize(vec3(0.4, 0.6, 0.7))), 0.0);
  float spec = pow(max(dot(n, normalize(vec3(0.4, 0.6, 1.0))), 0.0), 42.0);

  vec3 darkTissue = vec3(0.08, 0.012, 0.018);
  vec3 arteryRed = vec3(1.52, 0.12, 0.14);
  vec3 wetSpec = vec3(1.62, 1.18, 1.12);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  vec3 col = darkTissue * (0.35 + 0.65 * diff);
  col += arteryRed * smoothstep(0.42, 0.92, hC) * (0.75 + 0.55 * pulse) * hiBoost;
  col += wetSpec * spec * 1.15 * hiBoost;
  col *= smoothstep(1.15, 0.25, length(uv));
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
