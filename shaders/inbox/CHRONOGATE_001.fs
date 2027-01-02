/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CHRONOGATE_001: Astrolabe Brass Clock Portal with 12-hour Roman tick rings, sweeping hour/minute/second luminous hands, rotating outer gear teeth, deep cosmic navy and molten gold palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHRONOGATE", "PORTAL", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Clock Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGearAmt", "LABEL": "Gear Teeth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec3 col = mix(vec3(0.015, 0.022, 0.055), vec3(0.004, 0.006, 0.018), smoothstep(0.05, 0.95, r));
  vec3 gold = vec3(1.58, 1.18, 0.28);
  vec3 bronze = vec3(1.22, 0.62, 0.16);
  vec3 warmWhite = vec3(1.58, 1.52, 1.36);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Outer rotating gear teeth rim
  float gearWave = 0.028 * uGearAmt * smoothstep(-0.2, 0.2, sin(a * 24.0 + t * 0.4));
  float dGear = abs(r - (0.43 + gearWave)) - 0.006;
  col += bronze * ((1.0 - smoothstep(0.0, px * 1.8, dGear)) * 1.1 + exp(-max(dGear, 0.0) * 30.0) * 0.42) * hiBoost;

  // Inner concentric astrolabe rings
  float dR1 = abs(r - 0.36) - 0.004;
  float dR2 = abs(r - 0.24) - 0.003;
  float dR3 = abs(r - 0.12) - 0.0025;
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, min(dR1, dR2))) * 1.15 + exp(-max(min(dR1, dR2), 0.0) * 30.0) * 0.45) * hiBoost;
  col += warmWhite * (1.0 - smoothstep(0.0, px * 1.8, dR3)) * 0.85 * hiBoost;

  // 12 bold hour ticks + 60 fine minute ticks
  float hTicks = smoothstep(0.88, 0.98, abs(cos(a * 6.0)));
  float mTicks = smoothstep(0.92, 0.99, abs(cos(a * 30.0)));
  col += gold * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.325) - 0.022)) * hTicks * 0.95 * hiBoost;
  col += bronze * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.345) - 0.010)) * mTicks * 0.65;

  // Offset eccentric astrolabe ecliptic ring
  vec2 ep = (p * rot2(t * 0.32)) - vec2(0.08, 0.0);
  float dEcc = abs(length(ep) - 0.21) - 0.0035;
  col += bronze * ((1.0 - smoothstep(0.0, px * 1.8, dEcc)) + exp(-max(dEcc, 0.0) * 32.0) * 0.35) * 0.85;

  // Clock hands: hour, minute, second
  float sAng = -t * 1.6;
  float mAng = -t * 0.32;
  float hAng = -t * 0.08;
  float dSec = sdSegment(p, vec2(0.0), vec2(cos(sAng), sin(sAng)) * 0.34) - 0.003;
  float dMin = sdSegment(p, vec2(0.0), vec2(cos(mAng), sin(mAng)) * 0.28) - 0.006;
  float dHr  = sdSegment(p, vec2(0.0), vec2(cos(hAng), sin(hAng)) * 0.19) - 0.009;
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, min(dMin, dHr))) * 1.15 + exp(-max(min(dMin, dHr), 0.0) * 30.0) * 0.45) * hiBoost;
  col += warmWhite * ((1.0 - smoothstep(0.0, px * 1.6, dSec)) * 1.3 + exp(-max(dSec, 0.0) * 34.0) * 0.5) * hiBoost;

  // Center jewel pivot
  float dPivot = length(p) - (0.022 + uAudioBass * 0.010);
  col += warmWhite * ((1.0 - smoothstep(0.0, px * 1.8, dPivot)) + exp(-max(dPivot, 0.0) * 24.0) * 0.65);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
