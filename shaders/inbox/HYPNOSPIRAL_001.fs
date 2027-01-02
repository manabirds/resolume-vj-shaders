/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPNOSPIRAL_001: Double-Logarithmic Hypnotic Op-Art Spiral with twisting high-contrast black/white/rainbow inversion bands, chromatic edge split, bass breathing zoom, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPNOSPIRAL", "PSYCHEDELIC", "OPART", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Spin Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uArms", "LABEL": "Spiral Arms", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Contrast Gain", "TYPE": "float", "DEFAULT": 1.26, "MIN": 0.3, "MAX": 2.5 },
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

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.16);
  float r = max(length(p), 0.004);
  float a = atan(p.y, p.x);

  float arms = floor(uArms + 0.5);
  float logR = log(r);
  float twist = 3.6 + 1.4 * sin(t * 0.55) + uAudioBass * 0.8;

  // Chromatic phase split for optical hallucination
  float split = 0.08 + uAudioHigh * 0.32;
  float sR = sin(a * arms + logR * twist - t * 3.8 + split);
  float sG = sin(a * arms + logR * twist - t * 3.8);
  float sB = sin(a * arms + logR * twist - t * 3.8 - split);

  // Secondary counter-rotating radial ring phase-flip
  float ringFlip = sin(logR * 7.5 + t * 2.4);
  float aa = max(px * 12.0, 0.05);
  vec3 stripes = vec3(
    smoothstep(-aa, aa, sR * ringFlip),
    smoothstep(-aa, aa, sG * ringFlip),
    smoothstep(-aa, aa, sB * ringFlip)
  );

  vec3 prism = cosPalette(logR * 0.55 - t * 0.32 + a / (2.0 * PI), vec3(0.62), vec3(0.46), vec3(1.0), vec3(0.0, 0.33, 0.67));
  float hiBoost = 1.0 + uAudioHigh * 0.78;
  vec3 col = mix(vec3(0.008, 0.005, 0.014), mix(vec3(1.45), prism * 1.52, 0.62), stripes) * hiBoost;
  col *= smoothstep(0.008, 0.05, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
