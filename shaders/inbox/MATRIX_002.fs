/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MATRIX_002: Procedural PCB Circuit Board with glowing cyan/copper orthogonal traces, circular solder pad vias, high-speed animated data packets traveling across traces, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MATRIX", "CODE", "CYBERPUNK", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uScale", "LABEL": "Board Zoom", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.5, "MAX": 12.0 },
    { "NAME": "uGlowGain", "LABEL": "Trace Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (uScale - uAudioBass * 0.65) + vec2(t * 0.25, sin(t * 0.2) * 0.18);
  vec2 cid = floor(p);
  vec2 f = fract(p) - 0.5;
  float rnd = hash21(cid);

  vec3 col = vec3(0.005, 0.018, 0.024);
  vec3 traceCyan = vec3(0.08, 1.18, 1.48);
  vec3 copper = vec3(1.48, 0.88, 0.22);
  vec3 pulseWhite = vec3(1.56, 1.62, 1.68);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  // Orthogonal & 45-degree routed PCB trace per cell
  float dTrace = 1e5;
  float pathCoord = 0.0;
  if (rnd < 0.35) {
    dTrace = abs(f.x);
    pathCoord = f.y + 0.5;
  } else if (rnd < 0.70) {
    dTrace = abs(f.y);
    pathCoord = f.x + 0.5;
  } else {
    dTrace = min(abs(f.x - f.y) * 0.707, abs(f.x + f.y) * 0.707);
    pathCoord = f.x + f.y + 1.0;
  }
  dTrace -= 0.045;
  float traceMask = (1.0 - smoothstep(0.0, px * uScale * 1.6, dTrace)) + exp(-max(dTrace, 0.0) * 14.0) * 0.38;

  // Animated data packets rushing along traces
  float pkt = smoothstep(0.18, 0.0, abs(fract(pathCoord - t * (1.2 + rnd * 1.6) + rnd) - 0.5));
  float isCopper = step(0.72, fract(rnd * 7.3));
  vec3 baseT = mix(traceCyan, copper, isCopper);
  col += baseT * traceMask * 0.52;
  col += mix(pulseWhite, copper, isCopper * 0.4) * (1.0 - smoothstep(0.0, px * uScale * 1.8, dTrace)) * pkt * 1.25 * hiBoost;

  // Solder pad via node at cell center
  float rVia = length(f);
  float dVia = abs(rVia - 0.12) - 0.025;
  float hasVia = step(0.45, fract(rnd * 13.7));
  col += copper * ((1.0 - smoothstep(0.0, px * uScale * 1.6, dVia)) + exp(-max(dVia, 0.0) * 18.0) * 0.35) * hasVia * 0.92 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
