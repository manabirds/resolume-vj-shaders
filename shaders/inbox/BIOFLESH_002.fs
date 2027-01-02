/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOFLESH_002: Mutating Mitosis Flesh Cells with wet organic Voronoi cell membranes, pulsing sickly-crimson and bone-white nuclei, slimy subsurface rim glow, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOFLESH", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Mutate Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCellScale", "LABEL": "Cell Density", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.5, "MAX": 9.5 },
    { "NAME": "uGlowGain", "LABEL": "Organic Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

vec2 hash22(vec2 p) {
  float n = sin(dot(p, vec2(127.1, 311.7))) * 43758.5453;
  return fract(vec2(n, n * 1.2154));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (uCellScale - uAudioBass * 0.48);
  vec2 n = floor(p);
  vec2 f = fract(p);

  float md = 8.0;
  vec2 mg = vec2(0.0);
  vec2 mr = vec2(0.0);
  float cidHash = 0.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t * 0.9 + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
        cidHash = hash21(n + g);
      }
    }
  }
  float edge = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = mg + vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t * 0.9 + 6.2831 * o);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 1e-5) {
        edge = min(edge, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }

  float nucDist = sqrt(max(md, 0.0));
  float pulse = 0.72 + 0.28 * sin(t * 3.8 + cidHash * 6.28) + uAudioBass * 0.3;
  float nuc = smoothstep(0.24 * pulse, 0.06, nucDist);
  float membrane = 1.0 - smoothstep(0.0, px * uCellScale * 2.0 + 0.055, edge);

  vec3 dermis = vec3(0.11, 0.020, 0.026);
  vec3 crimson = vec3(1.52, 0.14, 0.20);
  vec3 boneCore = vec3(1.54, 1.38, 1.08);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  vec3 col = dermis * smoothstep(0.0, 0.18, edge);
  col += crimson * (exp(-edge * 12.0) * 0.75 + membrane * 0.85) * hiBoost;
  col += mix(crimson, boneCore, nuc) * nuc * (0.95 + 0.35 * sin(t * 5.0 + cidHash * 12.0));
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
