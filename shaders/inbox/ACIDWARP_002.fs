/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ACIDWARP_002: Melting Tie-Dye Psychedelic Spiral with polar-twisted rainbow Cosine Palette ripples, RGB chromatic ridge split, bass rubber breathing, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ACIDWARP", "PSYCHEDELIC", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Melt Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSwirl", "LABEL": "Tie-Dye Twist", "TYPE": "float", "DEFAULT": 4.5, "MIN": 1.5, "MAX": 9.0 },
    { "NAME": "uGlowGain", "LABEL": "Color Gain", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float evalDye(vec2 p, float t, float swirl, float bass) {
  float r = max(length(p), 0.004);
  float a = atan(p.y, p.x);
  float wobble = sin(a * 5.0 - t * 1.4) * 0.14 + cos(r * 9.0 - t * 2.2) * (0.08 + bass * 0.08);
  return sin(a * 3.0 + (r + wobble) * swirl * 2.2 - t * 2.6)
       + 0.5 * cos(a * 7.0 - r * swirl * 1.4 + t * 1.8);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.18);
  float split = 0.006 + uAudioHigh * 0.022 + px * 2.0;
  vec2 dir = normalize(p + vec2(0.0001));

  float vR = evalDye(p + dir * split, t, uSwirl, uAudioBass);
  float vG = evalDye(p, t, uSwirl, uAudioBass);
  float vB = evalDye(p - dir * split, t, uSwirl, uAudioBass);

  vec3 baseCol = cosPalette(vG * 0.35 + length(p) * 0.45 - t * 0.28, vec3(0.54), vec3(0.50), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 splitRGB = vec3(0.5 + 0.5 * sin(vR * 3.2), 0.5 + 0.5 * sin(vG * 3.2), 0.5 + 0.5 * sin(vB * 3.2));
  float ridge = smoothstep(0.55, 0.98, abs(sin(vG * 3.2)));

  float hiBoost = 1.0 + uAudioHigh * 0.85;
  vec3 col = mix(baseCol * 0.68, splitRGB * 1.45, ridge * (0.45 + 0.45 * uAudioHigh)) * (0.7 + 0.45 * hiBoost);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
