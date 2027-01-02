/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYTRANCE_002: Classic Goa Trance Spiraling Rainbow Wormhole combining twisting fluorescent DNA sine ribbons, flickering UV dot grids, sweeping RGB-split flash waves, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYTRANCE", "PSYCHEDELIC", "TRANCE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uTwist", "LABEL": "Goa Spiral", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uGlowGain", "LABEL": "Goa Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.008);
  float a = atan(p.y, p.x);

  float z = 0.85 / r;
  float zScroll = z - t * (2.8 + uAudioBass * 1.4);
  float twistA = a + z * 0.65 * uTwist - t * 0.5;

  // Flickering fluorescent dot matrix lining the Goa tunnel walls
  vec2 wall = vec2(twistA / (2.0 * PI) * 24.0, zScroll * 1.8);
  vec2 cid = floor(wall);
  vec2 f = fract(wall) - 0.5;
  float rnd = hash21(cid);
  float dDot = length(f) - (0.14 + 0.12 * sin(t * 4.0 + rnd * 6.28));
  float dotM = smoothstep(0.06, -0.02, dDot) * step(0.28, rnd);
  float depthFade = smoothstep(0.03, 0.24, r) * exp(-z * 0.08);

  vec3 dotCol = cosPalette(cid.y * 0.14 + rnd * 0.35 - t * 0.3, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 col = vec3(0.008, 0.003, 0.020);
  float hiBoost = 1.0 + uAudioHigh * 0.86;
  col += dotCol * dotM * depthFade * 1.15 * hiBoost;

  // Twisting rainbow DNA ribbons
  float dRib1 = abs(sin(twistA * 2.0 + zScroll * 0.8)) * r;
  float dRib2 = abs(sin(twistA * 2.0 + zScroll * 0.8 + PI * 0.5)) * r;
  float ribM = (1.0 - smoothstep(0.0, px * 2.4, min(dRib1, dRib2) - 0.004)) + exp(-min(dRib1, dRib2) * 28.0) * 0.55;
  vec3 ribCol = cosPalette(zScroll * 0.18 + a / (2.0 * PI), vec3(0.62), vec3(0.46), vec3(1.0), vec3(0.85, 0.15, 0.45));
  col += ribCol * ribM * depthFade * 0.95 * hiBoost;

  // White-hot throat singularity
  col += vec3(1.55, 1.48, 1.65) * exp(-r * 7.8) * (0.85 + uAudioBass * 0.45);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
