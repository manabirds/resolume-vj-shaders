/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_003: Heavy Crimson/Amber Hexagonal Turbine Iris Tunnel with 28 thick helical turbine LED fins across 3 monumental depth rings, 6-blade true hexagonal aperture shutter with armor bevels, warm gold double halo rings, counter-clockwise turbine spin, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.02, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Hex Iris Depth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBladeSpin", "LABEL": "Turbine Spin", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlowGain", "LABEL": "Thermal Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 18.0);
  float wideGlow = exp(-max(d, 0.0) * 4.5);
  return color * (core * 1.2 + midGlow * 0.58 + wideGlow * 0.24);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Heavy slow dramatic roll + bass pump
  float zoom = 1.0 - uAudioBass * 0.14;
  vec2 p = uv * zoom;
  p *= rot2(sin(t * 0.28) * 0.08 - t * 0.05);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Volcanic obsidian base
  vec3 col = vec3(0.024, 0.006, 0.005);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  vec3 crimson = vec3(1.54, 0.14, 0.18);
  vec3 amber = vec3(1.56, 0.66, 0.10);
  vec3 gold = vec3(1.60, 1.30, 0.36);

  // 28 thick helical turbine LED fins across 3 monumental depth rings
  float finCount = 28.0;
  float twistA = a + r * 0.85 - t * 0.32 * uBladeSpin;
  float aFin = (twistA + PI) / (2.0 * PI) * finCount;
  float finIdx = floor(aFin);
  float finF = abs(fract(aFin) - 0.5);
  float finRnd = hash21(vec2(finIdx, 7.9));
  float finBar = smoothstep(0.28, 0.09, finF);

  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float z = fract(t * 0.38 + fi / 3.0);
    float rad = mix(0.16, 1.32, z * z);
    float band = smoothstep(0.19 * z, 0.0, abs(r - rad));
    float pulse = 0.65 + 0.35 * sin(finIdx * 0.6 - t * 2.8 + fi * 2.1);
    float fade = smoothstep(0.0, 0.16, z) * (1.0 - smoothstep(0.76, 1.0, z));
    vec3 barCol = mix(crimson, amber, 0.5 + 0.5 * sin(fi * 1.8 + finRnd * 3.1));
    col += barCol * finBar * band * fade * pulse * (0.78 + finRnd * 0.32) * hiBoost;
  }

  // 6-blade true hexagonal aperture iris shutter
  float irisCycle = fract(t * 0.44);
  float irisSize = mix(0.20, 0.98, irisCycle * irisCycle) * (1.0 - uAudioBass * 0.06);
  float irisBand = 0.09 * mix(0.45, 1.5, irisCycle);
  vec2 hp = p * rot2(t * 0.18 * uBladeSpin);
  float dHexDist = abs(sdHexagon(hp, irisSize));
  float inHexIris = smoothstep(irisBand, irisBand * 0.62, dHexDist);
  float hexFade = smoothstep(0.04, 0.22, irisCycle) * (1.0 - smoothstep(0.78, 1.0, irisCycle));

  // Heavy dark armor shutter blade shading
  col = mix(col, vec3(0.032, 0.012, 0.010), inHexIris * hexFade * 0.86 * min(uIrisAmt, 1.1));

  // Hot amber bevel slit along hexagonal iris edges
  float dHexSlit = abs(dHexDist - irisBand * 0.85);
  col += multiGlow(dHexSlit, px * 1.8, amber, hiBoost) * hexFade * 0.72 * uIrisAmt;

  // Gold double hexagonal halo core rings around center cavity
  float coreRad1 = 0.20 + uAudioBass * 0.032;
  float coreRad2 = 0.255 + uAudioBass * 0.040;
  float dCore1 = abs(sdHexagon(hp, coreRad1)) - 0.0055;
  float dCore2 = abs(sdHexagon(hp * rot2(PI / 6.0), coreRad2)) - 0.0032;
  col += multiGlow(dCore1, px * 1.8, gold, hiBoost) * 0.95;
  col += multiGlow(dCore2, px * 1.8, amber, hiBoost) * 0.58;

  // Industrial hexagonal segmented inner dial ticks
  float ra = a - t * 0.35 * uBladeSpin;
  float ticks = smoothstep(0.74, 0.95, abs(sin(ra * 18.0)));
  float dTick = abs(r - 0.15) - 0.012;
  col += gold * (1.0 - smoothstep(0.0, px * 2.0, dTick)) * ticks * 0.50 * hiBoost;

  // Deep dark central turbine cavity
  col *= smoothstep(0.045, 0.12, r);

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
