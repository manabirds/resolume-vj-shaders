/*{
  "DESCRIPTION": "Iridescent liquid light gradients refracted through vertical fluted ribbed glass pillars (Layer 4 full-frame loop).",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "RIBGLASS"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318530718 * (c * t + d));
}

float liquidField(vec2 p, float t, float midBoost) {
  float w1 = sin(p.x * 2.4 + t * 1.1 + sin(p.y * 1.8 - t * 0.7));
  float w2 = cos(p.y * 3.1 - t * 0.85 + cos(p.x * 2.1 + t * 0.6));
  float w3 = sin((p.x + p.y) * 1.9 + t * 1.35);
  return (w1 + w2 * 0.8 + w3 * 0.6) * (0.38 + midBoost * 0.22);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float aspect = RENDERSIZE.x / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Partition UV space into periodic cylindrical ribs
  float ribCoord = uv.x * uRibs;
  float ribIndex = floor(ribCoord);
  float ribLocal = fract(ribCoord) * 2.0 - 1.0; // -1.0 .. 1.0 across each pillar

  // Analytical cylindrical lens normal
  float nx = ribLocal;
  float nz = sqrt(max(0.001, 1.0 - nx * nx));

  // Subtle per-rib phase & audio-reactive wave modulation
  float ribPhase = sin(ribIndex * 0.6180339 + t * 0.5) * 0.06;
  float refractStrength = uRefraction * (1.0 + uAudioMid * 0.45);
  vec2 refractOffset = vec2(nx * refractStrength, (1.0 - nz) * refractStrength * 0.45 + ribPhase);

  vec2 baseP = vec2((uv.x - 0.5) * aspect, uv.y - 0.5);

  // Chromatic dispersion across RGB channels through the fluted glass
  float disp = 0.035 * uRefraction * (1.0 + uAudioMid * 0.5);
  vec2 pR = baseP + refractOffset * (1.0 + disp);
  vec2 pG = baseP + refractOffset;
  vec2 pB = baseP + refractOffset * (1.0 - disp);

  float fR = liquidField(pR, t, uAudioMid);
  float fG = liquidField(pG, t, uAudioMid);
  float fB = liquidField(pB, t, uAudioMid);

  vec3 palA = vec3(0.50, 0.50, 0.55);
  vec3 palB = vec3(0.48, 0.48, 0.50);
  vec3 palC = vec3(1.00, 1.00, 1.00);
  vec3 palD = vec3(0.00, 0.33, 0.67);

  float iri = uIridescence;
  float cR = cosinePalette(fR * iri + nz * 0.18 + t * 0.06, palA, palB, palC, palD).r;
  float cG = cosinePalette(fG * iri + nz * 0.18 + t * 0.06, palA, palB, palC, palD).g;
  float cB = cosinePalette(fB * iri + nz * 0.18 + t * 0.06, palA, palB, palC, palD).b;

  vec3 col = vec3(cR, cG, cB);

  // Subtle specular highlight along cylinder crest & Fresnel edge shading
  float fresnel = pow(1.0 - nz, 2.2);
  float crest = pow(nz, 10.0) * (0.12 + uAudioMid * 0.18);
  col += vec3(0.85, 0.92, 1.0) * crest;
  col *= mix(1.0, 0.72, fresnel * 0.65);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
