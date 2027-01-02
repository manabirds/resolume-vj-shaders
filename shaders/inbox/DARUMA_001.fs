/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DARUMA_001: Neon Lucky Daruma Mandala with bold vermilion lacquer medallion, ornate golden pine/brow arcs, symmetric glowing lucky eye discs, radiating festival crest rings, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DARUMA", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCrestAmt", "LABEL": "Crest Detail", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 vermilion = vec3(1.62, 0.14, 0.12);
  vec3 gold = vec3(1.62, 1.24, 0.26);
  vec3 ivory = vec3(1.58, 1.50, 1.32);
  vec3 ink = vec3(0.020, 0.014, 0.014);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Radiating golden festival halo rays
  float rays = smoothstep(0.15, 0.85, cos(a * 16.0 - t * 0.5)) * smoothstep(0.9, 0.25, r);
  vec3 col = vec3(0.030, 0.006, 0.008) + gold * rays * 0.38 * uCrestAmt * hiBoost;

  // Bold vermilion Daruma body medallion
  float dBody = length(vec2(p.x * 1.06, p.y)) - 0.34;
  float mBody = 1.0 - smoothstep(0.0, px * 2.0, dBody);
  col = mix(col, vermilion * (0.75 + 0.25 * (1.0 - r * 1.4)), mBody);
  col += gold * (1.0 - smoothstep(0.0, px * 2.2, abs(dBody) - 0.009)) * 1.15 * hiBoost;

  // Face ivory window
  float dFace = length(vec2(p.x * 0.92, (p.y - 0.05) * 1.28)) - 0.185;
  col = mix(col, ivory * 0.92, 1.0 - smoothstep(0.0, px * 2.0, dFace));

  // Stylized bold black Daruma eyes (one painted filled, one bright wish eye)
  vec2 epL = p - vec2(-0.078, 0.068);
  vec2 epR = p - vec2(0.078, 0.068);
  float eyeRingL = 1.0 - smoothstep(0.034, 0.039, length(epL));
  float eyeRingR = 1.0 - smoothstep(0.034, 0.039, length(epR));
  float irisL = 1.0 - smoothstep(0.022, 0.026, length(epL));
  col = mix(col, ink, eyeRingL * 0.95);
  col = mix(col, ink, eyeRingR * 0.95);
  col = mix(col, ivory, (1.0 - smoothstep(0.022, 0.026, length(epR))) * 0.95);
  col += gold * (1.0 - smoothstep(0.008, 0.014, length(epL - vec2(0.006, 0.006)))) * 0.55;

  // Bold sweeping curved brow arcs above eyes
  vec2 bp = vec2(abs(p.x) - 0.078, p.y - 0.11);
  float dBrow = abs(length(bp) - 0.065) - 0.011;
  float browMask = smoothstep(-0.01, 0.02, bp.y) * smoothstep(0.06, -0.02, bp.x);
  col = mix(col, ink, (1.0 - smoothstep(0.0, px * 2.0, dBrow)) * browMask * 0.95);

  // Lower golden belly arc stripes
  float bellyMask = smoothstep(-0.10, -0.14, p.y) * mBody;
  float stripes = smoothstep(0.45, 0.75, sin(p.x * 46.0)) * smoothstep(-0.34, -0.12, p.y);
  col += gold * stripes * bellyMask * 0.85 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
