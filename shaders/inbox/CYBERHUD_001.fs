/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_001: Active Cyber HUD & Geometric Glitch with 3 beat-switched scenes (LED dot rings + chevrons, interlocking stripe arcs, rotated diamond halftone HUD), virtual camera roll/fisheye, horizontal slice glitch, RGB split, Cosine Palette, resolution-independent AA, micro-dither, and Bass/High audio separation.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlitchAmt", "LABEL": "Glitch Amount", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "HUD Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float sdChevron(vec2 p, float dir) {
  p.x *= dir;
  p.x -= abs(p.y) * 0.85;
  return max(abs(p.x) - 0.018, abs(p.y) - 0.14);
}

// Evaluate 3 geometric HUD scenes at given UV
vec2 evalScene(vec2 p, int sceneId, float t, float px) {
  float dMain = 1e5;
  float dAccent = 1e5;

  if (sceneId == 0) {
    // Scene 0: Concentric LED dot rings + side chevrons
    float r = max(length(p), 0.0005);
    float a = atan(p.y, p.x);

    float ringIdx = floor(r * 9.0);
    float ringF = fract(r * 9.0) - 0.5;
    float segCount = 12.0 + ringIdx * 8.0;
    float segA = (a + PI) / (2.0 * PI) * segCount + t * (mod(ringIdx, 2.0) < 0.5 ? 1.2 : -1.2);
    float segF = fract(segA) - 0.5;
    vec2 cellP = vec2(ringF, segF * 0.55);
    float dotMask = step(0.18, hash21(vec2(ringIdx, floor(segA))));
    float dDots = length(cellP) - mix(0.05, 0.16, dotMask);
    float bandMask = abs(r - 0.42) - 0.28;
    dMain = max(dDots * 0.12, bandMask);

    // Side chevrons (<<< / >>>)
    vec2 cp = vec2(abs(p.x) - (0.58 + 0.06 * sin(t * 4.0)), p.y);
    float repX = fract(cp.x * 6.5 - t * 2.5) - 0.5;
    float c1 = sdChevron(vec2(repX * 0.16, cp.y), -1.0);
    dAccent = max(c1, abs(abs(p.x) - 0.68) - 0.18);
  } else if (sceneId == 1) {
    // Scene 1: Interlocking parallel-stripe arcs (yin-yang style)
    vec2 rp = p * rot2(t * 0.9);
    float r = max(length(rp), 0.0005);
    float a = atan(rp.y, rp.x);
    float wave = sin(a * 2.0 + r * 6.5 - t * 3.0);
    float stripe = abs(fract(r * 14.0 + wave * 0.35) - 0.5) - 0.18;
    float arcRing = abs(r - 0.36) - 0.22;
    dMain = max(stripe * 0.06, arcRing);

    // Inner/outer sharp framing rings
    dAccent = min(abs(r - 0.14) - 0.008, abs(r - 0.62) - 0.01);
  } else {
    // Scene 2: 45-degree rotated diamond + corner HUD brackets + halftone fill
    vec2 dp = p * rot2(PI * 0.25 + sin(t * 1.4) * 0.12);
    float dDia = abs(sdBox(dp, vec2(0.32, 0.32))) - 0.014;
    vec2 ht = fract(dp * 18.0) - 0.5;
    float dHt = length(ht) - 0.22;
    float fillArea = sdBox(dp, vec2(0.28, 0.28));
    dMain = min(dDia, max(dHt * 0.055, fillArea));

    // Corner HUD brackets
    vec2 bp = abs(p) - vec2(0.56, 0.34);
    float brkH = sdBox(bp - vec2(-0.08, 0.0), vec2(0.09, 0.012));
    float brkV = sdBox(bp - vec2(0.0, -0.08), vec2(0.012, 0.09));
    dAccent = min(brkH, brkV);
  }

  return vec2(dMain, dAccent);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Beat-synced scene switch (3 patterns)
  float beatPos = t * 0.85;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 8.0);

  // Active camera zoom, roll, and barrel/fisheye distortion
  float zoom = 1.05 - uAudioBass * 0.16 - switchPulse * 0.08;
  float roll = sin(t * 0.7) * 0.14 + (sceneId == 2 ? 0.08 * sin(t * 2.1) : 0.0);
  uv *= zoom;
  uv *= rot2(roll);
  float fisheyeK = 0.12 + uAudioBass * 0.26 + switchPulse * 0.14;
  uv *= 1.0 + fisheyeK * dot(uv, uv);

  // Horizontal slice glitch offset triggered on scene transitions & High audio
  float sliceId = floor(uv.y * 22.0 + t * 3.0);
  float sliceRnd = hash21(vec2(sliceId, floor(t * 10.0)));
  float glitchGate = step(0.78 - uAudioHigh * 0.25 - switchPulse * 0.2, sliceRnd);
  float glitchX = (sliceRnd - 0.5) * 0.16 * glitchGate * uGlitchAmt * (0.4 + uAudioHigh + switchPulse);
  uv.x += glitchX;

  // RGB chromatic aberration split
  float split = (0.004 + uAudioHigh * 0.018 + switchPulse * 0.014) * (0.5 + 0.5 * uGlitchAmt);
  vec2 dir = normalize(uv + vec2(0.0001, 0.0));

  vec2 dR = evalScene(uv + dir * split, sceneId, t, px);
  vec2 dG = evalScene(uv, sceneId, t, px);
  vec2 dB = evalScene(uv - dir * split, sceneId, t, px);

  // Resolution-independent AA + multi-layer fake glow
  float rCore = (1.0 - smoothstep(0.0, px * 1.8, min(dR.x, dR.y))) + exp(-max(min(dR.x, dR.y), 0.0) * 20.0) * 0.45;
  float gCore = (1.0 - smoothstep(0.0, px * 1.8, min(dG.x, dG.y))) + exp(-max(min(dG.x, dG.y), 0.0) * 20.0) * 0.45;
  float bCore = (1.0 - smoothstep(0.0, px * 1.8, min(dB.x, dB.y))) + exp(-max(min(dB.x, dB.y), 0.0) * 20.0) * 0.45;

  // Deep emerald-black base
  vec3 col = vec3(0.008, 0.022, 0.020);

  // Cosine Palette emerald-mint to cyan-white grading
  vec3 mint = cosPalette(
    float(sceneId) * 0.18 + TIME * 0.08,
    vec3(0.28, 0.72, 0.62),
    vec3(0.24, 0.36, 0.38),
    vec3(1.0),
    vec3(0.35, 0.12, 0.22)
  );

  vec3 hudRGB = vec3(rCore, gCore, bCore);
  float hiSpark = 1.0 + uAudioHigh * 0.65;
  col += (hudRGB * mint * 1.25 + vec3(gCore) * 0.35) * hiSpark * uGlowGain;

  // Subtle scanline grid texture across full 16:9 frame
  float scan = 0.92 + 0.08 * sin(gl_FragCoord.y * 1.5);
  col *= scan;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
