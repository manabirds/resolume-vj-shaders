/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BLACKHOLE_002: Binary Pulsar Colliders with twin orbiting singularities whipping spiral cyan and magenta relativistic jets across a warped deep-space grid, blazing merger shockwaves, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BLACKHOLE", "SPACE", "COSMIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Binary Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uOrbit", "LABEL": "Orbit Gap", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.10, "MAX": 0.36 },
    { "NAME": "uGlowGain", "LABEL": "Jet Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float orb = uOrbit + 0.03 * sin(t * 1.4) + uAudioBass * 0.04;
  vec2 c1 = vec2(cos(t * 0.9), sin(t * 0.9)) * orb;
  vec2 c2 = -c1;
  float d1 = max(length(p - c1), 0.0005);
  float d2 = max(length(p - c2), 0.0005);

  // Gravitational spiral wake
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);
  float wave = sin(a * 2.0 - r * 18.0 + t * 5.2);
  float waveMask = smoothstep(0.15, 0.95, wave) * exp(-r * 2.2);

  // Relativistic jets radiating from each pulsar
  float a1 = atan(p.y - c1.y, p.x - c1.x) - t * 2.8;
  float a2 = atan(p.y - c2.y, p.x - c2.x) - t * 2.8;
  float jet1 = pow(abs(cos(a1)), 16.0) * exp(-d1 * 2.8);
  float jet2 = pow(abs(cos(a2)), 16.0) * exp(-d2 * 2.8);

  vec3 cyan = vec3(0.12, 1.48, 1.66);
  vec3 magenta = vec3(1.62, 0.14, 0.98);
  vec3 whiteHot = vec3(1.60, 1.58, 1.64);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.004, 0.016);
  col += mix(cyan, magenta, 0.5 + 0.5 * sin(a * 2.0 - t)) * waveMask * 0.85 * hiBoost;
  col += cyan * (jet1 * 1.45 + exp(-d1 * 18.0) * 1.1) * hiBoost;
  col += magenta * (jet2 * 1.45 + exp(-d2 * 18.0) * 1.1) * hiBoost;
  col += whiteHot * (exp(-d1 * 48.0) + exp(-d2 * 48.0)) * 1.15;

  // Razor dark cores inside both singularities
  float coreCut = (1.0 - smoothstep(0.045, 0.045 + px * 2.0, d1)) + (1.0 - smoothstep(0.045, 0.045 + px * 2.0, d2));
  col = mix(col, vec3(0.002, 0.001, 0.005), clamp(coreCut, 0.0, 1.0));
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
