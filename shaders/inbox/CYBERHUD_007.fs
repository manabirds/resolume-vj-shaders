/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_007: Tactical Drone Target Lock HUD with corner L-brackets, rotating compass pitch ladder, triple-ring pulsing lock reticle in acid-green and amber, radar sweep beam, horizontal glitch slice offsets, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "HUD Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlitchAmt", "LABEL": "Glitch Jitter", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "HUD Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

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

  // Periodic subtle horizontal slice glitch
  float sl = floor(uv.y * 24.0);
  float sr = hash21(vec2(sl, floor(t * 9.0)));
  uv.x += (sr - 0.5) * 0.09 * step(0.84 - uAudioHigh * 0.25, sr) * uGlitchAmt;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 acid = vec3(0.42, 1.62, 0.24);
  vec3 amber = vec3(1.62, 1.08, 0.16);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.006, 0.016, 0.008);

  // Corner L-brackets
  vec2 bp = abs(p) - vec2(0.68, 0.36);
  float dBrk = min(sdBox(bp - vec2(-0.08, 0.0), vec2(0.09, 0.007)), sdBox(bp - vec2(0.0, -0.08), vec2(0.007, 0.09)));
  col += acid * ((1.0 - smoothstep(0.0, px * 1.8, dBrk)) * 1.1 + exp(-max(dBrk, 0.0) * 32.0) * 0.38) * hiBoost;

  // Side vertical pitch ladder bars
  float ladder = step(0.75, abs(sin(p.y * 42.0 - t * 2.5))) * smoothstep(0.32, 0.05, abs(p.y));
  float dLadder = abs(abs(p.x) - 0.44) - 0.018;
  col += amber * (1.0 - smoothstep(0.0, px * 2.0, dLadder)) * ladder * 0.78 * hiBoost;

  // Triple lock-on reticle rings with gaps
  float dR1 = abs(r - (0.12 + uAudioBass * 0.02)) - 0.003;
  float dR2 = abs(r - 0.23) - 0.0035;
  float gap2 = smoothstep(0.25, 0.45, abs(sin((a + t * 0.65) * 2.0)));
  float dR3 = abs(r - 0.31) - 0.0025;
  float ticks = smoothstep(0.78, 0.94, abs(sin((a - t * 0.35) * 24.0)));
  col += amber * ((1.0 - smoothstep(0.0, px * 1.8, dR1)) * 1.15 + (1.0 - smoothstep(0.0, px * 1.8, dR3)) * ticks * 0.7) * hiBoost;
  col += acid * (1.0 - smoothstep(0.0, px * 1.8, dR2)) * gap2 * 1.15 * hiBoost;

  // Radar wedge sweep
  float sw = fract((a + t * 1.8) / (2.0 * PI));
  col += acid * exp(-sw * 8.0) * smoothstep(0.32, 0.05, r) * 0.38 * hiBoost;

  // Crosshair ticks
  float dCross = min(abs(p.x), abs(p.y)) - 0.0018;
  float crossMask = smoothstep(0.04, 0.06, r) * smoothstep(0.20, 0.16, r);
  col += vec3(1.55, 1.62, 1.25) * (1.0 - smoothstep(0.0, px * 1.8, dCross)) * crossMask * hiBoost;
  col *= 0.92 + 0.08 * sin(gl_FragCoord.y * 1.8);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
