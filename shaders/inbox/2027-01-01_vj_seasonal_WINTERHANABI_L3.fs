/*{
  "DESCRIPTION": "WINTERHANABI_001 - Seasonal Winter Fireworks (Fuji Kawaguchiko Winter Fireworks, Jan 23-31, 2027) v3 Layer 3 transparent overlay with seam-free multi-shell chrysanthemum starbursts, glittering willow sparks, and audio-reactive neon-gold shimmer on pure black background",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEASONAL", "WINTERHANABI", "FIREWORKS", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uBurstDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.24, 1.0] },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.16, 0.88, 1.0, 1.0] },
    { "NAME": "uColorMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.68, 1.0] }
  ]
}*/

const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

// Single blooming chrysanthemum firework shell with seam-free radial filaments & crisp tip stars
vec3 hanabiShell(vec2 uv, vec2 center, float age, float shellSeed, float raysCount, vec3 mainCol, vec3 tipCol, float audioHigh) {
  // age in [0, 1]: crisp expand, gentle gravity droop, clean exponential fade
  float expand = 1.0 - exp(-age * 4.5);
  float radius = (0.09 + 0.25 * expand) * (0.82 + 0.30 * hash11(shellSeed + 1.3));
  float gravity = 0.14 * age * age;
  vec2 p = uv - center + vec2(0.0, gravity);

  float r = length(p);
  float a = atan(p.y, p.x);

  // Integer sector count + smooth sector taper eliminates any wedge or seam discontinuity
  float secFrac = (a + PI) / TAU * raysCount;
  float rayIdx = mod(floor(secFrac), raysCount);
  float localA = fract(secFrac) - 0.5;
  float wedgeFade = 1.0 - smoothstep(0.32, 0.49, abs(localA));
  float arcDist = abs(localA) * (TAU / raysCount) * max(r, 0.015);

  float rRnd = hash21(vec2(rayIdx, shellSeed * 7.1));
  float tipR = radius * (0.82 + 0.24 * rRnd);

  // Motion 1: Fine luminous radial trailing streaks extending outward from core
  float insideTip = 1.0 - smoothstep(tipR - 0.018, tipR + 0.012, r);
  float tailMask = smoothstep(tipR * 0.28, tipR * 0.90, r) * insideTip;
  float streak = exp(-arcDist * 195.0) * tailMask * wedgeFade;

  // Motion 2: Crisp incandescent tip stars twinkling at each filament end
  float dTip = length(vec2(r - tipR, arcDist));
  float twinkle = 0.58 + 0.42 * sin(age * 28.0 + rRnd * 41.0);
  float tipCore = exp(-dTip * 98.0) * twinkle * wedgeFade;
  float tipHalo = exp(-dTip * 36.0) * 0.26 * wedgeFade;

  // Secondary inner ring burst for classic Japanese chrysanthemum layered depth
  float innerR = radius * 0.54 * (0.86 + 0.18 * rRnd);
  float dInner = length(vec2(r - innerR, arcDist));
  float innerStar = exp(-dInner * 92.0) * 0.85 * twinkle * wedgeFade;

  // Tight ignition flash core
  float flash = exp(-r * 28.0) * exp(-age * 9.0) * 1.35;

  // Envelope: crisp ignition, clean lingering willow fade
  float env = smoothstep(0.0, 0.05, age) * exp(-max(age - 0.18, 0.0) * 3.1);

  vec3 c = mainCol * (streak * 1.35 + innerStar * (0.78 + 0.48 * audioHigh))
         + tipCol * (tipCore * 1.65 + tipHalo) * (0.85 + 0.60 * audioHigh)
         + mix(tipCol, vec3(1.0, 0.98, 0.92), 0.55) * flash;

  return c * env;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y) * uScale;
  float t = TIME * uSpeed;
  float beat = 1.0 + 0.22 * uAudioLow;

  // Pure black background for Layer 3 transparency
  vec3 col = vec3(0.0);

  // 5 staggered firework shells spanning full 16:9 canvas edge-to-edge
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float period = 2.6 + 0.45 * fi;
    float phaseOffset = fi * 0.37;
    float rawAge = fract(t / period + phaseOffset);
    float cycleId = floor(t / period + phaseOffset);
    float seed = cycleId * 13.7 + fi * 29.3;

    // Wide horizontal spread so 16:9 left/right edges stay vibrant
    float cx = -0.68 + fi * 0.34 + (hash11(seed + 2.1) - 0.5) * 0.22;
    float cy = -0.06 + 0.34 * hash11(seed + 5.7);

    // Integer ray count guarantees perfect wrap-around symmetry at +-PI
    float raysCount = floor(20.0 + 8.0 * hash11(seed + 9.4));
    float colSel = mod(fi + cycleId, 3.0);
    vec3 mainCol = colSel < 0.5 ? uColorGold.rgb : (colSel < 1.5 ? uColorCyan.rgb : uColorMagenta.rgb);
    vec3 tipCol = mix(uColorGold.rgb, vec3(1.0, 0.96, 0.86), 0.42);
    if (colSel < 0.5) {
      tipCol = mix(uColorCyan.rgb, vec3(1.0, 0.96, 0.86), 0.50);
    }

    float intensity = (0.76 + 0.26 * uBurstDensity) * beat;
    col += hanabiShell(uv, vec2(cx, cy), rawAge, seed, raysCount, mainCol, tipCol, uAudioHigh) * intensity;
  }

  // Delicate drifting ambient sparkle ash across full frame
  vec2 sg = uv * 12.0 + vec2(sin(t * 0.25) * 0.4, t * 0.35);
  vec2 sid = floor(sg);
  vec2 sc = fract(sg) - 0.5;
  float sr = hash21(sid);
  float smask = step(clamp(0.88 - 0.07 * uBurstDensity, 0.68, 0.95), sr);
  vec2 soff = (vec2(fract(sr * 17.3), fract(sr * 31.1)) - 0.5) * 0.28;
  float sd = length(sc - soff);
  float stwinkle = 0.45 + 0.55 * sin(t * (4.8 + sr * 5.0) + sr * 33.0);
  float ash = (exp(-sd * 42.0) + exp(-sd * 18.0) * 0.16) * exp(-sd * sd * 24.0) * smask * stwinkle;
  col += mix(uColorGold.rgb, vec3(1.0, 0.94, 0.82), 0.38) * ash * (0.78 + 0.60 * uAudioHigh);

  // v3 exponential shoulder roll-off, pure-black background, single-layer luminance alpha
  col *= uGlow * (0.94 + 0.22 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.025, 0.42, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
