/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KALEIDO_008: Liquid Chrome Mirror Kaleidoscope with 10-fold polar folding, glossy concentric mercury ribbons with thin-film cyan/magenta Fresnel rim highlights, diamond glint flares, elastic bass pinch-zoom, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Chrome Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Elastic bass pinch-zoom
  float r0 = max(length(uv), 0.0005);
  float pinch = 1.0 - uAudioBass * 0.20 * exp(-r0 * 1.4);
  uv *= pinch;
  uv *= rot2(t * 0.14);

  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float seg = (2.0 * PI) / max(uSymmetry, 4.0);
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kUv = vec2(cos(a), sin(a)) * r;

  // Cool dark chrome-slate base
  vec3 col = vec3(0.008, 0.010, 0.014);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  // Layered liquid mercury ribbons
  float warp = sin(kUv.x * 11.0 - t * 1.8) * 0.35 + cos(kUv.y * 14.0 + t * 1.3) * 0.28;
  float phase = r * 15.0 + warp - t * 1.4;
  float ridge = sin(phase);
  float specBand = pow(max(ridge, 0.0), 6.0);
  float darkGroove = smoothstep(-0.3, 0.25, ridge);

  // Subtle thin-film cyan/magenta iridescence on steep specular edges
  float filmT = r * 0.85 + warp * 0.45 - t * 0.12;
  vec3 thinFilm = cosPalette(filmT, vec3(0.75), vec3(0.28), vec3(1.0), vec3(0.55, 0.25, 0.82));
  vec3 silver = vec3(1.38, 1.42, 1.50);

  col += mix(vec3(0.04, 0.05, 0.07), thinFilm * 0.85, darkGroove) * (0.45 + 0.55 * darkGroove);
  col += silver * specBand * 1.35 * hiBoost;

  // Crisp metallic edge contours
  float dContour = abs(ridge) * 0.04;
  col += thinFilm * (1.0 - smoothstep(0.0, px * 2.2, dContour)) * 0.52 * hiBoost;

  // Specular diamond glints
  float glint = pow(max(cos(a * uSymmetry * 0.5) * sin(r * 18.0 - t * 2.5), 0.0), 20.0);
  col += vec3(1.58, 1.60, 1.65) * glint * hiBoost * 0.9;

  // Center mirror jewel
  float dCenter = abs(r - (0.09 + uAudioBass * 0.03)) - 0.005;
  col += silver * (1.0 - smoothstep(0.0, px * 1.8, dCenter)) * 1.1;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
