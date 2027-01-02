/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_002: Tactical Hex Honeycomb & Crosshair Reticle HUD with 3 beat-switched scenes (flickering hexagonal honeycomb grid + tactical arcs, precision crosshair lock-on reticle, staggered alert hex bars + vertical targeting rails), vertical slice glitch, neon amber/crimson Cosine Palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlitchAmt", "LABEL": "V-Glitch Amt", "TYPE": "float", "DEFAULT": 0.72, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHoneyScale", "LABEL": "Hex Density", "TYPE": "float", "DEFAULT": 9.5, "MIN": 5.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Amber Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

// Flat-top hexagonal grid distance: returns (edgeDist, cellHash)
vec2 hexGrid(vec2 p, float scale) {
  p *= scale;
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  vec2 gv = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? h.xy : h.zw;
  vec2 id = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? hC.xy : hC.zw;
  vec2 q = abs(gv);
  float dHex = max(dot(q, normalize(s)), q.x);
  return vec2(0.5 - dHex, hash21(id + 13.7));
}

vec2 evalHexScene(vec2 p, int sceneId, float t, float hexScale) {
  float dMain = 1e5;
  float dAccent = 1e5;
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  if (sceneId == 0) {
    // Scene 0: Flickering honeycomb shield + concentric tactical arcs
    vec2 hx = hexGrid(p + vec2(0.0, t * 0.06), hexScale);
    float cellOn = step(0.28, fract(hx.y * 7.3 + floor(t * 2.4) * 0.37));
    float dEdge = abs(hx.x - 0.045) / hexScale;
    float dFill = max(hx.x - 0.09, -0.02) / hexScale;
    float mask = r - 0.62;
    float hexLine = max(dEdge, mask);
    float hexCore = max(-dFill, max(mask, 0.5 - cellOn));
    dMain = min(hexLine, hexCore);

    // Counter-rotating tactical bracket arcs
    float arc1 = abs(r - 0.44) - 0.008;
    float arcGap1 = step(-0.15, sin(a * 3.0 - t * 1.4));
    float arc2 = abs(r - 0.58) - 0.005;
    float arcGap2 = step(0.15, sin(a * 6.0 + t * 0.9));
    dAccent = min(arc1 + (1.0 - arcGap1) * 0.2, arc2 + (1.0 - arcGap2) * 0.2);
  } else if (sceneId == 1) {
    // Scene 1: Precision crosshair lock-on reticle + rangefinder ticks
    vec2 rp = p * rot2(sin(t * 0.8) * 0.06);
    float axisX = sdBox(vec2(abs(rp.x) - 0.30, rp.y), vec2(0.20, 0.007));
    float axisY = sdBox(vec2(rp.x, abs(rp.y) - 0.26), vec2(0.007, 0.16));
    float tickX = abs(fract(rp.x * 16.0) - 0.5) * 0.06;
    float rangeX = max(tickX - 0.006, max(abs(rp.y) - 0.032, abs(rp.x) - 0.52));
    float ringInner = abs(r - 0.14) - 0.009;
    float ringOuter = abs(r - 0.38) - 0.006;
    float lockTicks = max(abs(r - 0.38) - 0.025, 0.01 * step(0.82, abs(sin(a * 12.0 + t * 1.1))));
    dMain = min(min(axisX, axisY), min(ringInner, ringOuter));
    dAccent = min(rangeX, max(lockTicks, abs(abs(rp.x) + abs(rp.y) - 0.24) - 0.006));
  } else {
    // Scene 2: Vertical targeting rails + honeycomb warning bands
    vec2 ap = vec2(abs(p.x), p.y);
    float rail = sdBox(ap - vec2(0.56, 0.0), vec2(0.014, 0.44));
    float subRail = sdBox(ap - vec2(0.64, sin(t * 2.2) * 0.12), vec2(0.032, 0.012));
    float chevY = abs(fract((p.y + t * 0.55) * 5.0) - 0.5) - 0.16;
    float railTicks = max(chevY * 0.12, abs(ap.x - 0.72) - 0.045);

    vec2 hx = hexGrid(p * vec2(1.15, 0.92), hexScale * 0.8);
    float band = abs(p.y) - 0.18;
    float dHexBand = max(abs(hx.x - 0.04) / (hexScale * 0.8), max(band, abs(p.x) - 0.48));
    dMain = min(rail, dHexBand);
    dAccent = min(subRail, railTicks);
  }

  return vec2(dMain, dAccent);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Beat-synced scene switch (3 tactical HUD scenes)
  float beatPos = t * 0.72;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 7.5);

  // Subtle counter-clockwise drift + bass squeeze zoom
  float zoom = 1.06 - uAudioBass * 0.15 - switchPulse * 0.07;
  float roll = -sin(t * 0.52) * 0.10 + (sceneId == 1 ? 0.05 * cos(t * 2.4) : 0.0);
  uv *= zoom;
  uv *= rot2(roll);
  float k = 0.08 + uAudioBass * 0.22 + switchPulse * 0.10;
  uv *= 1.0 - k * 0.35 * dot(uv, uv);

  // Vertical slice glitch offset (distinct from CYBERHUD_001 horizontal glitch)
  float colId = floor(uv.x * 26.0 - t * 2.8);
  float colRnd = hash21(vec2(colId, floor(t * 11.0)));
  float vGate = step(0.76 - uAudioHigh * 0.26 - switchPulse * 0.22, colRnd);
  float glitchY = (colRnd - 0.5) * 0.18 * vGate * uGlitchAmt * (0.4 + uAudioHigh + switchPulse);
  uv.y += glitchY;

  // Vertical-biased RGB chromatic aberration split
  float split = (0.004 + uAudioHigh * 0.020 + switchPulse * 0.015) * (0.5 + 0.5 * uGlitchAmt);
  vec2 splitDir = normalize(vec2(0.25, 1.0) + uv * 0.35 + vec2(0.0001));

  vec2 dR = evalHexScene(uv + splitDir * split, sceneId, t, uHoneyScale);
  vec2 dG = evalHexScene(uv, sceneId, t, uHoneyScale);
  vec2 dB = evalHexScene(uv - splitDir * split, sceneId, t, uHoneyScale);

  float rM = (1.0 - smoothstep(0.0, px * 1.8, min(dR.x, dR.y))) + exp(-max(min(dR.x, dR.y), 0.0) * 22.0) * 0.48;
  float gM = (1.0 - smoothstep(0.0, px * 1.8, min(dG.x, dG.y))) + exp(-max(min(dG.x, dG.y), 0.0) * 22.0) * 0.48;
  float bM = (1.0 - smoothstep(0.0, px * 1.8, min(dB.x, dB.y))) + exp(-max(min(dB.x, dB.y), 0.0) * 22.0) * 0.48;
  float accentMask = (1.0 - smoothstep(0.0, px * 1.6, dG.y)) + exp(-max(dG.y, 0.0) * 24.0) * 0.4;

  // Deep crimson-charcoal base
  vec3 col = vec3(0.024, 0.007, 0.004);

  // Neon amber to crimson-red Cosine Palette
  vec3 amber = cosPalette(
    float(sceneId) * 0.22 + TIME * 0.09,
    vec3(0.88, 0.38, 0.10),
    vec3(0.32, 0.30, 0.10),
    vec3(1.0, 1.0, 0.8),
    vec3(0.00, 0.14, 0.36)
  );
  vec3 crimson = vec3(1.52, 0.16, 0.12);

  float hiSpark = 1.0 + uAudioHigh * 0.72;
  vec3 hudCol = vec3(rM * 1.25, gM * 0.92, bM * 0.55) * amber + crimson * accentMask * 0.65;
  col += (hudCol + vec3(gM) * vec3(0.45, 0.22, 0.06)) * hiSpark * uGlowGain;

  // Subtle vertical tactical scanlines
  float vScan = 0.92 + 0.08 * sin(gl_FragCoord.x * 1.6);
  col *= vScan;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
