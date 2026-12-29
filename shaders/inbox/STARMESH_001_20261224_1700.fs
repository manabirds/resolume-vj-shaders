/*{
  "DESCRIPTION": "STARMESH_001 - Full-bleed dual-layer parallax constellation mesh v3 (seamless 3x3) with diffraction star nodes and travelling signal pulses",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["STARMESH", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.6, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uPulseAmt", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.08, 0.90, 1.0, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.60, 0.24, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.44, 1.0] }
  ]
}*/

const float TAU = 6.28318530718;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec2 starPos(vec2 cell, float t, float seed) {
  vec2 n = hash22(cell + seed);
  return 0.5 + 0.30 * sin(t * (0.65 + 0.55 * n) + n * TAU);
}

float sdSeg(vec2 p, vec2 a, vec2 b, out float h) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-4), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 meshLayer(vec2 uv, float scale, float t, float seed, float linkD, float pulseAmt, float audioH, vec3 cNode, vec3 cEdge) {
  vec2 p = uv * scale;
  vec2 id = floor(p);
  vec2 f = fract(p);

  vec2 pts[9];
  int idx = 0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 off = vec2(float(x), float(y));
      pts[idx] = off + starPos(id + off, t, seed);
      idx++;
    }
  }

  vec3 col = vec3(0.0);
  vec2 pCenter = pts[4];

  for (int i = 0; i < 9; i++) {
    if (i == 4) continue;
    vec2 q = pts[i];
    float len = length(q - pCenter);
    float fade = smoothstep(linkD, linkD * 0.25, len);
    if (fade > 0.002) {
      float h = 0.0;
      float d = sdSeg(f, pCenter, q, h);
      float core = exp(-d * 82.0);
      float halo = exp(-d * 28.0) * 0.38;
      float pulse = pow(max(0.5 + 0.5 * sin(h * TAU - t * 3.4 + float(i) * 1.1), 0.0), 8.0);
      col += cEdge * (core * 0.90 + halo) * fade;
      col += mix(cNode, vec3(1.0), 0.5) * (core * pulse * pulseAmt * (0.65 + 0.75 * audioH)) * fade;
    }
  }

  vec2 pairs[4];
  pairs[0] = vec2(1.0, 3.0);
  pairs[1] = vec2(1.0, 5.0);
  pairs[2] = vec2(3.0, 7.0);
  pairs[3] = vec2(5.0, 7.0);
  for (int k = 0; k < 4; k++) {
    int ia = int(pairs[k].x);
    int ib = int(pairs[k].y);
    vec2 pa = pts[ia];
    vec2 pb = pts[ib];
    float len = length(pb - pa);
    float fade = smoothstep(linkD * 1.05, linkD * 0.35, len);
    if (fade > 0.002) {
      float h = 0.0;
      float d = sdSeg(f, pa, pb, h);
      float core = exp(-d * 88.0) * 0.68;
      float halo = exp(-d * 30.0) * 0.24;
      col += cEdge * (core + halo) * fade;
    }
  }

  for (int i = 0; i < 9; i++) {
    vec2 dv = f - pts[i];
    float dist = length(dv);
    float twinkle = 0.72 + 0.28 * sin(t * 3.8 + float(i) * 2.3 + id.x * 1.7 + id.y * 2.9);
    float starCore = exp(-dist * 28.0);
    float starHalo = exp(-dist * 11.5) * 0.42;
    float rays = exp(-abs(dv.x) * 52.0) * exp(-abs(dv.y) * 12.0)
               + exp(-abs(dv.y) * 52.0) * exp(-abs(dv.x) * 12.0);
    col += mix(cNode, vec3(1.0, 0.97, 0.90), 0.42) * (starCore * 1.25 + starHalo + rays * 0.42 * (0.65 + 0.65 * audioH)) * twinkle;
  }

  return col;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 uvFront = rot2(t * 0.055) * uv + vec2(t * 0.14, -t * 0.06);
  vec2 uvBack  = rot2(-t * 0.038) * uv + vec2(-t * 0.09, t * 0.08);

  float breath = 1.0 - 0.05 * uAudioLow * sin(t * 2.4);
  vec3 front = meshLayer(uvFront * breath, uScale, t * 1.05, 1.3, uLinkDist, uPulseAmt, uAudioHigh, uColorGold.rgb, uColorCyan.rgb);
  vec3 back  = meshLayer(uvBack, uScale * 1.45, t * 0.72, 7.9, uLinkDist * 1.05, uPulseAmt * 0.6, uAudioHigh, uColorCyan.rgb, uColorViolet.rgb) * 0.58;

  float wave = 0.5 + 0.5 * sin(uv.x * 3.2 + uv.y * 2.1 - t * 1.4);
  vec3 sheen = mix(uColorViolet.rgb, uColorCyan.rgb, wave) * (0.08 + 0.09 * uAudioLow);

  vec3 col = (front + back) * uGlow * (0.95 + 0.32 * uAudioLow) + sheen;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
