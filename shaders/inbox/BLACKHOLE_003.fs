/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BLACKHOLE_003: Photon Sphere Grid Warp with deep indigo metric spacetime grid severely bent toward an obsidian singularity, glowing chromatic Einstein ring caustic flashes, pulsing Hawking sparks, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BLACKHOLE", "SPACE", "COSMIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGravity", "LABEL": "Mass Lens", "TYPE": "float", "DEFAULT": 0.085, "MIN": 0.03, "MAX": 0.16 },
    { "NAME": "uGlowGain", "LABEL": "Lens Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  float r = max(length(uv), 0.0005);
  float rH = 0.16 + uAudioBass * 0.03;
  float lens = (uGravity + uAudioBass * 0.03) / max(r * r, 0.012);
  vec2 wuv = uv * (1.0 - min(lens * 0.38, 0.92)) + vec2(0.0, t * 0.14);

  // Metric spacetime grid lines
  vec2 g = abs(fract(wuv * 9.0 - 0.5) - 0.5);
  float dGrid = min(g.x, g.y);
  float gridLine = 1.0 - smoothstep(0.0, max(px * 18.0, 0.045), dGrid);
  float gridGlow = exp(-dGrid * 18.0) * 0.45;

  // Chromatic Einstein ring RGB split
  float eR = exp(-abs(r - (rH * 1.38 + 0.008)) * 42.0);
  float eG = exp(-abs(r - rH * 1.38) * 42.0);
  float eB = exp(-abs(r - (rH * 1.38 - 0.008)) * 42.0);
  vec3 einstein = vec3(eR * 1.45, eG * 1.25, eB * 1.65);

  vec3 indigo = vec3(0.32, 0.44, 1.62);
  vec3 aqua = vec3(0.14, 1.52, 1.48);
  float hiBoost = 1.0 + uAudioHigh * 0.88;
  float ang = atan(uv.y, uv.x);
  float caustic = 0.65 + 0.35 * sin(ang * 12.0 - t * 3.8);

  vec3 col = vec3(0.005, 0.006, 0.018);
  col += mix(indigo, aqua, smoothstep(0.65, 0.18, r)) * (gridLine * 0.95 + gridGlow) * hiBoost;
  col += einstein * (1.25 + uAudioHigh * 0.75) * caustic;

  // Event horizon void
  float maskVoid = 1.0 - smoothstep(rH - px * 2.0, rH + px * 2.0, r);
  col = mix(col, vec3(0.001, 0.001, 0.003), maskVoid);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
