/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_005: Brutalist Monochrome Strobe HUD with 3 rapid-cut scenes (barcode data strips + block meters, full-frame hazard stripes + giant X lock-on, concentric strobe crosshair + corner crop marks), stark white/black palette with razor red warning tick, hard-invert beat flashes, resolution-independent AA, micro-dither, and Bass/High audio separation.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uStrobeAmt", "LABEL": "Invert Strobe", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uGlowGain", "LABEL": "Contrast Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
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

// Returns (whiteMask, redTickMask)
vec2 evalBrutalScene(vec2 p, int sceneId, float t, float px) {
  float dW = 1e5;
  float dR = 1e5;
  float r = max(length(p), 0.0005);

  if (sceneId == 0) {
    // Scene 0: Brutalist barcode strip + offset framing blocks
    float colId = floor((p.x + 1.0) * 32.0 + floor(t * 6.0) * 3.0);
    float barOn = step(0.42, hash21(vec2(colId, 2.7)));
    float barMask = max(abs(p.y) - 0.19, abs(p.x) - 0.72);
    float barD = barOn > 0.5 ? barMask : 1e5;
    float edgeBox = abs(sdBox(p, vec2(0.76, 0.24))) - 0.010;
    dW = min(barD, edgeBox);
    dR = sdBox(p - vec2(sin(t * 5.0) * 0.65, 0.0), vec2(0.012, 0.27));
  } else if (sceneId == 1) {
    // Scene 1: Diagonal caution bands + giant X lock-on
    float stripe = abs(fract((p.x + p.y) * 5.5 - t * 2.5) - 0.5) - 0.16;
    float band = abs(abs(p.y) - 0.34) - 0.08;
    float diagBars = max(stripe * 0.12, band);
    float dX = min(abs(p.x - p.y), abs(p.x + p.y)) - 0.022;
    dW = min(diagBars, max(dX, abs(p.x) - 0.36));
    dR = abs(r - 0.16) - 0.010;
  } else {
    // Scene 2: Concentric crosshair + sharp corner crop marks
    float ring1 = abs(r - 0.22) - 0.012;
    float ring2 = abs(r - 0.42) - 0.008;
    float cross = min(sdBox(p, vec2(0.56, 0.010)), sdBox(p, vec2(0.010, 0.40)));
    vec2 cp = abs(p) - vec2(0.66, 0.36);
    float crop = min(sdBox(cp - vec2(-0.07, 0.0), vec2(0.08, 0.014)),
                     sdBox(cp - vec2(0.0, -0.07), vec2(0.014, 0.08)));
    dW = min(min(ring1, ring2), min(cross, crop));
    dR = max(abs(p.x) - 0.018, abs(p.y) - 0.018);
  }

  float wMask = 1.0 - smoothstep(0.0, px * 1.8, dW);
  float rMask = 1.0 - smoothstep(0.0, px * 1.8, dR);
  return vec2(wMask, rMask);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float beatPos = t * 1.55;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 9.0);

  // Bass zoom punch + stepped block shift glitch
  float zoom = 1.02 - uAudioBass * 0.14 - switchPulse * 0.07;
  uv *= zoom;
  float blockY = floor(uv.y * 8.0);
  float blkRnd = hash21(vec2(blockY, floor(t * 12.0)));
  float blkGate = step(0.84 - uAudioHigh * 0.25 - switchPulse * 0.18, blkRnd);
  uv.x += (blkRnd - 0.5) * 0.18 * blkGate * (0.5 + uAudioHigh);

  vec2 m = evalBrutalScene(uv, sceneId, t, px);

  vec3 col = vec3(0.012, 0.012, 0.014);
  vec3 starkWhite = vec3(1.52, 1.52, 1.55);
  vec3 warnRed = vec3(1.60, 0.10, 0.10);

  float hiSpark = 1.0 + uAudioHigh * 0.65;
  col += (starkWhite * m.x + warnRed * m.y) * hiSpark * uGlowGain;

  // Brief controlled hard-invert strobe on alternating beat cuts
  float invPulse = step(0.62, fract(floor(beatPos) * 0.618)) * step(beatPhase, 0.14) * uStrobeAmt;
  col = mix(col, vec3(1.05) - col * 0.85, invPulse * 0.72);

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
