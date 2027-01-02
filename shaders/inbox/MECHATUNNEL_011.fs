/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_011: Segmented Piston Bore with 8 heavy hydraulic steel columns thrusting rhythmically inward along a cylindrical chamber backlit by white-hot and ice-blue condenser arcs, crisp machined bevels, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pump Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uStroke", "LABEL": "Piston Stroke", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.04, "MAX": 0.26 },
    { "NAME": "uGlowGain", "LABEL": "Arc Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);

  vec3 iceBlue = vec3(0.24, 1.32, 1.66);
  vec3 whiteHot = vec3(1.56, 1.62, 1.66);
  vec3 gunmetal = vec3(0.06, 0.08, 0.12);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // Cylinder bore backlight
  float z = 0.72 / r;
  float ringBand = 0.5 + 0.5 * sin(z * 4.5 + t * 5.2);
  vec3 col = vec3(0.010, 0.016, 0.032) + iceBlue * ringBand * exp(-z * 0.12) * 0.85 * hiBoost;
  col += whiteHot * exp(-r * 14.0) * (1.15 + uAudioBass * 0.55);

  // 8 hydraulic piston columns slamming inward & outward
  float seg = 2.0 * PI / 8.0;
  float idx = floor((a + PI) / seg);
  float ba = mod(a + PI, seg) - seg * 0.5;
  float phase = sin(t * 3.2 + idx * 1.5707);
  float tipR = 0.30 - (phase * 0.5 + 0.5) * (uStroke + uAudioBass * 0.08);
  float inWidth = smoothstep(seg * 0.36, seg * 0.28, abs(ba));
  float inLen = smoothstep(tipR - px * 2.0, tipR + px * 2.0, r);
  float pistonMask = inWidth * inLen;
  float tipRim = exp(-abs(r - tipR) * 52.0) * inWidth;
  float sideBevel = exp(-abs(abs(ba) - seg * 0.29) * 42.0) * inLen;

  vec3 steel = gunmetal * (0.65 + 0.45 * (1.0 - abs(ba) / (seg * 0.35))) + vec3(0.55, 0.65, 0.82) * sideBevel * 0.55;
  col = mix(col, steel, pistonMask * 0.94);
  col += iceBlue * tipRim * 1.25 * hiBoost;
  col += whiteHot * exp(-abs(r - tipR) * 95.0) * inWidth * 0.85 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
