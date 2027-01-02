/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_004: Pentagonal Reactor Core Tunnel with 5-fold pentagonal neon gates, plasma corner containment conduits, cobalt/electric-violet/white-hot palette, heavy corkscrew roll, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uTwistAmt", "LABEL": "Shaft Twist", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Reactor Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

// Regular pentagon SDF
float sdPentagon(vec2 p, float r) {
  const vec3 k = vec3(0.809016994, 0.587785252, 0.726542528);
  p.x = abs(p.x);
  p -= 2.0 * min(dot(vec2(-k.x, k.y), p), 0.0) * vec2(-k.x, k.y);
  p -= 2.0 * min(dot(vec2(k.x, k.y), p), 0.0) * vec2(k.x, k.y);
  p -= vec2(clamp(p.x, -r * k.z, r * k.z), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float roll = t * 0.22 + sin(t * 0.5) * 0.14;
  vec2 p = uv * rot2(roll);

  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);
  float z = 1.12 / r;
  float zScroll = z + t * (3.0 + uAudioBass * 1.6);

  // 5-fold twist along depth shaft
  float seg5 = (2.0 * PI) / 5.0;
  float ta = a + z * 0.14 * uTwistAmt;
  float a5 = mod(ta + PI, seg5) - seg5 * 0.5;

  // Deep reactor indigo base
  vec3 col = vec3(0.010, 0.008, 0.032);
  vec3 cobalt = vec3(0.18, 0.52, 1.58);
  vec3 violet = vec3(0.76, 0.24, 1.56);
  vec3 whiteHot = vec3(1.48, 1.52, 1.65);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Wall panels & ribbed steel shading
  vec2 wallUv = vec2(a5 * 4.5, zScroll * 1.3);
  vec2 cell = floor(wallUv);
  vec2 f = fract(wallUv) - 0.5;
  float rnd = hash21(cell);
  float bevel = smoothstep(0.0, 0.09, -max(abs(f.x) - 0.45, abs(f.y) - 0.44));
  float depthFade = exp(-z * 0.105);
  col += vec3(0.024, 0.032, 0.095) * (0.35 + 0.65 * bevel) * (0.65 + 0.35 * rnd) * depthFade;

  // 5 glowing plasma corner conduits
  float dConduit = abs(abs(a5) - seg5 * 0.46) * r;
  col += cobalt * ((1.0 - smoothstep(0.0, px * 1.8, dConduit)) * 1.1 + exp(-max(dConduit, 0.0) * 28.0) * 0.55) * depthFade * hiBoost;

  // 4-layer advancing pentagonal reactor gates
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float gz = fract(t * 0.46 + fi * 0.25);
    float scale = mix(0.06, 1.35, gz * gz) * (1.0 + uAudioBass * 0.09);
    vec2 gp = p * rot2(fi * 0.25 - z * 0.02);
    float dPen = abs(sdPentagon(gp, scale)) - 0.008 * mix(0.45, 1.9, gz);
    float gFade = smoothstep(0.0, 0.16, gz) * (1.0 - smoothstep(0.76, 1.0, gz));
    vec3 gCol = mod(fi, 2.0) < 0.5 ? violet : whiteHot;
    col += gCol * ((1.0 - smoothstep(0.0, px * 1.8, dPen)) * 1.15 + exp(-max(dPen, 0.0) * 30.0) * 0.44) * gFade * hiBoost;
  }

  // Heartbeat core glow
  col += mix(cobalt, violet, 0.5 + 0.5 * sin(t * 1.8)) * exp(-r * 6.5) * (0.55 + uAudioBass * 0.55);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
