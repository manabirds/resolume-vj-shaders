/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_003: High-Speed Strobe Oscilloscope & Polar Radar HUD with 3 rapid beat-switched scenes (multi-channel oscilloscope waveforms + side meters, corner curved gauge meters, polar radar sweep with blip pings), angular radial glitch, cyan/magenta dual-tone palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlitchAmt", "LABEL": "Radial Glitch", "TYPE": "float", "DEFAULT": 0.68, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uStrobeAmt", "LABEL": "Strobe Burst", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.2 },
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

// Evaluate oscilloscope, corner gauge, or polar radar scene
// Returns (cyanDist, magentaDist)
vec2 evalSignalScene(vec2 p, int sceneId, float t, float bass) {
  float dC = 1e5;
  float dM = 1e5;
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  if (sceneId == 0) {
    // Scene 0: Dual-channel oscilloscope waveforms + side level bars
    float env = exp(-p.x * p.x * 2.2);
    float amp = (0.14 + bass * 0.16) * env;
    float w1 = sin(p.x * 16.0 - t * 8.5) * cos(p.x * 5.0 + t * 2.4) * amp;
    float w2 = sin(p.x * 26.0 + t * 11.0) * sin(p.x * 7.0 - t * 3.1) * amp * 0.72;
    dC = min(abs(p.y - w1) - 0.008, max(abs(p.y) - 0.003, abs(p.x) - 0.78));
    dM = abs(p.y - w2) - 0.006;

    // Vertical segmented level bars on left/right edges
    vec2 bp = vec2(abs(p.x) - 0.72, p.y);
    float barSeg = abs(fract(bp.y * 14.0) - 0.5) - 0.28;
    float barMask = step(abs(bp.y), 0.22 + 0.18 * sin(t * 5.2 + sign(p.x)));
    float dBars = max(abs(bp.x) - 0.045, max(barSeg * 0.06, 0.02 * (1.0 - barMask)));
    dM = min(dM, dBars);
  } else if (sceneId == 1) {
    // Scene 1: Corner curved & segmented gauge meters
    vec2 ap = abs(p);
    float cornerR = max(length(ap - vec2(0.42, 0.18)), 0.0005);
    float dArc1 = abs(cornerR - 0.22) - 0.009;
    float dArc2 = abs(cornerR - 0.28) - 0.005;
    float tickAng = atan(ap.y - 0.18, ap.x - 0.42);
    float segM = step(0.18, fract(tickAng * 4.5 + t * 1.4));
    dC = min(dArc1 + (1.0 - segM) * 0.08, abs(r - 0.12) - 0.006);
    dM = min(dArc2, max(abs(ap.y - 0.38) - 0.008, abs(ap.x - 0.24) - 0.18));

    // Inner cross readout
    float crossD = min(sdBox(p, vec2(0.19, 0.005)), sdBox(p, vec2(0.005, 0.19)));
    dC = min(dC, crossD);
  } else {
    // Scene 2: Polar radar sweep + concentric range rings + blip pings
    float rings = abs(fract(r * 5.5) - 0.5) / 5.5 - 0.004;
    float ringBounds = r - 0.62;
    float axes = min(abs(p.x), abs(p.y)) - 0.004;
    dC = min(max(rings, ringBounds), max(axes, ringBounds));

    // Rotating radar sweep wedge
    float sweepA = mod(a - t * 3.8, 2.0 * PI);
    float sweepLine = max(abs(sweepA - 0.02) * r, ringBounds);
    float trailMask = smoothstep(1.35, 0.0, sweepA) * step(r, 0.60);
    dM = min(sweepLine - 0.006, 0.04 - trailMask * 0.038);

    // 3 orbiting target blips
    for (int i = 0; i < 3; i++) {
      float fi = float(i);
      float ba = fi * 2.1 + 0.5;
      float br = 0.22 + fi * 0.13;
      vec2 bPos = vec2(cos(ba), sin(ba)) * br;
      float ping = smoothstep(2.2, 0.0, mod(ba - t * 3.8, 2.0 * PI));
      float dBlip = length(p - bPos) - (0.018 + 0.022 * ping);
      dM = min(dM, dBlip);
    }
  }

  return vec2(dC, dM);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Fast strobe scene switching
  float beatPos = t * 1.65;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 9.5);

  // Micro-shake roll + bass breathing zoom
  float zoom = 1.04 - uAudioBass * 0.14 - switchPulse * 0.08;
  float shake = sin(t * 21.0) * 0.012 * (switchPulse + uAudioHigh) * uGlitchAmt;
  uv *= zoom;
  uv *= rot2(sin(t * 0.9) * 0.08 + shake);

  // Radial ring tear glitch
  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float ringBand = floor(r * 16.0 - t * 4.0);
  float ringRnd = hash21(vec2(ringBand, floor(t * 14.0)));
  float tearGate = step(0.79 - uAudioHigh * 0.24 - switchPulse * 0.18, ringRnd);
  a += (ringRnd - 0.5) * 0.42 * tearGate * uGlitchAmt * (0.4 + uAudioHigh + switchPulse);
  vec2 gUv = vec2(cos(a), sin(a)) * r;

  // Chromatic aberration split between Cyan/Magenta
  float split = (0.003 + uAudioHigh * 0.019 + switchPulse * 0.015) * (0.5 + 0.5 * uGlitchAmt);
  vec2 dir = normalize(gUv + vec2(0.0001, 0.0));

  vec2 dR = evalSignalScene(gUv + dir * split, sceneId, t, uAudioBass);
  vec2 dG = evalSignalScene(gUv, sceneId, t, uAudioBass);
  vec2 dB = evalSignalScene(gUv - dir * split, sceneId, t, uAudioBass);

  float cCore = (1.0 - smoothstep(0.0, px * 1.8, dG.x)) + exp(-max(dG.x, 0.0) * 20.0) * 0.48;
  float mCore = (1.0 - smoothstep(0.0, px * 1.8, dG.y)) + exp(-max(dG.y, 0.0) * 20.0) * 0.48;
  float rSplit = (1.0 - smoothstep(0.0, px * 1.8, min(dR.x, dR.y))) * 0.45;
  float bSplit = (1.0 - smoothstep(0.0, px * 1.8, min(dB.x, dB.y))) * 0.45;

  // Deep indigo-black base
  vec3 col = vec3(0.011, 0.005, 0.022);
  vec3 cyanCol = vec3(0.06, 1.05, 1.58);
  vec3 magentaCol = vec3(1.58, 0.16, 0.90);

  float hiSpark = 1.0 + uAudioHigh * 0.75;
  col += (cyanCol * cCore + magentaCol * mCore + vec3(rSplit, 0.0, bSplit)) * hiSpark * uGlowGain;

  // Controlled high-speed strobe flash on scene cuts
  float strobe = switchPulse * step(0.5, fract(floor(beatPos) * 0.618)) * uStrobeAmt * 0.28;
  col += mix(cyanCol, magentaCol, fract(floor(beatPos) * 0.37)) * strobe;

  // Subtle CRT phosphor grid
  float grid = 0.94 + 0.06 * sin(gl_FragCoord.y * 1.7) * cos(gl_FragCoord.x * 1.2);
  col *= grid;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
