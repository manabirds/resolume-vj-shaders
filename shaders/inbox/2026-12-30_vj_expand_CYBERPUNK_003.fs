/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Cyberpunk Data Highway & Holographic Monolith Grid with blazing perspective lanes and neon skyline arcs (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERPUNK", "CYBER", "GRID", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drive Speed", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uNeonGain", "LABEL": "Neon Gain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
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
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float drive = TIME * (3.6 * uSpeed + uAudioBass * 1.2);


  vec3 col = vec3(0.02, 0.01, 0.045);
  vec3 neonPink = vec3(1.48, 0.14, 0.65);
  vec3 neonCyan = vec3(0.08, 0.96, 1.52);
  vec3 amber = vec3(1.45, 0.68, 0.12);


  // Dual perspective ground/ceiling data highway
  float yAbs = abs(uv.y);
  if (yAbs > 0.008) {
    float z = 0.62 / yAbs;
    float x = uv.x * z;
    float zScroll = z + drive;


    vec2 gUv = vec2(x * 1.1, zScroll * 0.85);
    vec2 cell = floor(gUv);
    vec2 f = fract(gUv) - 0.5;
    float rnd = hash21(cell);


    float lineX = exp(-abs(f.x) * 28.0);
    float lineZ = exp(-abs(f.y) * 28.0);
    float laneDash = step(0.45, fract(zScroll * 0.55 + rnd)) * exp(-abs(uv.x) * 2.2);


    float fade = exp(-z * 0.14);
    vec3 gCol = uv.y < 0.0 ? mix(neonCyan, neonPink, 0.35 + 0.35 * sin(z * 0.25)) : mix(neonPink, neonCyan, 0.4);
    col += gCol * (lineX * 0.85 + lineZ * 0.72) * fade * uNeonGain;
    col += amber * laneDash * 0.45 * fade * (0.6 + uAudioHigh * 0.8);


    // Side monolith light pillars
    float pillarMask = step(1.6, abs(x));
    float bar = exp(-abs(f.y) * 14.0) * step(0.58, rnd) * pillarMask;
    col += mix(neonPink, neonCyan, rnd) * bar * fade * 0.95 * uNeonGain;
  }


  // Horizon plasma core & cyber sun arcs
  float hLine = exp(-abs(uv.y) * 26.0);
  col += mix(neonPink, amber, 0.45) * hLine * (0.85 + uAudioBass * 0.75) * uNeonGain;


  float r = length(uv);
  float arc = exp(-abs(r - 0.34 - uAudioBass * 0.04) * 28.0) * (0.5 + 0.5 * sin(atan(uv.y, uv.x) * 8.0 + TIME * 2.4));
  col += neonCyan * arc * 0.55 * uNeonGain;
  col += neonPink * exp(-r * 3.8) * 0.48 * uNeonGain;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}