/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero v4 Prototype: Senbon Torii Night Shrine with Cosine Palette lacquer/gold grading, resolution-independent AA, anti-banding dither, and Bass/High audio separation.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "NEO_JAPAN", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Walk Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Shrine Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(153.21, 389.47));
  p += dot(p, p + 41.12);
  return fract(p.x * p.y);
}


vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}


float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}


float sdTorii(vec2 p, float s) {
  float pillarL = sdBox(p - vec2(-0.56 * s, -0.05 * s), vec2(0.065 * s, 0.72 * s));
  float pillarR = sdBox(p - vec2(0.56 * s, -0.05 * s), vec2(0.065 * s, 0.72 * s));
  float topBeam = sdBox(p - vec2(0.0, 0.62 * s), vec2(0.86 * s, 0.075 * s));
  float subBeam = sdBox(p - vec2(0.0, 0.40 * s), vec2(0.70 * s, 0.05 * s));
  return min(min(pillarL, pillarR), min(topBeam, subBeam));
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float travelZ = TIME * (2.2 * uSpeed + uAudioBass * 0.65);


  // v4: Deep indigo-crimson night sky base
  vec3 col = vec3(0.026, 0.008, 0.024);


  float spacingZ = 1.45;
  for (int i = 0; i < 18; i++) {
    float fi = float(i);
    float zPos = floor((travelZ + fi * 0.62) / spacingZ) * spacingZ;
    float t = (zPos - travelZ) / 1.1;


    if (t > 0.0 && t < 26.0) {
      float scale = 1.0 + t * 0.28;
      vec2 p = uv * scale;
      p.y += 0.08;


      float d = sdTorii(p, 1.0);
      float fade = exp(-t * 0.072);
      float pulse = 0.85 + 0.25 * sin(TIME * 2.8 + zPos * 0.8) + uAudioBass * 0.5;


      vec3 gateCol = cosPalette(
        zPos * 0.05,
        vec3(0.85, 0.16, 0.08),
        vec3(0.45, 0.12, 0.04),
        vec3(1.0, 0.8, 0.5),
        vec3(0.0, 0.08, 0.15)
      );


      float gateAA = 1.0 - smoothstep(0.0, px * (1.8 + t * 0.28), d);
      float gateGlow = exp(-max(d, 0.0) * 18.0);
      col += gateCol * (gateGlow * 0.58 + gateAA * 0.92 * (1.0 + uAudioHigh * 0.35)) * fade * pulse * uGlowGain;


      // Golden lantern pairs
      vec2 lanL = p - vec2(-0.56, 0.28);
      vec2 lanR = p - vec2(0.56, 0.28);
      float dLan = min(length(lanL), length(lanR)) - 0.065;
      float lanGlow = exp(-max(dLan, 0.0) * 14.0) * (0.75 + 0.25 * sin(TIME * 4.0 + zPos * 2.3) + uAudioHigh * 0.55);
      float lanAA = 1.0 - smoothstep(0.0, px * (1.8 + t * 0.28), dLan);
      col += vec3(1.48, 0.95, 0.22) * lanGlow * fade * 0.65 * uGlowGain;
      col += vec3(1.52, 1.38, 1.02) * lanAA * fade * 0.48;
    }
  }


  float centerR = length(uv);
  col += vec3(1.45, 0.92, 0.20) * exp(-centerR * 2.6) * (0.58 + uAudioBass * 0.65) * uGlowGain;
  col += vec3(1.42, 0.18, 0.08) * exp(-centerR * 4.8) * 0.42;


  // v3/v4 Tonemap + v4 anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}