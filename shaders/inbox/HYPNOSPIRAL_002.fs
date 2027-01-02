/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPNOSPIRAL_002: Hyperbolic Checkerboard Wormhole Tunnel with polar-twisted curving perspective tiles, neon cyan/magenta tile edges, elastic bass warp, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPNOSPIRAL", "PSYCHEDELIC", "OPART", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uTiles", "LABEL": "Tile Density", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 28.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  // Rubber-bend curving tunnel center
  vec2 centerOff = vec2(sin(t * 0.55) * 0.14, cos(t * 0.42) * 0.10) * (1.0 + uAudioBass * 0.55);
  vec2 p = uv - centerOff * smoothstep(0.0, 0.65, length(uv));
  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);

  float z = 0.72 / r;
  float twist = sin(t * 0.4) * 0.55 + uAudioBass * 0.28;
  vec2 tUv = vec2((a + z * twist) / (2.0 * PI) * floor(uTiles + 0.5), z * 2.2 - t * (3.2 + uAudioBass * 1.4));

  vec2 cid = floor(tUv);
  vec2 f = abs(fract(tUv) - 0.5);
  float checker = mod(cid.x + cid.y, 2.0);
  float edge = max(f.x, f.y);
  float neonBorder = smoothstep(0.42 - px * 4.0, 0.48, edge);

  vec3 cyan = vec3(0.08, 1.32, 1.62);
  vec3 magenta = vec3(1.58, 0.14, 0.88);
  vec3 whiteTile = vec3(1.32, 1.36, 1.48);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  float depthFade = smoothstep(0.04, 0.24, r) * exp(-z * 0.085);
  vec3 col = mix(vec3(0.014, 0.006, 0.028), whiteTile * 0.78, checker) * depthFade;
  vec3 edgeCol = mix(cyan, magenta, 0.5 + 0.5 * sin(z * 0.6 - t * 2.2));
  col += edgeCol * neonBorder * depthFade * 1.25 * hiBoost;
  col += mix(magenta, cyan, 0.5) * exp(-r * 6.5) * (0.72 + uAudioBass * 0.4);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
