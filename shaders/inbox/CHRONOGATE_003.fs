/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CHRONOGATE_003: Brutalist Eclipse Chronometer with stark pure-white/matte-black concentric eclipsing discs, razor scarlet sweeping hand, stepped beat-strobe dial ticks, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHRONOGATE", "PORTAL", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sweep Speed", "TYPE": "float", "DEFAULT": 1.10, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uEclipseOff", "LABEL": "Eclipse Shift", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.4 },
    { "NAME": "uGlowGain", "LABEL": "Contrast Gain", "TYPE": "float", "DEFAULT": 1.24, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.010, 0.010, 0.012);
  vec3 white = vec3(1.52, 1.52, 1.55);
  vec3 scarlet = vec3(1.62, 0.12, 0.14);
  float hiBoost = 1.0 + uAudioHigh * 0.72;

  // Outer stark dial ring & stepped minute ticks
  float dOuter = abs(r - 0.42) - 0.005;
  col += white * (1.0 - smoothstep(0.0, px * 1.8, dOuter)) * 0.95;
  float ticks = smoothstep(0.90, 0.98, abs(cos(a * 30.0)));
  float qTicks = smoothstep(0.94, 0.99, abs(cos(a * 2.0)));
  col += white * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.39) - 0.018)) * ticks * 0.72;
  col += scarlet * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.38) - 0.032)) * qTicks * 0.95 * hiBoost;

  // Eclipsing bright white corona & dark inner moon disc
  vec2 moonOff = vec2(cos(t * 0.65), sin(t * 0.65)) * 0.065 * uEclipseOff;
  float dSun = abs(r - 0.25) - 0.010;
  col += white * ((1.0 - smoothstep(0.0, px * 1.8, dSun)) * 1.2 + exp(-max(dSun, 0.0) * 20.0) * 0.58) * hiBoost;
  float moonMask = smoothstep(0.242, 0.236, length(p - moonOff));
  col = mix(col, vec3(0.006, 0.006, 0.008), moonMask * 0.96);

  // Subtle horizontal/vertical hourglass crossbars
  float dCross = min(max(abs(p.x) - 0.0025, abs(p.y) - 0.48), max(abs(p.y) - 0.0025, abs(p.x) - 0.48));
  col += white * (1.0 - smoothstep(0.0, px * 1.8, dCross)) * 0.35;

  // Razor stepped scarlet sweep hand
  float stepAng = -floor(t * 2.0) * (PI / 15.0) - smoothstep(0.0, 0.12, fract(t * 2.0)) * (PI / 15.0);
  float dHand = sdSegment(p, -vec2(cos(stepAng), sin(stepAng)) * 0.08, vec2(cos(stepAng), sin(stepAng)) * 0.40) - 0.004;
  col += scarlet * ((1.0 - smoothstep(0.0, px * 1.6, dHand)) * 1.3 + exp(-max(dHand, 0.0) * 32.0) * 0.52) * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
