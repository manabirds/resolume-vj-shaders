/*{
  "DESCRIPTION": "L3_PENROSE_001 - Full-bleed 5-fold Penrose quasicrystal v3 with continuous phase morphing, travelling edge light pulses, and glassy dichroic tiles",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENROSE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.5, "MAX": 10.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uTileGlow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.2 },
    { "NAME": "uPulseAmt", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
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

  // Dynamic rotation + subtle bass-reactive zoom breath
  float breath = 1.0 - 0.06 * uAudioLow * sin(t * 2.4);
  vec2 p = rot2(t * 0.14) * uv * (uScale * breath);

  // De Bruijn 5-fold pentagrid with continuous phase drift & travelling pulses
  float sumCos = 0.0;
  float minD1 = 10.0;
  float minD2 = 10.0;
  float tileHash = 0.0;
  float edgeGlow = 0.0;
  float edgeCore = 0.0;
  float edgeBevel = 0.0;
  float edgePulse = 0.0;
  float edgeColorMix = 0.0;
  float lw = max(uLineWidth, 0.5);

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float ang = fi * TAU / 5.0;
    vec2 dir = vec2(cos(ang), sin(ang));
    vec2 tangent = vec2(-dir.y, dir.x);

    // Continuous non-rational drift morphs the quasicrystal continuously
    float drift = 0.2 + 0.1732 * fi + t * (0.18 + 0.035 * fi) + 0.16 * sin(t * 0.72 + fi * 1.3);
    float g = dot(p, dir) + drift;
    float along = dot(p, tangent);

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

    // Travelling neon laser pulse racing along each grid direction
    float pWave = pow(max(0.5 + 0.5 * sin(along * 0.78 - t * 3.2 + fi * 1.9), 0.0), 10.0);
    float pulseHit = c * pWave * (0.85 + 0.65 * uAudioHigh);

    edgeCore += c;
    edgeBevel += bev;
    edgeGlow += halo;
    edgePulse += pulseHit;
    edgeColorMix += c * (0.5 + 0.5 * sin(ang * 2.0 + t * 0.85));
  }

  float normMix = clamp(edgeColorMix / max(edgeCore, 0.001), 0.0, 1.0);
  float qc = sumCos / 5.0;

  // Crisp glassy dichroic tile coloring with dynamic sweeping light bands
  float idVal = fract(tileHash * 3.173);
  float facetWave = 0.5 + 0.5 * sin(r * 6.5 - t * 2.2 + qc * 3.2 + idVal * TAU);
  float diagSweep = exp(-pow(sin(p.x * 0.32 + p.y * 0.26 - t * 1.45), 2.0) * 4.5);

  vec3 tileCol = mix(uColorCyan.rgb * 0.45, uColorViolet.rgb * 0.52, smoothstep(0.18, 0.82, idVal));
  if (idVal > 0.76) {
    tileCol = mix(tileCol, uColorGold.rgb * 0.62, 0.68);
  }
  float glassBevel = smoothstep(0.01, 0.14, minD1) * (0.64 + 0.36 * (qc * 0.5 + 0.5));
  float facetLit = (0.34 + 0.56 * facetWave + 0.68 * diagSweep * (0.65 + 0.55 * uAudioLow)) * glassBevel;
  tileCol *= facetLit * uTileGlow;

  // Luminous crystalline vertices at intersections
  float vertexDist = length(vec2(minD1, minD2));
  float vertexCore = exp(-vertexDist * 30.0);
  float vertexHalo = exp(-vertexDist * 9.5) * 0.50;

  // Smooth radiant 5-fold central crystal gem
  float centerAng = atan(p.y, p.x);
  float starShape = 0.5 + 0.5 * cos(centerAng * 5.0 - t * 0.8);
  float centerCore = exp(-r * 6.5) * (0.65 + 0.35 * starShape) * (0.85 + 0.45 * uAudioLow);
  float centerRing = exp(-abs(r - (0.145 + 0.025 * sin(t * 2.0))) * 32.0) * (0.45 + 0.38 * uAudioHigh);

  // Soft circular micro-glint dust
  vec2 spUv = uv * 115.0;
  vec2 spCell = floor(spUv);
  vec2 spLocal = fract(spUv) - 0.5;
  float spRnd = hash21(spCell + floor(t * 0.9));
  float spDot = exp(-dot(spLocal, spLocal) * 28.0);
  float sparkle = step(0.86 - 0.10 * uAudioHigh, spRnd) * spDot * smoothstep(0.04, 0.22, minD1);

  vec3 edgeCol = mix(uColorCyan.rgb, uColorViolet.rgb, normMix);
  edgeCol = mix(edgeCol, uColorGold.rgb, smoothstep(0.65, 1.35, edgeCore) * 0.42);

  // Full-bleed edge-to-edge output (NO dark radial edgeMask!)
  vec3 col = vec3(0.0);
  col += tileCol;
  col += edgeCol * (edgeCore * 0.88 + edgeBevel * 0.40 + edgeGlow * 0.48);
  col += mix(uColorGold.rgb, vec3(1.0, 0.98, 0.92), 0.55) * (edgePulse * uPulseAmt * 1.45);
  col += mix(uColorGold.rgb, vec3(1.0, 0.96, 0.88), 0.48) * (vertexCore * (1.22 + 0.72 * uAudioHigh) + vertexHalo * 0.50);
  col += mix(uColorCyan.rgb, uColorGold.rgb, 0.42) * (centerCore * 0.75 + centerRing);
  col += vec3(1.0, 0.95, 0.82) * sparkle * (0.55 + 0.85 * diagSweep) * (0.85 + 0.55 * uAudioHigh);

  col *= (0.95 + 0.35 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.32);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
