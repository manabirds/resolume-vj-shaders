/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_003: High-Speed 8-Fold Octagonal Turbine Tunnel with rotating fan blades, cyan/acid-green hexagonal neon gates, continuous high-speed barrel roll, strong beat-synced 2D multi-chevron flash cuts, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uHudCutAmt", "LABEL": "Chevron Cut", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uRollSpeed", "LABEL": "Barrel Roll", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlowGain", "LABEL": "Turbine Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

// Regular hexagon SDF
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

float sdChevron(vec2 p, float dir) {
  p.x *= dir;
  p.x -= abs(p.y) * 0.78;
  return max(abs(p.x) - 0.022, abs(p.y) - 0.24);
}

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 19.0);
  float wideGlow = exp(-max(d, 0.0) * 4.8);
  return color * (core * 1.2 + midGlow * 0.56 + wideGlow * 0.22);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // High-speed continuous barrel roll + bass surge zoom
  float roll = t * 0.65 * uRollSpeed + uAudioBass * 0.14 * sin(t * 2.5);
  vec2 p = uv * rot2(roll);

  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);

  // Pseudo-3D depth along octagonal turbine shaft
  float z = 1.08 / r;
  float zScroll = z + t * (4.1 + uAudioBass * 1.9);

  // 8-fold octagonal folding
  float seg8 = (2.0 * PI) / 8.0;
  float a8 = mod(a + PI, seg8) - seg8 * 0.5;
  float absA8 = abs(a8);

  // Deep slate-teal metallic base
  vec3 col = vec3(0.007, 0.024, 0.024);
  vec3 cyanTurb = vec3(0.08, 1.32, 1.58);
  vec3 acidGreen = vec3(0.18, 1.52, 0.58);
  vec3 mintCore = vec3(1.25, 1.60, 1.42);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Octagonal turbine wall panels + curved fan vanes
  vec2 wallUv = vec2(a8 * 6.5, zScroll * 1.45);
  vec2 cell = floor(wallUv);
  vec2 f = fract(wallUv) - 0.5;
  float rnd = hash21(cell);
  float panelShade = smoothstep(0.0, 0.08, -max(abs(f.x) - 0.45, abs(f.y) - 0.42));
  float depthFade = exp(-z * 0.095);
  col += vec3(0.016, 0.068, 0.062) * (0.35 + 0.65 * panelShade) * depthFade;

  // Spinning octagonal turbine blade edges
  float bladeA = mod(a + z * 0.22 - t * 1.4 * uRollSpeed, seg8) - seg8 * 0.5;
  float dBlade = abs(abs(bladeA) - seg8 * 0.38) * r;
  col += multiGlow(dBlade, px * 1.8, mix(cyanTurb, acidGreen, 0.5 + 0.5 * sin(z * 0.8 - t * 2.0)), hiBoost) * depthFade * 0.62;

  // Segmented cooling ring vents along shaft
  float ringVents = step(0.58, fract(zScroll * 0.65)) * step(0.35, rnd);
  float dRib = abs(absA8 - seg8 * 0.45) * r;
  col += multiGlow(dRib, px * 1.8, cyanTurb, hiBoost) * ringVents * depthFade * 0.46;

  // 4-fold advancing cyan/green hexagonal neon gates
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float gateZ = fract(t * 0.58 + fi * 0.25);
    float scale = mix(0.05, 1.38, gateZ * gateZ) * (1.0 + uAudioBass * 0.10);
    vec2 gp = p * rot2(-fi * 0.4 + t * 0.35 * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));
    float dHex = abs(sdHexagon(gp, scale)) - 0.009 * mix(0.45, 1.9, gateZ);
    float gFade = smoothstep(0.0, 0.15, gateZ) * (1.0 - smoothstep(0.76, 1.0, gateZ));
    vec3 gCol = mod(fi, 2.0) < 0.5 ? acidGreen : cyanTurb;
    col += multiGlow(dHex, px * 1.8, gCol, hiBoost) * gFade * 0.88;
  }

  // Aggressive 2D multi-chevron flash cuts sweeping inward
  float beatPos = t * 1.25;
  float beatPhase = fract(beatPos);
  float isCut = step(0.72, fract(floor(beatPos) * 0.53)) * exp(-beatPhase * 5.2);
  float hudPulse = max(isCut, smoothstep(0.62, 1.0, uAudioHigh) * 0.92) * uHudCutAmt;
  if (hudPulse > 0.01) {
    vec2 cp = vec2(abs(uv.x), uv.y);
    float chevRep = fract(cp.x * 4.5 + t * 3.8) - 0.5;
    float dChev = sdChevron(vec2(chevRep * 0.22, cp.y), -1.0);
    float chevBand = step(0.18, cp.x) * (1.0 - step(0.86, cp.x));
    float cMask = (1.0 - smoothstep(0.0, px * 2.2, dChev)) * chevBand;
    float coreHex = 1.0 - smoothstep(0.0, px * 2.4, abs(sdHexagon(uv, 0.28)) - 0.009);
    col += (acidGreen * cMask * 0.92 + mintCore * coreHex * 0.95) * hudPulse;
  }

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
