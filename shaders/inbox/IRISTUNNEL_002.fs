/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_002: Ultra-Dense Cyan/White Optical Iris Tunnel with 60 slim radial LED fins across 5 depth rings, 8-blade sharp polygonal aperture shutter with crisp white bevels, triple cyan core rings, inner crosshair ticks, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Blade Contrast", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Cyan LED Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.5, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 24.0);
  float wideGlow = exp(-max(d, 0.0) * 5.8);
  return color * (core * 1.28 + midGlow * 0.56 + wideGlow * 0.20);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Brisk clockwise rotation + bass zoom kick
  float zoom = 1.0 - uAudioBass * 0.11;
  vec2 p = uv * zoom;
  p *= rot2(t * 0.08);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Cold steel-black base
  vec3 col = vec3(0.004, 0.013, 0.025);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  vec3 ledCyan = vec3(0.08, 1.28, 1.62);
  vec3 iceWhite = vec3(1.52, 1.60, 1.68);
  vec3 deepTeal = vec3(0.04, 0.56, 0.92);

  // 60 ultra-slim high-density radial LED fins across 5 depth rings
  float finCount = 60.0;
  float aFin = (a + PI) / (2.0 * PI) * finCount;
  float finIdx = floor(aFin);
  float finF = abs(fract(aFin) - 0.5);
  float finRnd = hash21(vec2(finIdx, 23.4));
  float finBar = smoothstep(0.11, 0.025, finF);

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float z = fract(t * 0.54 + fi * 0.20);
    float rad = mix(0.14, 1.32, z * z);
    float band = smoothstep(0.12 * z, 0.0, abs(r - rad));
    float strobe = 0.58 + 0.42 * sin(finIdx * 0.9 - t * 4.8 + fi * 2.1);
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.78, 1.0, z));
    vec3 barCol = mix(deepTeal, mix(ledCyan, iceWhite, step(0.72, finRnd)), 0.65 + 0.35 * sin(fi + finRnd * 4.0));
    col += barCol * finBar * band * fade * strobe * (0.78 + finRnd * 0.3) * hiBoost;
  }

  // 8-blade sharp angular polygonal iris shutter
  float irisCycle = fract(t * 0.62);
  float irisSnap = smoothstep(0.0, 0.35, irisCycle) * 0.5 + irisCycle * 0.5;
  float bladeSeg = (2.0 * PI) / 8.0;
  float ba = mod(a + PI + t * 0.22, bladeSeg) - bladeSeg * 0.5;
  float polyR = cos(ba) * r;
  float irisTarget = mix(0.18, 1.04, irisSnap * irisSnap) * (1.0 - uAudioBass * 0.05);
  float bladeThick = 0.075 * mix(0.5, 1.4, irisSnap);
  float dBlade = abs(polyR - irisTarget) - bladeThick;
  float irisFade = smoothstep(0.03, 0.18, irisCycle) * (1.0 - smoothstep(0.76, 1.0, irisCycle));

  float bladeMask = (1.0 - smoothstep(-0.008, 0.008, dBlade)) * irisFade;
  col = mix(col, vec3(0.006, 0.014, 0.028), bladeMask * 0.88 * min(uIrisAmt, 1.1));

  // Razor-sharp white bevel edge on 8-blade iris
  float dEdge = abs(abs(polyR - irisTarget) - bladeThick);
  col += multiGlow(dEdge, px * 1.6, iceWhite, hiBoost) * irisFade * 0.68 * uIrisAmt;

  // Triple segmented cyan core rings (soft arc glow, crisp core — no hard pie wedges)
  for (int k = 0; k < 3; k++) {
    float fk = float(k);
    float cRad = 0.175 + fk * 0.042 + uAudioBass * (0.018 + fk * 0.006);
    float cArc = smoothstep(-0.38 + fk * 0.18, -0.18 + fk * 0.18, sin(a * (3.0 + fk) + t * (fk == 1.0 ? -0.9 : 0.7)));
    float dCore = abs(r - cRad) - (0.0038 - fk * 0.0006);
    float core = (1.0 - smoothstep(0.0, px * 1.7, dCore)) * hiBoost;
    float glow = exp(-max(dCore, 0.0) * 34.0);
    vec3 cCol = k == 1 ? iceWhite : ledCyan;
    col += cCol * (core * 1.25 * cArc + glow * 0.55 * (0.22 + 0.78 * cArc)) * (0.9 - fk * 0.18);
  }

  // Fine inner crosshair ticks inside aperture
  float dCross = min(abs(p.x), abs(p.y)) - 0.002;
  float crossMask = smoothstep(0.06, 0.07, r) * (1.0 - smoothstep(0.135, 0.145, r));
  col += iceWhite * (1.0 - smoothstep(0.0, px * 1.8, dCross)) * crossMask * 0.58 * hiBoost;

  // Deep black lens cavity
  col *= smoothstep(0.035, 0.095, r);

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
