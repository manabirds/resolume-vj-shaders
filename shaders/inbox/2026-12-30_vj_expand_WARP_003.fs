/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Hyperspace Warp Starlight Rings & Prismatic Slipstream Tunnel with blazing radial speed lines (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["WARP", "TUNNEL", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.45, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSpread", "LABEL": "Color Spread", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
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
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * (uSpeed + uAudioBass * 0.9);


  vec3 col = vec3(0.01, 0.012, 0.03);
  vec3 cyan = vec3(0.08, 0.95, 1.52);
  vec3 violet = vec3(0.88, 0.18, 1.52);
  vec3 gold = vec3(1.42, 0.92, 0.22);
  vec3 whiteHot = vec3(1.48, 1.50, 1.58);


  // Radial hyperspace streaks
  float seg = 48.0;
  float aId = floor((a + PI) / (2.0 * PI) * seg);
  float aF = fract((a + PI) / (2.0 * PI) * seg) - 0.5;
  float rnd = hash21(vec2(aId, 7.3));


  float radialZ = 1.0 / (r + 0.08) - t * (1.8 + rnd * 1.6);
  float streak = exp(-abs(aF) * 18.0) * smoothstep(0.15, 0.85, fract(radialZ * 0.45));
  float depthFade = exp(-r * 0.65) * (1.0 - exp(-r * 4.5));


  vec3 sCol = mix(cyan, violet, smoothstep(0.2, 0.8, rnd) * (0.4 + 0.6 * uSpread));
  if (rnd > 0.82) sCol = mix(sCol, gold, 0.65);


  col += sCol * streak * depthFade * (1.1 + uAudioBass * 0.65) * uGlowGain;


  // Slipstream shockwave rings
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float ringPos = fract(t * 0.35 + fi / 6.0);
    float ringR = pow(ringPos, 1.65) * 1.65;
    float dRing = abs(r - ringR);
    float ringGlow = exp(-dRing * 28.0) * (1.0 - ringPos) * (0.55 + uAudioBass * 0.65);
    col += mix(cyan, violet, ringPos) * ringGlow * 0.55 * uGlowGain;
  }


  // Horizon plasma core
  col += whiteHot * exp(-r * 7.2) * (0.7 + uAudioBass * 0.8) * uGlowGain;
  col += cyan * exp(-r * 2.8) * 0.35;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
