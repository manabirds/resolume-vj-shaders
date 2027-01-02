/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_005: Brutalist Blast-Door Strobe Corridor with rectangular wide hangar trusses, rhythmically snapping hydraulic sliding doors, stark white floodlights on matte black steel with scarlet beacon accents, bass recoil jitter, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uDoorAmt", "LABEL": "Door Slam Amt", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Flood Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Bass recoil vertical jitter
  vec2 p = uv + vec2(0.0, sin(t * 24.0) * 0.008 * uAudioBass);
  vec2 ap = abs(p);
  float boxR = max(max(ap.x * 0.70, ap.y * 1.15), 0.01);
  float z = 0.85 / boxR;
  float zScroll = z + t * (2.9 + uAudioBass * 1.6);

  vec3 col = vec3(0.010, 0.010, 0.012);
  vec3 whiteFlood = vec3(1.52, 1.52, 1.56);
  vec3 beaconRed = vec3(1.60, 0.12, 0.12);
  float hiBoost = 1.0 + uAudioHigh * 0.72;

  // Hangar ribs & stark white overhead flood strips
  float rib = abs(fract(zScroll * 0.55) - 0.5);
  float depthFade = exp(-z * 0.10);
  float isCeiling = step(ap.x * 0.70, ap.y * 1.15);
  float floodMask = smoothstep(0.08, 0.02, rib - 0.08) * isCeiling * smoothstep(0.18, 0.0, abs(p.x) - 0.12);
  col += whiteFlood * floodMask * depthFade * 0.92 * hiBoost;

  // Matte steel side wall paneling
  float sideShade = 0.025 + 0.035 * smoothstep(0.05, 0.12, rib);
  col += vec3(sideShade) * depthFade;

  // Corner hangar seams + tiny red beacon lights
  float seam = abs(ap.x * 0.70 - ap.y * 1.15);
  col += whiteFlood * (1.0 - smoothstep(0.0, px * 2.0, seam - 0.003)) * depthFade * 0.48;
  float beacon = smoothstep(0.06, 0.01, abs(fract(zScroll * 0.55 + 0.5) - 0.5)) * smoothstep(0.03, 0.0, seam);
  col += beaconRed * beacon * depthFade * 1.2 * hiBoost;

  // 3 sliding hydraulic blast door frames
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float gz = fract(t * 0.42 + fi / 3.0);
    float gScale = mix(0.08, 1.12, gz * gz);
    vec2 frameSize = vec2(gScale * 1.42, gScale * 0.86);
    float dFrame = abs(sdBox(p, frameSize)) - 0.014 * mix(0.5, 1.8, gz);
    float gFade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.76, 1.0, gz));

    // Door slam aperture gap
    float slam = (0.35 + 0.65 * abs(sin(t * 1.1 + fi * 1.7))) * uDoorAmt;
    float gapX = gScale * mix(1.38, 0.34, clamp(slam * (1.0 - gz * 0.6), 0.0, 1.0));
    float inDoor = step(gapX, abs(p.x)) * step(abs(p.x), frameSize.x) * step(abs(p.y), frameSize.y);
    col = mix(col, vec3(0.018, 0.018, 0.022), inDoor * gFade * 0.82);

    float doorEdge = (1.0 - smoothstep(0.0, px * 2.0, abs(abs(p.x) - gapX) - 0.008)) * step(abs(p.y), frameSize.y);
    col += whiteFlood * (1.0 - smoothstep(0.0, px * 1.8, dFrame)) * gFade * 0.92 * hiBoost;
    col += beaconRed * doorEdge * gFade * 0.95 * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
