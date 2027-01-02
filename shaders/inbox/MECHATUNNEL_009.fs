/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_009: Dual-Rail Hyperloop Tube with sleek arched industrial tunnel ribs, blazing twin magenta/white maglev floor rails, high-speed side marker LED strips, overhead steel truss portals, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Maglev Speed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uRailGlow", "LABEL": "Rail Intensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Tube Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  p.y -= 0.02 * sin(t * 2.2) * uAudioBass;
  float boxD = max(sdBox(p, vec2(0.0, 0.0)) + 0.01, max(abs(p.x) * 0.62, abs(p.y)));
  float z = 0.65 / max(boxD, 0.015);
  float zS = z + t * (3.8 + uAudioBass * 1.6);

  vec3 magenta = vec3(1.62, 0.14, 0.96);
  vec3 cyan = vec3(0.14, 1.48, 1.66);
  vec3 whiteHot = vec3(1.60, 1.58, 1.66);
  float hiBoost = 1.0 + uAudioHigh * 0.88;
  float depthFade = exp(-z * 0.09);

  vec3 col = vec3(0.008, 0.006, 0.022);

  // Twin perspective maglev floor rails
  float floorMask = smoothstep(0.0, -0.02, p.y);
  float rx = abs(p.x) / max(-p.y, 0.02);
  float dRail1 = abs(rx - 0.68);
  float dRail2 = abs(rx - 1.32);
  float rail = (exp(-dRail1 * 18.0) + exp(-dRail2 * 22.0) * 0.7) * floorMask * uRailGlow;
  col += mix(magenta, whiteHot, 0.4) * rail * depthFade * 1.25 * hiBoost;

  // High-speed side wall marker strips
  float sideMask = smoothstep(0.15, 0.35, abs(p.x));
  float ledBar = smoothstep(0.35, 0.85, sin(zS * 4.5)) * exp(-abs(p.y) * 18.0) * sideMask;
  col += cyan * ledBar * depthFade * 1.15 * hiBoost;

  // Flying arched overhead truss portals
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float gz = fract(t * 0.55 + fi / 6.0);
    float s = mix(0.05, 0.98, gz * gz);
    float dArch = abs(max(abs(p.x) * 0.62, abs(p.y)) - s) - mix(0.002, 0.011, gz);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.82, 1.0, gz));
    vec3 gc = mod(fi, 2.0) < 0.5 ? cyan : magenta;
    col += gc * ((1.0 - smoothstep(0.0, px * 2.0, dArch)) * 1.1 + exp(-max(dArch, 0.0) * 36.0) * 0.45) * fade * hiBoost;
  }

  col += whiteHot * exp(-length(p) * 18.0) * (0.95 + uAudioBass * 0.5);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
