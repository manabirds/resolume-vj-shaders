/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPERTUNNEL_003: Plasma Wormhole Helix Tunnel with 6 twisted high-voltage electric strands, violet/cyan/white arcs, pulsing bass shockwave rings, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPERTUNNEL", "TUNNEL", "SPACE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uStrands", "LABEL": "Helix Strands", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uGlowGain", "LABEL": "Plasma Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.007, 0.006, 0.022);
  vec3 violet = vec3(0.92, 0.24, 1.58);
  vec3 cyan = vec3(0.10, 1.28, 1.62);
  vec3 whiteHot = vec3(1.54, 1.58, 1.68);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  float z = 0.88 / r;
  float zMove = z - t * (2.6 + uAudioBass * 1.4);

  // 6 twisted high-voltage plasma helix strands
  float nS = floor(uStrands + 0.5);
  float jitter = sin(z * 4.5 - t * 9.0) * 0.12 * (0.3 + uAudioHigh);
  float wave = abs(sin((a + z * 0.55 + jitter) * nS * 0.5));
  float dStrand = wave * r;
  float core = (1.0 - smoothstep(0.0, px * 2.0, dStrand - 0.004)) * hiBoost;
  float glow = exp(-max(dStrand, 0.0) * 24.0);
  float depthFade = smoothstep(0.03, 0.22, r) * exp(-z * 0.08);
  vec3 pCol = mix(violet, cyan, 0.5 + 0.5 * sin(zMove * 0.6));
  col += (pCol * glow * 0.72 + whiteHot * core * 1.15) * depthFade;

  // Bass shockwave energy rings shooting outward
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float rz = fract(t * 0.48 + fi / 3.0);
    float rad = mix(0.06, 1.08, rz * rz);
    float dR = abs(r - rad) - 0.004 * (1.0 + uAudioBass);
    float rf = smoothstep(0.0, 0.14, rz) * (1.0 - smoothstep(0.75, 1.0, rz));
    col += mix(cyan, violet, rz) * ((1.0 - smoothstep(0.0, px * 1.8, dR)) + exp(-max(dR, 0.0) * 32.0) * 0.45) * rf * hiBoost;
  }

  // Deep tunnel throat glow
  col += mix(cyan, whiteHot, 0.5) * exp(-r * 7.5) * (0.85 + uAudioBass * 0.45);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
