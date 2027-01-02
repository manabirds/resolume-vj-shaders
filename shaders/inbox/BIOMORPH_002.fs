/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOMORPH_002: Radiolarian Bone Lattice with symmetric spiky calcareous micro-skeleton shell, cellular honeycomb pores, electric teal/pearl bioluminescent rim glow, pulsing nucleus, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOMORPH", "ORGANIC", "DEEPSEA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSpikes", "LABEL": "Spine Count", "TYPE": "float", "DEFAULT": 8.0, "MIN": 5.0, "MAX": 14.0 },
    { "NAME": "uGlowGain", "LABEL": "Shell Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

float voronoiEdge(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) { md = d; mr = r; mg = g; }
    }
  }
  md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = mg + vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t + 6.2831 * o);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 0.00001) {
        md = min(md, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }
  return md;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14) * rot2(t * 0.18);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);
  float nS = max(floor(uSpikes + 0.5), 5.0);

  // Calcareous spiky silhouette
  float spikeR = 0.25 + 0.18 * pow(abs(cos(a * nS * 0.5)), 6.0) + uAudioBass * 0.03;
  float inBody = 1.0 - smoothstep(spikeR - px * 2.0, spikeR + px * 2.0, r);
  float rim = exp(-abs(r - spikeR) * 42.0);
  float edge = voronoiEdge(p * 11.0, t * 0.8);
  float pore = 1.0 - smoothstep(0.05, 0.14, edge);

  vec3 teal = vec3(0.16, 1.54, 1.48);
  vec3 pearl = vec3(1.52, 1.58, 1.46);
  vec3 cobalt = vec3(0.18, 0.42, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.004, 0.010, 0.022);
  col += mix(cobalt, pearl, pore) * inBody * (0.45 + 0.65 * pore) * hiBoost;
  col += teal * rim * 1.15 * hiBoost;
  col += pearl * exp(-r * 11.0) * (0.9 + uAudioBass * 0.55);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
