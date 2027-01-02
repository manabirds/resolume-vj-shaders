/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HATSUNODE_003: Asanoha Gold-Vermilion Tunnel with hypnotic receding perspective tiled in razor-sharp traditional Japanese hemp-leaf star lattice glowing in lacquer vermilion and radiant gold, crisp central shrine light, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HATSUNODE", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTileScale", "LABEL": "Pattern Scale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * rot2(sin(t * 0.25) * 0.14) * (1.0 - uAudioBass * 0.10);
  float r = max(length(p), 0.012);
  float a = atan(p.y, p.x);

  // Perspective tunnel UV mapping
  vec2 tuv = vec2(a / (2.0 * PI) * 6.0, 0.72 / r + t * (1.15 + uAudioBass * 0.45)) * (uTileScale * 0.28);
  vec2 gv = fract(tuv) - 0.5;
  vec2 ag = abs(gv);

  // Classic crisp Asanoha star diagonals & frame lines
  float dEdge = min(0.5 - ag.x, 0.5 - ag.y);
  float dDiag = min(abs(ag.x - ag.y), abs(ag.x + ag.y - 0.5)) * 0.7071;
  float dCross = min(ag.x, ag.y);
  float dStar = min(dEdge, min(dDiag, dCross));

  float lineW = max(px * 4.5, 0.025);
  float line = 1.0 - smoothstep(0.0, lineW, dStar);
  float glow = exp(-dStar * 22.0) * 0.48;
  float depthFade = smoothstep(0.02, 0.24, r);

  vec3 gold = vec3(1.62, 1.24, 0.30);
  vec3 vermilion = vec3(1.56, 0.16, 0.12);
  vec3 deepLac = vec3(0.032, 0.008, 0.008);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  float band = 0.5 + 0.5 * sin(tuv.y * 3.14159 - t * 2.0);
  vec3 patCol = mix(vermilion, gold, smoothstep(0.15, 0.85, band));

  vec3 col = deepLac;
  col += patCol * (line * 1.15 + glow) * depthFade * hiBoost;
  // Warm golden shrine horizon light at tunnel center
  col += mix(vermilion, gold, exp(-r * 8.0)) * exp(-r * 7.5) * (1.25 + uAudioBass * 0.55);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
