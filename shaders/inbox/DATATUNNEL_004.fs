/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_004: Cyber Code Waterfall Data Tunnel with high-speed radial quantized pixel-bar matrix streams converging into depth, rectangular data gate frames, bright white head sparks, acid-lime/matrix-green palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Stream Speed", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uShardAmt", "LABEL": "Data Density", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Matrix Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  float r = max(length(p), 0.006);
  float a = atan(p.y, p.x);

  // Deep matrix black-green base
  vec3 col = vec3(0.003, 0.016, 0.006);
  vec3 acidLime = vec3(0.28, 1.58, 0.38);
  vec3 darkGreen = vec3(0.04, 0.65, 0.22);
  vec3 headWhite = vec3(1.42, 1.64, 1.44);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // Radial quantized pixel-bar matrix streams
  float z = 0.72 / r;
  float colCount = 44.0;
  float colF = (a + PI) / (2.0 * PI) * colCount;
  float colIdx = floor(colF);
  float colEdge = abs(fract(colF) - 0.5);
  float colRnd = hash21(vec2(colIdx, 3.17));

  float streamZ = z * 2.1 - t * (3.2 + colRnd * 2.8 + uAudioBass * 1.4);
  float rowIdx = floor(streamZ);
  float rowEdge = abs(fract(streamZ) - 0.5);
  float cellRnd = hash21(vec2(colIdx, rowIdx));

  float headPhase = fract((z * 0.32 - t * (0.55 + colRnd * 0.65) + colRnd));
  float trail = pow(headPhase, 3.2) * step(0.28 / max(uShardAmt, 0.3), cellRnd);
  float glyphMask = smoothstep(0.36, 0.22, colEdge) * smoothstep(0.38, 0.22, rowEdge);
  float depthFade = smoothstep(0.04, 0.28, r) * exp(-z * 0.08);
  col += mix(darkGreen, acidLime, trail) * glyphMask * trail * depthFade * 1.15 * hiBoost;
  col += headWhite * glyphMask * smoothstep(0.90, 0.99, headPhase) * depthFade * 1.25 * hiBoost;

  // 4 rectangular advancing data frame gates
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float gz = fract(t * 0.42 + fi * 0.25);
    float sc = mix(0.06, 1.18, gz * gz) * (1.0 + uAudioBass * 0.07);
    float dBox = abs(sdBox(p, vec2(sc * 1.32, sc * 0.78))) - 0.005 * mix(0.5, 2.0, gz);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.78, 1.0, gz));
    col += acidLime * ((1.0 - smoothstep(0.0, px * 1.8, dBox)) * 1.05 + exp(-max(dBox, 0.0) * 32.0) * 0.35) * fade * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
