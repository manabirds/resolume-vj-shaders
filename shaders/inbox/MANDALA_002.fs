/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MANDALA_002: Sri Yantra Prism Mandala with layered counter-pointing equilateral triangles inside a concentric lotus petal ring, vibrant magenta/gold/violet palette on deep indigo, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDALA", "GEOMETRY", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Spin Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "LABEL": "Triangle Layers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdEqTriangle(vec2 p, float r) {
  const float k = 1.7320508;
  p.x = abs(p.x) - r;
  p.y = p.y + r / k;
  if (p.x + k * p.y > 0.0) p = vec2(p.x - k * p.y, -k * p.x - p.y) / 2.0;
  p.x -= clamp(p.x, -2.0 * r, 0.0);
  return -length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.014, 0.005, 0.028);
  vec3 magenta = vec3(1.56, 0.16, 0.82);
  vec3 gold = vec3(1.58, 1.18, 0.28);
  vec3 violet = vec3(0.72, 0.24, 1.56);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // Counter-pointing equilateral triangle yantra layers
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    if (fi >= uLayers) break;
    float sc = 0.16 + fi * 0.068 + 0.01 * sin(t * 2.0 + fi);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    vec2 tp = p * rot2(t * 0.18 * dir + (mod(fi, 2.0) < 0.5 ? 0.0 : PI));
    float dTri = abs(sdEqTriangle(tp, sc)) - 0.004;
    vec3 tCol = mod(fi, 2.0) < 0.5 ? gold : magenta;
    col += tCol * ((1.0 - smoothstep(0.0, px * 1.8, dTri)) * 1.15 + exp(-max(dTri, 0.0) * 32.0) * 0.42) * hiBoost;
  }

  // Surrounding 16-petal lotus crown ring
  float lotusWave = 0.36 + 0.055 * abs(sin((a - t * 0.12) * 8.0));
  float dLotus = abs(r - lotusWave) - 0.0045;
  col += violet * ((1.0 - smoothstep(0.0, px * 1.8, dLotus)) * 1.1 + exp(-max(dLotus, 0.0) * 28.0) * 0.5) * hiBoost;

  // Glowing bindu center point
  col += vec3(1.62, 1.54, 1.28) * exp(-r * 18.0) * (1.1 + uAudioBass * 0.5);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
