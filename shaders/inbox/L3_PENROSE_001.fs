/*{
  "DESCRIPTION": "L3_PENROSE_001 - High-density 5-fold Penrose quasicrystal with crisp glassy dichroic tiles, luminous star nodes, and multi-tier glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENROSE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.5, "MAX": 10.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.55 },
    { "NAME": "uTileGlow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.05, 0.88, 1.0, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.62, 0.20, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.28, 1.0] }
  ]
}*/

const float PI = 3.14159265359;
const float TAU = 6.28318530718;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed;

  // Slow sacred rotation + subtle bass-reactive zoom breath
  float breath = 1.0 - 0.055 * uAudioLow * sin(t * 2.0);
  vec2 p = rot2(t * 0.065) * uv * (uScale * breath);

  // De Bruijn 5-fold pentagrid (authentic aperiodic quasicrystal basis)
  float sumCos = 0.0;
  float minD1 = 10.0;
  float minD2 = 10.0;
  float tileHash = 0.0;
  float edgeGlow = 0.0;
  float edgeCore = 0.0;
  float edgeBevel = 0.0;
  float edgeColorMix = 0.0;
  float lw = max(uLineWidth, 0.5);

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float ang = fi * TAU / 5.0;
    vec2 dir = vec2(cos(ang), sin(ang));
    float shift = 0.2 + 0.1732 * fi + 0.08 * sin(t * 0.42 + fi * 1.3);
    float g = dot(p, dir) + shift;

    float cellId = floor(g);
    float distLine = abs(fract(g + 0.5) - 0.5);

    sumCos += cos(g * TAU);

    if (distLine < minD1) {
      minD2 = minD1;
      minD1 = distLine;
    } else if (distLine < minD2) {
      minD2 = distLine;
    }

    tileHash += sin(cellId * (1.713 + fi * 0.618) + fi * 2.13);

    float aa = max(fwidth(g), 0.008) * lw;
    float c = exp(-distLine / max(aa * 0.85, 0.007));
    float bev = exp(-distLine * (28.0 / lw));
    float halo = exp(-distLine * (9.0 / lw)) * 0.34;

    edgeCore += c;
    edgeBevel += bev;
    edgeGlow += halo;
    edgeColorMix += c * (0.5 + 0.5 * sin(ang * 2.0 + t * 0.65));
  }

  float normMix = clamp(edgeColorMix / max(edgeCore, 0.001), 0.0, 1.0);
  float qc = sumCos / 5.0;

  // Crisp glassy dichroic tile coloring (distinct faceted jewel cells)
  float idVal = fract(tileHash * 3.173);
  float facetWave = 0.5 + 0.5 * sin(r * 7.5 - t * 1.1 + qc * 3.2 + idVal * TAU);
  float diagSweep = exp(-pow(sin(p.x * 0.35 + p.y * 0.28 - t * 0.85), 2.0) * 5.0);

  vec3 tileCol = mix(uColorCyan.rgb * 0.45, uColorViolet.rgb * 0.52, smoothstep(0.18, 0.82, idVal));
  if (idVal > 0.76) {
    tileCol = mix(tileCol, uColorGold.rgb * 0.62, 0.68);
  }
  float glassBevel = smoothstep(0.01, 0.14, minD1) * (0.64 + 0.36 * (qc * 0.5 + 0.5));
  float facetLit = (0.34 + 0.56 * facetWave + 0.62 * diagSweep * (0.65 + 0.55 * uAudioLow)) * glassBevel;
  tileCol *= facetLit * uTileGlow;

  // Star-hub luminous vertices where two or more quasicrystal lines intersect
  float vertexDist = length(vec2(minD1, minD2));
  float vertexCore = exp(-vertexDist * 30.0);
  float vertexHalo = exp(-vertexDist * 9.5) * 0.50;

  // Smooth radiant central 5-fold crystal gem (eliminates dead center hole without pinching)
  float centerAng = atan(p.y, p.x);
  float starShape = 0.5 + 0.5 * cos(centerAng * 5.0);
  float centerCore = exp(-r * 6.8) * (0.68 + 0.32 * starShape) * (0.85 + 0.45 * uAudioLow);
  float centerRing = exp(-abs(r - 0.145) * 34.0) * (0.42 + 0.35 * uAudioHigh);

  // Soft circular micro-glint dust (no blocky squares!)
  vec2 spUv = uv * 115.0;
  vec2 spCell = floor(spUv);
  vec2 spLocal = fract(spUv) - 0.5;
  float spRnd = hash21(spCell + floor(t * 0.65));
  float spDot = exp(-dot(spLocal, spLocal) * 28.0);
  float sparkle = step(0.86 - 0.10 * uAudioHigh, spRnd) * spDot * smoothstep(0.04, 0.22, minD1);

  vec3 edgeCol = mix(uColorCyan.rgb, uColorViolet.rgb, normMix);
  edgeCol = mix(edgeCol, uColorGold.rgb, smoothstep(0.65, 1.35, edgeCore) * 0.42);

  vec3 col = vec3(0.0);
  col += tileCol;
  col += edgeCol * (edgeCore * 0.90 + edgeBevel * 0.40 + edgeGlow * 0.50);
  col += mix(uColorGold.rgb, vec3(1.0, 0.96, 0.88), 0.48) * (vertexCore * (1.22 + 0.72 * uAudioHigh) + vertexHalo * 0.52);
  col += mix(uColorCyan.rgb, uColorGold.rgb, 0.42) * (centerCore * 0.78 + centerRing) * (uCenterGap < 0.005 ? 1.0 : 0.0);
  col += vec3(1.0, 0.95, 0.82) * sparkle * (0.55 + 0.85 * diagSweep) * (0.85 + 0.55 * uAudioHigh);

  float centerMask = (uCenterGap > 0.005)
    ? smoothstep(uCenterGap, uCenterGap + 0.09, r)
    : 1.0;
  float edgeMask = 1.0 - smoothstep(0.64, 0.98, r);
  col *= centerMask * edgeMask * (0.95 + 0.35 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.32);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
