/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_004: Prismatic 16-Blade Micro-Iris Tunnel with 72 micro-slim full-spectrum Cosine-Palette LED fins, silky 16-blade overlapping optical shutter, f-stop dial markings, razor-white central lens glint, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.18, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Shutter Depth", "TYPE": "float", "DEFAULT": 0.82, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  p *= rot2(sin(t * 0.3) * 0.07);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.006, 0.007, 0.016);
  vec3 whiteHot = vec3(1.54, 1.56, 1.64);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // 72 micro-slim full-spectrum rainbow LED fins across 4 depth rings
  float finCount = 72.0;
  float aFin = (a + PI) / (2.0 * PI) * finCount;
  float finIdx = floor(aFin);
  float finF = abs(fract(aFin) - 0.5);
  float finBar = smoothstep(0.10, 0.02, finF);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.48 + fi * 0.25);
    float rad = mix(0.14, 1.30, z * z);
    float band = smoothstep(0.12 * z, 0.0, abs(r - rad));
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.78, 1.0, z));
    vec3 barCol = cosPalette(finIdx / finCount + fi * 0.22 - t * 0.15, vec3(0.58), vec3(0.46), vec3(1.0), vec3(0.0, 0.33, 0.67));
    col += barCol * finBar * band * fade * (0.72 + 0.28 * sin(finIdx * 0.5 + t * 3.2)) * hiBoost;
  }

  // 16-blade silky overlapping aperture shutter
  float irisCycle = fract(t * 0.55);
  float bladeSeg = (2.0 * PI) / 16.0;
  float ba = mod(a + PI - t * 0.25, bladeSeg) - bladeSeg * 0.5;
  float polyR = cos(ba) * r;
  float irisTarget = mix(0.18, 1.05, irisCycle * irisCycle) * (1.0 - uAudioBass * 0.04);
  float bladeThick = 0.068 * mix(0.5, 1.4, irisCycle);
  float dBlade = abs(polyR - irisTarget) - bladeThick;
  float irisFade = smoothstep(0.04, 0.20, irisCycle) * (1.0 - smoothstep(0.78, 1.0, irisCycle));

  col = mix(col, vec3(0.010, 0.010, 0.018), (1.0 - smoothstep(-0.006, 0.006, dBlade)) * irisFade * 0.85 * min(uIrisAmt, 1.1));
  float dEdge = abs(abs(polyR - irisTarget) - bladeThick);
  col += whiteHot * ((1.0 - smoothstep(0.0, px * 1.6, dEdge)) + exp(-max(dEdge, 0.0) * 32.0) * 0.42) * irisFade * uIrisAmt * 0.62 * hiBoost;

  // Prismatic core ring + f-stop tick markings
  float coreRad = 0.22 + uAudioBass * 0.028;
  float dCore = abs(r - coreRad) - 0.004;
  vec3 coreCol = cosPalette(a / (2.0 * PI) + t * 0.2, vec3(0.65), vec3(0.38), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += coreCol * ((1.0 - smoothstep(0.0, px * 1.8, dCore)) * 1.15 + exp(-max(dCore, 0.0) * 30.0) * 0.48) * hiBoost;

  float fTicks = smoothstep(0.80, 0.96, abs(sin((a - t * 0.3) * 24.0)));
  col += whiteHot * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.165) - 0.010)) * fTicks * 0.48;

  // Deep central lens cavity + subtle star glint
  col *= smoothstep(0.04, 0.105, r);
  float glint = exp(-length(p - vec2(0.07, 0.07)) * 28.0) * 0.65 * hiBoost;
  col += whiteHot * glint;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
