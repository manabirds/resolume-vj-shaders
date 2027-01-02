/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LIQUIDCHROME_002: Aurora Oil-Slick Iridescent Fluid with domain-warped viscous surface heightmap, analytic normal shading, rainbow thin-film Fresnel Cosine Palette on deep obsidian, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIQUIDCHROME", "ABSTRACT", "CHROME", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uWarpAmt", "LABEL": "Fluid Warp", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Aurora Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float fluidH(vec2 p, float t, float warp, float bass) {
  vec2 q = p * (4.4 + bass * 0.45);
  for (int i = 0; i < 3; i++) {
    float fi = float(i) + 1.0;
    q += (0.58 * warp / fi) * vec2(sin(q.y * fi + t * 0.8), cos(q.x * fi - t * 0.7));
  }
  return sin(q.x * 2.1 + q.y * 1.5) * 0.24 + cos(q.x * 1.3 - q.y * 1.9 + t * 0.5) * 0.18;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  float e = max(px * 2.0, 0.005);
  float hC = fluidH(p, t, uWarpAmt, uAudioBass);
  float hX = fluidH(p + vec2(e, 0.0), t, uWarpAmt, uAudioBass);
  float hY = fluidH(p + vec2(0.0, e), t, uWarpAmt, uAudioBass);

  vec3 n = normalize(vec3((hC - hX) / e, (hC - hY) / e, 0.85));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  float fresnel = pow(1.0 - max(dot(n, vDir), 0.0), 2.1);
  float spec = pow(max(dot(n, normalize(vec3(-0.5, 0.7, 0.5))), 0.0), 54.0);

  // Rainbow thin-film oil slick Cosine Palette
  vec3 film = cosPalette(hC * 1.4 + fresnel * 0.9 - t * 0.12, vec3(0.56), vec3(0.46), vec3(1.0), vec3(0.0, 0.33, 0.67));
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  vec3 col = vec3(0.008, 0.006, 0.016) + film * (0.25 + 1.15 * fresnel) * hiBoost;
  col += vec3(1.56, 1.58, 1.64) * spec * 1.25 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
