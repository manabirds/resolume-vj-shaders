/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_006: High-Contrast Cinema Camera Aperture Tunnel with stark pure-white/matte-black 10-blade optical shutter, dramatic breathing contraction, rhythmic monochrome radial flash bars, subtle silver bevels, and crisp ruby focus-lock dot, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Shutter Speed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Contrast Depth", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "White Gain", "TYPE": "float", "DEFAULT": 1.26, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  p *= rot2(sin(t * 0.35) * 0.05);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.008, 0.008, 0.010);
  vec3 crispWhite = vec3(1.52, 1.52, 1.56);
  vec3 steel = vec3(0.55, 0.58, 0.64);
  vec3 focusRed = vec3(1.62, 0.10, 0.12);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // 48 stark monochrome radial flash bars across 4 depth rings
  float finCount = 48.0;
  float aFin = (a + PI) / (2.0 * PI) * finCount;
  float finIdx = floor(aFin);
  float finF = abs(fract(aFin) - 0.5);
  float finBar = smoothstep(0.14, 0.03, finF);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.50 + fi * 0.25);
    float rad = mix(0.15, 1.28, z * z);
    float band = smoothstep(0.14 * z, 0.0, abs(r - rad));
    float strobe = 0.35 + 0.65 * step(0.35, fract(sin(finIdx * 7.3 + floor(t * 6.0) + fi) * 43.1));
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.78, 1.0, z));
    col += mix(steel, crispWhite, strobe) * finBar * band * fade * strobe * 0.85 * hiBoost;
  }

  // 10-blade brutalist cinema lens shutter with breathing contraction
  float irisBreath = 0.5 + 0.5 * sin(t * 1.4);
  float bladeSeg = (2.0 * PI) / 10.0;
  float ba = mod(a + PI + t * 0.18, bladeSeg) - bladeSeg * 0.5;
  float polyR = cos(ba) * r;
  float irisRad = mix(0.24, 0.52, irisBreath) * (1.0 - uAudioBass * 0.10);
  float dEdge = abs(polyR - irisRad) - 0.004;
  float outside = smoothstep(irisRad - 0.006, irisRad + 0.006, polyR);

  // Subtle metallic shading along 10 blades outside aperture
  float bladeShade = 0.06 + 0.09 * smoothstep(-0.3, 0.3, ba);
  col = mix(col, col * 0.35 + vec3(bladeShade) * uIrisAmt, outside * 0.82);

  // Razor-white polygonal aperture rim
  col += crispWhite * ((1.0 - smoothstep(0.0, px * 1.6, dEdge)) + exp(-max(dEdge, 0.0) * 34.0) * 0.44) * hiBoost * 0.95;

  // Fine lens outer framing ring + ruby focus-lock indicator dot
  float dOuter = abs(r - 0.42) - 0.003;
  col += crispWhite * (1.0 - smoothstep(0.0, px * 1.8, dOuter)) * 0.42;
  vec2 dotPos = vec2(cos(t * 0.8), sin(t * 0.8)) * 0.42;
  float dDot = length(p - dotPos) - 0.015;
  col += focusRed * ((1.0 - smoothstep(0.0, px * 1.8, dDot)) + exp(-max(dDot, 0.0) * 30.0) * 0.65) * hiBoost;

  // Deep matte-black lens cavity
  col *= smoothstep(0.035, 0.09, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
