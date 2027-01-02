/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "NEONMECHA_003: Railgun Targeting Aperture with brutalist vertical magnetic accelerator rails, pulsing cyan capacitor charge bars, crisp crimson laser reticle, recoil strobe rings, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["NEONMECHA", "MECHA", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Charge Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRailGap", "LABEL": "Rail Width", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.12, "MAX": 0.36 },
    { "NAME": "uGlowGain", "LABEL": "Rail Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float gap = uRailGap + uAudioBass * 0.04;
  float ax = abs(p.x);
  float ay = abs(p.y);

  // Twin vertical magnetic rails
  float dRail = abs(ax - gap) - 0.022;
  float railMask = 1.0 - smoothstep(0.0, px * 2.0, dRail);
  float innerSeam = exp(-abs(ax - (gap - 0.026)) * 55.0);

  // Pulsing horizontal capacitor charge bars between rails
  float chargeY = fract(p.y * 10.0 - t * 3.8);
  float capBar = smoothstep(0.25, 0.32, chargeY) * smoothstep(0.88, 0.80, chargeY) * smoothstep(gap - 0.03, gap - 0.04, ax);
  float capBright = smoothstep(0.18, 0.0, abs(p.y - (fract(t * 0.8) - 0.5) * 1.1));

  // Center targeting reticle + recoil ring
  float r = max(length(p), 0.0005);
  float dRet = abs(r - 0.14) - 0.003;
  float dCross = min(abs(p.x), abs(p.y)) - 0.002;
  float recoilR = fract(t * 0.8) * 0.65;
  float dPulse = abs(r - recoilR) - 0.004;

  vec3 cyan = vec3(0.14, 1.56, 1.66);
  vec3 crimson = vec3(1.66, 0.16, 0.22);
  vec3 darkArmor = vec3(0.04, 0.05, 0.08);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.008, 0.014);
  col += cyan * capBar * (0.28 + 1.15 * capBright) * hiBoost;
  col += cyan * innerSeam * 1.15 * hiBoost;
  col = mix(col, darkArmor + vec3(0.28, 0.34, 0.42) * smoothstep(0.02, -0.02, ax - gap), railMask);
  col += crimson * ((1.0 - smoothstep(0.0, px * 1.8, dRet)) * 1.2 + (1.0 - smoothstep(0.0, px * 1.8, dCross)) * smoothstep(0.22, 0.08, r) * 0.85) * hiBoost;
  col += cyan * (1.0 - smoothstep(0.0, px * 2.2, dPulse)) * (1.0 - recoilR / 0.65) * 0.9 * hiBoost;
  col += vec3(1.62, 1.55, 1.58) * exp(-r * 24.0) * (0.9 + uAudioBass * 0.6);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
