/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical caustics and crystal refraction pattern with hyperbolic circle-inversion folding, geodesic curved arcs, iterative trigonometric domain warping, and RGB chromatic dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

vec2 hyperbolicInvert(vec2 p, float loopAngle) {
  float r2 = max(dot(p, p), 1e-4);
  vec2 inv = p / r2;
  float c = cos(loopAngle * 0.5), s = sin(loopAngle * 0.5);
  inv = vec2(c * inv.x - s * inv.y, s * inv.x + c * inv.y);
  return mix(p, inv, smoothstep(0.25, 1.15, sqrt(r2)));
}

float causticField(vec2 p, float loopAngle, float warpAmt) {
  vec2 z = p;
  float acc = 0.0;
  const int OCTAVES = 4;
  for (int i = 0; i < OCTAVES; i++) {
    float fi = float(i);
    float freq = 1.0 + fi * 0.65;
    vec2 shift = vec2(sin(z.y * freq + loopAngle + fi), cos(z.x * freq - loopAngle + fi * 1.3));
    z += shift * (warpAmt * 0.36 / (1.0 + 0.35 * fi));
    acc += sin(z.x * 1.7 + cos(z.y * 1.9 - loopAngle)) / (1.0 + 0.4 * fi);
  }
  return acc * 0.5;
}

float geodesicArcShimmer(vec2 uv, float loopAngle, float kick) {
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float arcDist = abs(length(vec2(abs(uv.x) - 0.62, abs(uv.y) - 0.62)) - 0.52);
  float fw = max(fwidth(arcDist), 0.003);
  float arcGlow = exp(-arcDist / fw * 0.85) + 0.3 * exp(-arcDist * 22.0);
  float perimeter = smoothstep(0.45, 0.98, r) * (0.65 + 0.35 * sin(theta * 8.0 + loopAngle * 2.0));
  return arcGlow * (0.55 + 0.75 * kick) + perimeter * 0.35;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float shimmerHigh = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  vec2 hypUV = hyperbolicInvert(uv * 1.15, loopAngle);
  vec2 baseP = hypUV * (uScale * (0.45 + 0.12 * kick));

  vec2 dispVec = normalize(uv + vec2(0.001, 0.001)) * uDispersion * (1.0 + 1.4 * kick);
  float dR = causticField(baseP + dispVec * 3.0, loopAngle, uWarp);
  float dG = causticField(baseP, loopAngle, uWarp);
  float dB = causticField(baseP - dispVec * 3.0, loopAngle, uWarp);

  float cR = pow(clamp(0.01 / (abs(dR) + 0.01), 0.0, 1.0), uGlow);
  float cG = pow(clamp(0.01 / (abs(dG) + 0.01), 0.0, 1.0), uGlow);
  float cB = pow(clamp(0.01 / (abs(dB) + 0.01), 0.0, 1.0), uGlow);

  vec3 prism = vec3(cR, cG, cB) * mix(vec3(0.22, 0.78, 1.0), vec3(1.0, 0.48, 0.88), 0.5 + 0.5 * sin(loopAngle + length(uv) * 2.0));
  float geo = geodesicArcShimmer(uv, loopAngle, kick);
  vec3 deepBase = mix(vec3(0.01, 0.03, 0.08), vec3(0.04, 0.12, 0.24), smoothstep(0.0, 1.1, length(uv)));

  vec3 col = deepBase + prism * (1.1 + 0.85 * kick) + vec3(0.35, 0.90, 1.0) * geo * (0.6 + 0.7 * shimmerHigh);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
