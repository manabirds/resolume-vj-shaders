/*{
  "DESCRIPTION": "Sacred polygonal wireframe tunnel and kaleidoscopic mandala for Layer 3 overlay.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Geometric"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "geometryFold", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  return 0.55 + 0.45 * cos(6.2831853 * (t + hueShift + vec3(0.0, 0.33, 0.67)));
}

vec2 kaleido(vec2 p, float n) {
  float r = length(p);
  float a = (r > 0.0001) ? atan(p.y, p.x) : 0.0;
  float sector = 6.2831853 / max(n, 3.0);
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  return vec2(cos(a), sin(a)) * r;
}

float sacredDist(vec2 q, float t, float foldMix, float beatOffset) {
  float radius = 0.52 + 0.08 * beatOffset;
  float dPoly = abs(q.x - radius);
  float dHex = abs(max(q.x, q.x * 0.5 + q.y * 0.8660254) - 0.46);
  vec2 petal = abs(q) - vec2(0.30 + 0.14 * foldMix, 0.16);
  float dPetal = abs(length(petal) - (0.18 + 0.06 * foldMix));
  float dSpoke = abs(q.y) + smoothstep(0.55, 0.12, q.x) * 0.12;
  float dMandala = min(dPetal, dSpoke);
  float d = min(dPoly, dHex);
  return min(d, mix(dPoly, dMandala, foldMix));
}

void main() {
  vec2 res = RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / max(min(res.x, res.y), 1.0);

  float t = TIME * speed * 0.45;
  float nSym = floor(symmetry + 0.5);
  float beatWave = sin(t * 3.2) * 0.5 + 0.5;
  float beatAmp = 1.0 + pulse * (0.45 * beatWave);

  vec3 col = vec3(0.0);

  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float z = fract(fi * 0.125 - t * 0.32);
    float depthScale = mix(0.28, 3.2, z) / max(tunnelDepth, 0.15);
    float fade = smoothstep(0.0, 0.22, z) * smoothstep(1.0, 0.68, z);

    vec2 lp = uv * depthScale;
    lp = rot2(t * 0.28 + fi * 0.35 * (0.3 + geometryFold)) * lp;
    vec2 q = kaleido(lp, nSym);

    float d = sacredDist(q, t, geometryFold, pulse * sin(t * 2.5 + fi));

    float core = smoothstep(0.018 * (0.7 + lineGlow), 0.0, d);
    float aura = exp(-d * (26.0 / (0.35 + lineGlow))) * smoothstep(0.2, 0.0, d);
    float intensity = (core * 1.1 + aura * 0.75) * fade * beatAmp;

    vec3 layerCol = palette(fi * 0.11 + z * 0.35 - t * 0.12);
    col += layerCol * intensity;
  }

  vec2 centerQ = kaleido(rot2(-t * 0.35) * uv, nSym);
  float dCenter = abs(length(centerQ) - (0.11 + 0.03 * pulse * beatWave));
  float dStar = abs(centerQ.x - 0.14);
  float dCoreShape = min(dCenter, mix(dCenter, dStar, geometryFold));
  float centerGlow = (smoothstep(0.014, 0.0, dCoreShape) + exp(-dCoreShape * 34.0) * smoothstep(0.14, 0.0, dCoreShape)) * 0.85;
  col += palette(0.5 - t * 0.1) * centerGlow;

  col = clamp(col, 0.0, 1.0);
  float luma = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, luma);
}
