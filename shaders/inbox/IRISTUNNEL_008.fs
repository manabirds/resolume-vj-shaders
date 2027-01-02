/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_008: Neon Laser-Grid Optic Bore with 36 dual-tone magenta and cyan optical fiber LED fins pulsing like a radial spectrum analyzer around a crisp faceted diamond shutter cavity, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uFinCount", "LABEL": "Fiber Count", "TYPE": "float", "DEFAULT": 36.0, "MIN": 18.0, "MAX": 60.0 },
    { "NAME": "uGlowGain", "LABEL": "Fiber Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  float nF = max(floor(uFinCount + 0.5), 18.0);
  float fa = (a + PI) / (2.0 * PI) * nF;
  float fIdx = floor(fa);
  float fLocal = abs(fract(fa) - 0.5);
  float finLine = smoothstep(0.16, 0.03, fLocal);
  float specH = 0.25 + 0.55 * abs(sin(fIdx * 0.45 - t * 2.8)) * (0.65 + 0.35 * hash21(vec2(fIdx, 7.3)));

  vec3 magenta = vec3(1.64, 0.14, 0.96);
  vec3 cyan = vec3(0.14, 1.52, 1.66);
  vec3 whiteHot = vec3(1.60, 1.58, 1.66);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.004, 0.018);

  // Receding optical fiber fin rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.5 + fi * 0.25);
    float rad = mix(0.14, 1.15, z * z);
    float band = smoothstep(0.16 * z * (0.6 + specH), 0.0, abs(r - rad));
    float fade = smoothstep(0.0, 0.16, z) * (1.0 - smoothstep(0.82, 1.0, z));
    vec3 fc = mod(fIdx + fi, 2.0) < 0.5 ? cyan : magenta;
    col += fc * finLine * band * fade * 1.15 * hiBoost;
  }

  // Faceted diamond shutter cavity in center
  vec2 dp = p * rot2(t * 0.42);
  float dDia = abs((abs(dp.x) + abs(dp.y)) * 0.7071 - (0.14 + uAudioBass * 0.03)) - 0.004;
  vec2 dp2 = p * rot2(-t * 0.42 + PI * 0.25);
  float dDia2 = abs((abs(dp2.x) + abs(dp2.y)) * 0.7071 - (0.175 + uAudioBass * 0.03)) - 0.003;
  col += whiteHot * ((1.0 - smoothstep(0.0, px * 1.8, dDia)) + exp(-max(dDia, 0.0) * 42.0) * 0.55) * hiBoost;
  col += magenta * ((1.0 - smoothstep(0.0, px * 1.8, dDia2)) + exp(-max(dDia2, 0.0) * 38.0) * 0.45) * hiBoost;

  // Inner void mask
  col *= smoothstep(0.04, 0.09, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
