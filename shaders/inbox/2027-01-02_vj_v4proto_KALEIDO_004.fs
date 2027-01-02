/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero v4 Prototype: Ultra-High-Resolution Kaleidoscope & Prism Particle Bloom with polar mirror folding, 3-layer crystalline shards, S-curve radial bloom, Cosine Palette high-saturation spectrum, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.3, "MAX": 2.5 },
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


// Multi-layer fake glow for razor-sharp core + saturated prism halo
vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 20.0);
  float wideGlow = exp(-max(d, 0.0) * 5.0);
  return color * (core * 1.25 + midGlow * 0.58 + wideGlow * 0.22);
}


// Elongated diamond/crystal shard SDF
float sdDiamond(vec2 p, vec2 b) {
  p = abs(p);
  float h = clamp((-2.0 * b.x * p.x + 2.0 * b.y * p.y) / (b.x * b.x + b.y * b.y + 1e-5), -1.0, 1.0);
  vec2 q = p - 0.5 * vec2(b.x * (1.0 - h), b.y * (1.0 + h));
  return length(q) * sign(p.x * b.y + p.y * b.x - b.x * b.y);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;


  // Bass-driven breathing zoom and gentle rotation
  float zoom = 1.0 - uAudioBass * 0.14;
  uv *= zoom;
  uv *= rot2(t * 0.08);


  // Polar mirror folding (kaleidoscope)
  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float seg = (2.0 * PI) / max(uSymmetry, 4.0);


  // Subtle S-curve radial swirl
  a += sin(r * 4.2 - t * 0.65) * (0.28 + uAudioBass * 0.18);
  a = mod(a, seg) - seg * 0.5;
  a = abs(a);


  vec2 kUv = vec2(cos(a), sin(a)) * r;


  // Deep obsidian base for maximum HDR contrast
  vec3 col = vec3(0.006, 0.008, 0.018);


  // 3 layers of crystalline prism shards & radial petals
  for (int layer = 0; layer < 3; layer++) {
    float lf = float(layer);
    float scale = 5.5 + lf * 3.8;
    vec2 p = kUv * scale;
    p.x -= t * (0.65 + lf * 0.35 + uAudioBass * 0.25);
    p *= rot2(0.25 * lf + sin(t * 0.3 + lf) * 0.12);


    vec2 cell = floor(p);
    vec2 f = fract(p) - 0.5;
    float rnd = hash21(cell + lf * 17.31);


    // Local rotation & offset per crystal shard
    vec2 sp = f - vec2((rnd - 0.5) * 0.3, (fract(rnd * 7.13) - 0.5) * 0.3);
    sp *= rot2(rnd * 6.2831 + t * (0.5 + rnd * 0.8));


    // Elongated crystal shard SDF
    vec2 dim = vec2(0.18 + 0.14 * rnd, 0.045 + 0.035 * fract(rnd * 3.7));
    float d = sdDiamond(sp, dim);


    // High-saturation prism Cosine Palette
    float hueShift = rnd * 0.85 + r * 0.45 - t * 0.12 + lf * 0.2;
    vec3 prismCol = cosPalette(
      hueShift,
      vec3(0.55, 0.52, 0.58),
      vec3(0.48, 0.48, 0.46),
      vec3(1.0, 1.0, 1.0),
      vec3(0.00, 0.33, 0.67)
    );


    float hiSpark = 1.0 + uAudioHigh * (0.75 + 0.5 * rnd);
    float depthFade = exp(-lf * 0.28) * smoothstep(0.02, 0.22, r);
    col += multiGlow(d, px * scale, prismCol, hiSpark) * depthFade * 0.58;
  }


  // Luminous radial central blossom core
  float petal = abs(sin(a * uSymmetry * 0.5 + r * 6.0 - t * 1.1));
  float dPetal = abs(r - (0.12 + 0.08 * petal + uAudioBass * 0.04));
  vec3 coreCol = cosPalette(r * 1.4 - t * 0.2, vec3(0.65), vec3(0.35), vec3(1.0), vec3(0.05, 0.35, 0.72));
  col += multiGlow(dPetal, px * 2.2, coreCol, 1.0 + uAudioHigh * 0.8) * exp(-r * 2.4) * 0.75;


  // Apply glow gain
  col *= uGlowGain;


  // v3/v4 Tonemap + v4 anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}