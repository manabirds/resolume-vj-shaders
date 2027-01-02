/*{
  "DESCRIPTION": "HALOARRAY_003 - Full-bleed concentric halo ring array tunnel v3 (hero) with harmonic depth waves and edge-to-edge glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HALOARRAY", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.8, "MIN": 1.8, "MAX": 7.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.3 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.85, 0.18, 0.98, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.28, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec3 col = vec3(0.0);
  float pulse = 0.88 + 0.32 * uAudioLow;


  // 7 overlapping harmonic halo rings spanning full 16:9 frame
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float ang = fi * 0.89759 + t * 0.32;
    vec2 center = vec2(cos(ang), sin(ang * 1.3)) * (0.28 + 0.18 * sin(t * 0.45 + fi));
    vec2 p = (uv - center) * uScale;
    float d = length(p);
    float ringFreq = 2.6 + 0.4 * mod(fi, 3.0);
    float wave = fract(d * ringFreq * 0.42 - t * (0.48 + 0.08 * fi) * 0.5);
    float band = exp(-abs(wave - 0.5) * 18.0);
    float halo = exp(-abs(wave - 0.5) * 4.5) * 0.38;


    vec3 tint = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(fi * 1.2 + t * 0.55));
    col += tint * (band * 0.95 + halo) * 0.45;
  }


  // Secondary micro-node ring highlights reacting to high frequencies
  float r = length(uv * uScale);
  float a = atan(uv.y, uv.x);
  float nodes = exp(-abs(sin(a * 12.0 + r * 2.5 - t * 1.6)) * 18.0) * exp(-abs(fract(r * 0.5 - t * 0.35) - 0.5) * 12.0);
  col += mix(uColorGold.rgb, vec3(1.0), 0.35) * nodes * (0.75 + 0.65 * uAudioHigh);


  // Subtle ambient energy across the full frame
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.11;
  col *= uGlow * pulse;


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}