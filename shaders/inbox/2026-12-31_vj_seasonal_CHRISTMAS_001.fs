/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Seasonal v4: Christmas Starlight Wreath & Golden Garland Ornaments with Cosine Palette emerald/crimson/gold grading, resolution-independent AA, anti-banding dither, and Bass/High audio separation.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHRISTMAS", "SEASONAL", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Twinkle Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Holiday Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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
  p = fract(p * vec2(153.21, 389.47));
  p += dot(p, p + 41.12);
  return fract(p.x * p.y);
}


vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;


  // v4: Deep pine-crimson winter night base
  vec3 col = vec3(0.018, 0.024, 0.022);
  vec3 gold = vec3(1.50, 1.05, 0.24);
  vec3 crimson = vec3(1.48, 0.14, 0.18);
  vec3 emerald = vec3(0.14, 1.38, 0.52);
  vec3 warmWhite = vec3(1.52, 1.44, 1.22);


  // Full-bleed golden garland wave rings
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float targetR = 0.34 + fi * 0.24 + 0.035 * sin(a * (6.0 + fi * 2.0) + t * (0.45 - fi * 0.12)) + uAudioBass * 0.035;
    float dRing = abs(r - targetR);
    float ringAA = (1.0 - smoothstep(0.0, px * 2.0, dRing - 0.006));
    float ringGlow = exp(-dRing * 20.0);
    vec3 rc = i == 0 ? gold : (i == 1 ? emerald : crimson);
    col += rc * (ringAA * 0.65 * (1.0 + uAudioHigh * 0.45) + ringGlow * 0.52) * uGlowGain;
  }


  // Twinkling ornament bulbs along wreath rings
  float bulbCount = 16.0;
  float bAng = a + t * 0.18;
  float bId = floor((bAng + PI) / (2.0 * PI) * bulbCount);
  float bRnd = hash21(vec2(bId, 11.7));
  float bPhase = (bId + 0.5) / bulbCount * (2.0 * PI) - PI - t * 0.18;
  vec2 bulbPos = vec2(cos(bPhase), sin(bPhase)) * (0.58 + uAudioBass * 0.03);
  float dBulb = length(uv - bulbPos) - (0.022 + 0.01 * bRnd);
  float twinkle = 0.65 + 0.35 * sin(t * (3.2 + bRnd * 3.0) + bRnd * 6.28) + uAudioHigh * 0.65;
  vec3 bCol = cosPalette(bRnd, vec3(0.75, 0.45, 0.25), vec3(0.55, 0.45, 0.35), vec3(1.0), vec3(0.0, 0.22, 0.45));
  col += bCol * (exp(-max(dBulb, 0.0) * 28.0) * 0.85 + (1.0 - smoothstep(0.0, px * 1.8, dBulb)) * 0.7) * twinkle * uGlowGain;


  // Central Bethlehem star rays
  vec2 sUv = uv * rot2(t * 0.12);
  float sAng = atan(sUv.y, sUv.x);
  float rays = pow(0.5 + 0.5 * cos(sAng * 8.0), 8.0);
  float starGlow = rays * exp(-r * (3.2 - uAudioBass * 0.55));
  col += warmWhite * starGlow * (0.85 + uAudioHigh * 0.55) * uGlowGain;
  col += gold * exp(-r * 5.2) * (0.65 + uAudioBass * 0.7) * uGlowGain;


  // v3/v4 Tonemap + v4 anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}