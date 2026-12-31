/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Seasonal v4: Winter Snowfall & Aurora Crystal Drift with Cosine Palette deep-winter grading, resolution-independent AA snowflakes, multi-layer parallax, anti-banding dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["WINTER_SNOW", "SEASONAL", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Snow Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Aurora Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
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


vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}


float sdSnowStar(vec2 p, float r) {
  float d = length(p) - r;
  float a = atan(p.y, p.x);
  float ray = abs(cos(a * 3.0)) * r * 0.65;
  return min(d, length(vec2(max(length(p) - r - ray, 0.0), sin(a * 3.0) * length(p) * 0.35)));
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;


  // v4: Deep arctic night sky base
  vec3 col = vec3(0.012, 0.022, 0.052);


  // Lightweight domain-warped aurora curtains
  vec2 aw = uv * vec2(1.4, 1.8);
  aw.x += 0.38 * sin(aw.y * 2.2 + t * 0.45 + uAudioBass * 0.65);
  aw.y += 0.28 * cos(aw.x * 1.9 - t * 0.38);
  float curtain = exp(-abs(sin(aw.x * 2.1 + aw.y * 1.3 + t * 0.25)) * 2.8);
  vec3 auroraCol = cosPalette(
    aw.x * 0.22 + TIME * 0.08,
    vec3(0.28, 0.58, 0.72),
    vec3(0.26, 0.38, 0.42),
    vec3(1.0, 1.0, 1.0),
    vec3(0.28, 0.12, 0.55)
  );
  col += auroraCol * curtain * (0.48 + uAudioBass * 0.42) * uGlowGain;


  // 4-layer parallax crystalline snowfall
  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float sc = 3.2 + lf * 1.85;
    vec2 pUv = uv * sc;
    pUv.y += t * (0.75 + lf * 0.32 + uAudioBass * 0.22);
    pUv.x += sin(t * 0.42 + lf * 1.9 + pUv.y * 0.35) * 0.28;


    vec2 id = floor(pUv);
    vec2 f = fract(pUv) - 0.5;
    float rnd = hash21(id + lf * 43.17);


    vec2 offset = vec2((rnd - 0.5) * 0.42, (fract(rnd * 8.3) - 0.5) * 0.42);
    vec2 sp = (f - offset) * rot2(t * (0.6 + rnd * 1.4) + rnd * 6.2831);


    float rad = 0.055 + rnd * 0.045;
    float d = sdSnowStar(sp, rad);


    float coreAA = (1.0 - smoothstep(0.0, px * sc * 1.8, d));
    float midGlow = exp(-max(d, 0.0) * 16.0);
    float hiSpark = 1.0 + uAudioHigh * (0.65 + 0.55 * rnd);


    vec3 flakeCol = mix(vec3(0.78, 0.92, 1.48), vec3(1.42, 1.48, 1.58), rnd);
    col += flakeCol * (coreAA * 0.95 * hiSpark + midGlow * 0.42) * exp(-lf * 0.22) * uGlowGain;
  }


  // v3/v4 Tonemap + v4 anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}