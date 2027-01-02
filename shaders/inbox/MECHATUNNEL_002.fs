/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_002: Heavy 4-Fold Square Industrial Duct with Chebyshev box perspective walls, orange/red hazard warning gates with diagonal caution stripes, blinking left/right status side panels, corner bulkhead frames, X-reticle flash cut, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uHudCutAmt", "LABEL": "Hazard Cut Amt", "TYPE": "float", "DEFAULT": 0.68, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Warning Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 26.0);
  float wideGlow = exp(-max(d, 0.0) * 11.0);
  return color * (core * 1.22 + midGlow * 0.52 + wideGlow * 0.14);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Heavy industrial camera sway with bass stomp tilt
  float roll = sin(t * 0.28) * 0.08 + uAudioBass * 0.06 * sign(sin(t * 2.5));
  vec2 p = uv * rot2(roll);

  // 4-fold SQUARE duct depth (Chebyshev distance)
  vec2 ap = abs(p);
  float boxR = max(max(ap.x * 0.85, ap.y * 1.15), 0.01);
  float z = 0.88 / boxR;
  float zScroll = z + t * (2.8 + uAudioBass * 1.5);

  // Select dominant wall axis (top/bottom vs left/right side panels)
  bool isSideWall = (ap.x * 0.85) > (ap.y * 1.15);
  float wallCoord = isSideWall ? (p.y / max(boxR, 0.01)) : (p.x / max(boxR, 0.01));

  // Warm charcoal steel base
  vec3 col = vec3(0.024, 0.013, 0.010);
  vec3 warnOrange = vec3(1.58, 0.58, 0.08);
  vec3 alertRed = vec3(1.54, 0.14, 0.10);
  vec3 amberHot = vec3(1.58, 1.12, 0.22);
  float hiBoost = 1.0 + uAudioHigh * 0.76;

  // Duct steel wall panel cells
  vec2 wallUv = vec2(wallCoord * 3.4, zScroll * 1.35);
  vec2 cell = floor(wallUv);
  vec2 f = fract(wallUv) - 0.5;
  float rnd = hash21(cell + (isSideWall ? 19.3 : 7.1));
  float panelBevel = smoothstep(0.0, 0.09, -max(abs(f.x) - 0.45, abs(f.y) - 0.44));
  float depthFade = exp(-z * 0.10);
  col += vec3(0.075, 0.042, 0.032) * (0.35 + 0.65 * panelBevel) * (0.6 + 0.4 * rnd) * depthFade;

  // Blinking side warning panels on left/right walls
  if (isSideWall) {
    float blink = step(0.45, fract(sin(floor(t * 4.2 + cell.y * 0.9) * 12.9) * 437.5));
    float dSideBox = max(abs(f.x) - 0.28, abs(f.y) - 0.24);
    float panelOn = step(0.42, rnd) * (0.28 + 0.72 * blink);
    vec3 pCol = mix(warnOrange, alertRed, step(0.6, fract(rnd * 3.7)));
    col += multiGlow(max(dSideBox, 0.0) * 0.10, px * 2.0, pCol, hiBoost) * panelOn * depthFade * 0.58;
  }

  // Corner structural duct seam beams (4 diagonals)
  float cornerDist = abs(ap.x * 0.85 - ap.y * 1.15);
  col += multiGlow(cornerDist, px * 1.8, alertRed * 0.85, hiBoost) * depthFade * 0.52;

  // Square hazard warning gates with crisp caution stripes on the frame
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float gateZ = fract(t * 0.44 + fi / 3.0);
    float gScale = mix(0.07, 1.15, gateZ * gateZ) * (1.0 + uAudioBass * 0.08);
    vec2 bSize = vec2(gScale * 1.25, gScale * 0.88);
    float dFrame = abs(sdBox(p, bSize)) - 0.014 * mix(0.45, 1.9, gateZ);

    // Diagonal hazard stripe modulation tightly bound to the gate frame
    float stripe = smoothstep(-0.15, 0.15, sin((p.x + p.y) * 28.0 / max(gScale, 0.15) - t * 3.0));
    vec3 gateCol = mix(alertRed, warnOrange, stripe);
    float gFade = smoothstep(0.0, 0.16, gateZ) * (1.0 - smoothstep(0.76, 1.0, gateZ));
    float frameCore = (1.0 - smoothstep(0.0, px * 1.8, dFrame)) * hiBoost;
    float frameHalo = exp(-max(dFrame, 0.0) * 30.0);
    col += (gateCol * frameCore * 1.15 + warnOrange * frameHalo * 0.34) * gFade;
  }

  // Horizontal caution bar + X-reticle flash cut
  float beatPos = t * 0.95;
  float beatPhase = fract(beatPos);
  float isCut = step(0.78, fract(floor(beatPos) * 0.41)) * exp(-beatPhase * 6.0);
  float hudPulse = max(isCut, smoothstep(0.70, 1.0, uAudioHigh) * 0.88) * uHudCutAmt;
  if (hudPulse > 0.01) {
    float barMask = smoothstep(0.04, 0.01, abs(abs(uv.y) - 0.36) - 0.032);
    float hazard = step(0.0, sin((uv.x * 22.0 + t * 8.0) * sign(uv.y)));
    float dX = min(abs(uv.x - uv.y), abs(uv.x + uv.y)) - 0.01;
    float xMask = (1.0 - smoothstep(0.0, px * 2.4, max(dX, abs(uv.x) - 0.24)));
    col += (amberHot * barMask * hazard * 0.55 + alertRed * xMask * 0.95) * hudPulse;
  }

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
