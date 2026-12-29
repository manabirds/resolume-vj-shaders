/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Faceted crystal refraction with hyperbolic circle-inversion folding, geodesic curved arcs, chromatic dispersion, and prismatic diamond sparkles.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 crystalSample(vec2 uv, float loopPhase, float highDrive) {
  vec2 p = uv * (0.65 + uScale * 0.18);
  float r2 = dot(p, p);
  float poincareRim = exp(-abs(sqrt(max(r2, 0.0001)) - 0.85) * 18.0);

  p = p / max(r2, 0.06);
  float rotA = loopPhase * 0.5;
  float ca = cos(rotA); float sa = sin(rotA);
  p = mat2(ca, -sa, sa, ca) * p;

  const int FOLDS = 5;
  vec2 foldId = vec2(0.0);
  float minEdge = 10.0;
  for (int i = 0; i < FOLDS; i++) {
    p = abs(p) - 0.42;
    float ang = 0.523598 + float(i) * 0.35 + loopPhase * 0.25;
    vec2 n = vec2(cos(ang), sin(ang));
    float d = dot(p, n);
    p -= 2.0 * min(0.0, d) * n;
    foldId += sign(p) * float(i + 1);
    float geodesic = abs(length(p - vec2(0.55, 0.35)) - 0.62);
    minEdge = min(minEdge, min(abs(d), geodesic));
  }

  float h1 = fract(sin(dot(foldId, vec2(127.1, 311.7))) * 43758.5453);
  float h2 = fract(sin(dot(foldId, vec2(269.5, 183.3))) * 43758.5453);
  vec3 facetN = normalize(vec3((h1 - 0.5) * 1.4, (h2 - 0.5) * 1.4, 1.0));
  vec3 lightDir = normalize(vec3(cos(loopPhase), sin(loopPhase * 1.5), 1.1));
  float ndotl = max(dot(facetN, lightDir), 0.0);
  float glint = pow(ndotl, 14.0) * uSparkle * (0.85 + 1.8 * highDrive);

  float facetEdge = exp(-minEdge * 22.0);
  float perimShimmer = poincareRim * (0.5 + 0.5 * sin(atan(uv.y, uv.x) * 12.0 + loopPhase * 3.0)) * (0.6 + highDrive);

  vec3 sapphire = vec3(0.04, 0.14, 0.48);
  vec3 cyan = vec3(0.08, 0.85, 1.0);
  vec3 magenta = vec3(0.92, 0.22, 0.85);
  vec3 base = mix(sapphire, mix(cyan, magenta, h2), 0.35 + 0.65 * ndotl);

  return base + vec3(0.95, 0.98, 1.0) * (glint + facetEdge * 0.55 + perimShimmer * 0.85);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float highDrive = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  vec2 dispVec = normalize(uv + vec2(0.0001)) * uDispersion * (1.0 + 0.6 * highDrive);
  float r = crystalSample(uv + dispVec, loopPhase, highDrive).r;
  float g = crystalSample(uv, loopPhase, highDrive).g;
  float b = crystalSample(uv - dispVec, loopPhase, highDrive).b;

  vec3 col = vec3(r, g, b);
  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
