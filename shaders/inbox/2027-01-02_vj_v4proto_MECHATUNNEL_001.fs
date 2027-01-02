/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero v4 Prototype: Mechanical Industrial Tunnel with 3/6-fold symmetric cylindrical pillars, triangular yellow neon gates, dark gunmetal panels, beat-synced 2D HUD chevron/diamond flash cuts, Cosine Palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uHudCutAmt", "LABEL": "HUD Flash Amt", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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


// Multi-layer fake glow
vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 18.0);
  float wideGlow = exp(-max(d, 0.0) * 4.5);
  return color * (core * 1.15 + midGlow * 0.55 + wideGlow * 0.20);
}


// Equilateral triangle SDF
float sdEqTriangle(vec2 p, float r) {
  const float k = 1.7320508;
  p.x = abs(p.x) - r;
  p.y = p.y + r / k;
  if (p.x + k * p.y > 0.0) p = vec2(p.x - k * p.y, -k * p.x - p.y) / 2.0;
  p.x -= clamp(p.x, -2.0 * r, 0.0);
  return -length(p) * sign(p.y);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;


  // Bass-driven camera roll and slight breathing
  float roll = sin(t * 0.45) * 0.22 + uAudioBass * 0.08 * sin(t * 3.0);
  vec2 p = uv * rot2(roll);


  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);


  // Pseudo-3D depth coordinate along tunnel
  float z = 1.15 / r;
  float zScroll = z + t * (3.2 + uAudioBass * 1.6);


  // 6-fold polar folding for cylindrical pillars & structural ribs
  float seg6 = (2.0 * PI) / 6.0;
  float a6 = mod(a + PI, seg6) - seg6 * 0.5;
  float absA6 = abs(a6);


  // Dark gunmetal industrial base
  vec3 col = vec3(0.012, 0.020, 0.042);


  // Industrial tunnel wall cells (panels, bolts, glowing slits)
  vec2 wallUv = vec2(a6 * 5.2, zScroll * 1.25);
  vec2 cell = floor(wallUv);
  vec2 f = fract(wallUv) - 0.5;
  float rnd = hash21(cell);


  // Metallic panel bevel shading
  float panelEdge = max(abs(f.x) - 0.46, abs(f.y) - 0.44);
  float shade = (0.35 + 0.65 * smoothstep(0.0, 0.08, -panelEdge)) * (0.65 + 0.35 * rnd);
  vec3 metalCol = vec3(0.025, 0.055, 0.115) * shade;
  float depthFade = exp(-z * 0.11);
  col += metalCol * depthFade;


  // Cyan-blue structural cylinder pillar ribs
  float dPillar = abs(absA6 - seg6 * 0.42) * r;
  vec3 cyanBlue = vec3(0.12, 0.68, 1.45);
  float hiBoost = 1.0 + uAudioHigh * 0.75;
  col += multiGlow(dPillar, px * 1.8, cyanBlue, hiBoost) * depthFade * 0.55;


  // Glowing horizontal slit vents on random cells
  float slitMask = step(0.62, rnd);
  float dSlit = max(abs(f.x) - 0.32, abs(f.y) - 0.06);
  vec3 slitCol = mix(cyanBlue, vec3(0.35, 0.95, 1.55), fract(rnd * 5.1));
  col += multiGlow(max(dSlit, 0.0) * 0.08, px * 2.0, slitCol, hiBoost) * slitMask * depthFade * 0.42;


  // 3-fold repeating yellow triangular neon gates flying toward camera
  vec3 neonYellow = vec3(1.55, 1.28, 0.12);
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float gateZ = fract(t * 0.48 + fi / 3.0);
    float scale = mix(0.06, 1.45, gateZ * gateZ) * (1.0 + uAudioBass * 0.08);
    vec2 gp = p * rot2(fi * 0.35 + sin(t * 0.3 + fi) * 0.12);
    float dTri = abs(sdEqTriangle(gp, scale)) - 0.008 * mix(0.4, 1.8, gateZ);
    float gFade = smoothstep(0.0, 0.18, gateZ) * (1.0 - smoothstep(0.75, 1.0, gateZ));
    col += multiGlow(dTri, px * 1.8, neonYellow, hiBoost) * gFade * 0.85;
  }


  // Beat-synced 2D HUD chevron / diagonal stripe flash cut
  float beatPos = t * 1.1;
  float beatPhase = fract(beatPos);
  float isCut = step(0.84, fract(floor(beatPos) * 0.37)) * exp(-beatPhase * 6.5);
  float hudPulse = max(isCut, smoothstep(0.72, 1.0, uAudioHigh) * 0.85) * uHudCutAmt;
  if (hudPulse > 0.01) {
    // Diagonal blue stripes + central diamond reticle
    float stripe = smoothstep(0.08, 0.02, abs(fract((uv.x + uv.y) * 9.0 - t * 4.0) - 0.5) - 0.18);
    float dia = 1.0 - smoothstep(0.0, px * 2.5, abs(abs(uv.x) + abs(uv.y) - 0.42) - 0.012);
    col += (cyanBlue * stripe * 0.38 + vec3(1.4, 1.5, 1.6) * dia * 0.9) * hudPulse;
  }


  // Apply glow gain
  col *= uGlowGain;


  // v3/v4 Tonemap + v4 anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}