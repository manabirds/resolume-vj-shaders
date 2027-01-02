/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_004: Japanese Cyber Kamon HUD with 3 beat-switched scenes (Seigaiha-inspired concentric wave fan lattice, stylized Torii gate lock-on crosshair, 8-petal circular Kamon emblem with outer dial ticks), diagonal slice glitch, vermilion/imperial gold palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlitchAmt", "LABEL": "Diag Glitch", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Lacquer Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

// Returns (vermilionDist, goldDist)
vec2 evalKamonScene(vec2 p, int sceneId, float t) {
  float dV = 1e5;
  float dG = 1e5;
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  if (sceneId == 0) {
    // Scene 0: Seigaiha concentric wave arcs + vertical side frame ticks
    vec2 wp = p * 4.5 + vec2(0.0, t * 0.35);
    float row = floor(wp.y);
    wp.x += mod(row, 2.0) * 0.5;
    vec2 cell = fract(wp) - vec2(0.5, 0.0);
    float wr = max(length(cell), 0.0005);
    float waveRings = abs(fract(wr * 3.0) - 0.5) / 3.0 - 0.025;
    float bound = max(r - 0.58, 0.0);
    dV = max(waveRings / 4.5, bound > 0.0 ? bound : -1.0);
    dG = abs(r - 0.58) - 0.008;

    vec2 bp = vec2(abs(p.x) - 0.72, p.y);
    float ticks = max(abs(bp.x) - 0.025, abs(fract(bp.y * 10.0) - 0.5) * 0.08 - 0.008);
    dG = min(dG, max(ticks, abs(bp.y) - 0.38));
  } else if (sceneId == 1) {
    // Scene 1: Stylized Torii gate crosshair + outer framing square
    vec2 tp = p;
    float topBar = sdBox(tp - vec2(0.0, 0.24), vec2(0.38 + 0.04 * abs(tp.x), 0.022));
    float subBar = sdBox(tp - vec2(0.0, 0.14), vec2(0.29, 0.016));
    float pillars = sdBox(vec2(abs(tp.x) - 0.20, tp.y + 0.04), vec2(0.020, 0.28));
    float centerStrut = sdBox(tp - vec2(0.0, 0.19), vec2(0.014, 0.045));
    dV = min(min(topBar, subBar), min(pillars, centerStrut));

    vec2 frameP = abs(p) - vec2(0.52, 0.36);
    float brk = min(sdBox(frameP - vec2(-0.08, 0.0), vec2(0.08, 0.009)),
                    sdBox(frameP - vec2(0.0, -0.08), vec2(0.009, 0.08)));
    dG = min(brk, abs(r - 0.44) - 0.005);
  } else {
    // Scene 2: 8-petal circular Kamon emblem + rotating outer ticks
    vec2 kp = p * rot2(t * 0.35);
    float ka = atan(kp.y, kp.x);
    float petalR = 0.28 + 0.095 * cos(ka * 8.0);
    float dPetal = abs(r - petalR) - 0.010;
    float dInner = abs(r - (0.14 + 0.03 * cos(ka * 8.0 + PI))) - 0.007;
    float dOuter = abs(r - 0.48) - 0.008;
    float ticks = max(abs(r - 0.54) - 0.022, abs(sin(ka * 16.0 - t * 0.8)) * 0.04 - 0.012);
    dV = min(dPetal, dInner);
    dG = min(dOuter, ticks);
  }

  return vec2(dV, dG);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float beatPos = t * 0.68;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 6.5);

  float zoom = 1.04 - uAudioBass * 0.14 - switchPulse * 0.06;
  uv *= zoom;
  uv *= rot2(sin(t * 0.38) * 0.07);

  // Diagonal slice glitch
  float diagId = floor((uv.x + uv.y) * 18.0 - t * 2.2);
  float diagRnd = hash21(vec2(diagId, floor(t * 9.0)));
  float gGate = step(0.81 - uAudioHigh * 0.24 - switchPulse * 0.2, diagRnd);
  float shift = (diagRnd - 0.5) * 0.13 * gGate * uGlitchAmt * (0.4 + uAudioHigh + switchPulse);
  uv += vec2(shift, -shift * 0.6);

  float split = (0.003 + uAudioHigh * 0.016 + switchPulse * 0.012) * (0.5 + 0.5 * uGlitchAmt);
  vec2 dir = normalize(uv + vec2(0.0001, 0.0));

  vec2 dR = evalKamonScene(uv + dir * split, sceneId, t);
  vec2 dG = evalKamonScene(uv, sceneId, t);
  vec2 dB = evalKamonScene(uv - dir * split, sceneId, t);

  float vCore = (1.0 - smoothstep(0.0, px * 1.8, dG.x)) + exp(-max(dG.x, 0.0) * 26.0) * 0.48;
  float gCore = (1.0 - smoothstep(0.0, px * 1.8, dG.y)) + exp(-max(dG.y, 0.0) * 26.0) * 0.48;
  float caR = (1.0 - smoothstep(0.0, px * 1.8, min(dR.x, dR.y))) * 0.36;
  float caB = (1.0 - smoothstep(0.0, px * 1.8, min(dB.x, dB.y))) * 0.22;

  // Warm lacquer-obsidian base
  vec3 col = vec3(0.024, 0.008, 0.007);
  vec3 vermilion = vec3(1.56, 0.22, 0.14);
  vec3 impGold = vec3(1.58, 1.18, 0.26);

  float hiSpark = 1.0 + uAudioHigh * 0.72;
  col += (vermilion * vCore + impGold * gCore + vec3(caR, caR * 0.35, caB)) * hiSpark * uGlowGain;

  // Subtle washi/horizontal grain scan
  float scan = 0.93 + 0.07 * sin(gl_FragCoord.y * 1.4);
  col *= scan;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
