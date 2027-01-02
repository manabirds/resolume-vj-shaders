/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_008: Industrial Sawtooth Reactor Shaft with counter-rotating 10-tooth metallic gear rings receding into a blazing amber/crimson forge core, flying diagonal forge sparks, heavy steel bevels, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Shaft Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uTeeth", "LABEL": "Gear Teeth", "TYPE": "float", "DEFAULT": 10.0, "MIN": 6.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Forge Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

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
  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);
  float nT = max(floor(uTeeth + 0.5), 6.0);

  vec3 amber = vec3(1.62, 0.78, 0.14);
  vec3 crimson = vec3(1.62, 0.16, 0.18);
  vec3 gunmetal = vec3(0.05, 0.045, 0.055);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.014, 0.006, 0.008);
  // Roaring reactor forge glow at shaft horizon
  col += mix(crimson, amber, exp(-r * 6.0)) * exp(-r * 3.8) * (1.25 + uAudioBass * 0.55);

  // 5 counter-rotating sawtooth gear rings
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float gz = fract(t * 0.36 + fi * 0.2);
    float rad = mix(0.08, 0.98, gz * gz);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float ga = a + t * dir * (0.45 + fi * 0.08);
    float tooth = 0.055 * gz * clamp(fract(ga * nT / 6.283185) * 2.4 - 0.5, 0.0, 1.0);
    float dRing = r - (rad + tooth);
    float thickness = 0.032 * gz + 0.008;
    float mask = smoothstep(px * 2.0, 0.0, abs(dRing) - thickness);
    float rim = exp(-abs(abs(dRing) - thickness) * 48.0);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.84, 1.0, gz));
    col = mix(col, gunmetal * (0.55 + 0.45 * fade) + amber * rim * 0.85 * hiBoost, mask * fade * 0.92);
    col += mix(amber, crimson, gz) * rim * fade * 0.65 * hiBoost;
  }

  // Radial flying forge sparks
  float spIdx = floor(fract((a + 3.14159) / 6.283185) * 28.0);
  float spT = fract(t * 0.9 + hash21(vec2(spIdx, 3.1)));
  float spR = mix(0.06, 0.92, spT * spT);
  float spA = (spIdx + 0.5) / 28.0 * 6.283185 - 3.14159;
  vec2 spP = vec2(cos(spA), sin(spA)) * spR;
  float spark = exp(-length(p - spP) * 95.0) * (1.0 - spT);
  col += vec3(1.62, 1.38, 0.52) * spark * 1.45 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
