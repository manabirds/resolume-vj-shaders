/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Iridescent liquid light gradients refracted through vertical fluted ribbed glass pillars with analytical cylindrical lens normals, multi-octave domain warping, and iso-contour filaments.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

vec3 iridescentPalette(float t) {
  vec3 a = vec3(0.50, 0.48, 0.54);
  vec3 b = vec3(0.48, 0.45, 0.48);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.33, 0.67);
  return a + b * cos(TAU * (c * t + d));
}

float domainWarpScalar(vec2 p, float loopAngle, float breath) {
  vec2 q = p;
  float sum = 0.0;
  const int OCTAVES = 4;
  for (int i = 0; i < OCTAVES; i++) {
    float fi = float(i);
    float freq = 1.6 + fi * 0.85;
    q += vec2(sin(q.y * freq + loopAngle + fi), cos(q.x * freq - loopAngle * 0.5 + fi)) * (0.35 + 0.12 * breath);
    sum += sin(q.x * 1.4 + q.y * 1.1 + loopAngle) / (1.0 + 0.45 * fi);
  }
  return sum;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float mid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float breath = 0.5 + 0.5 * sin(loopAngle) + mid * 0.8;

  float ribLocal = fract(uv.x * uRibs) * 2.0 - 1.0;
  float nx = clamp(ribLocal, -0.98, 0.98);
  float nz = sqrt(max(1.0 - nx * nx, 0.001));
  vec2 refractOffset = vec2(nx, nx * 0.25 * sin(uv.y * 3.0 + loopAngle)) * uRefraction * (1.0 + 0.45 * bass);

  float fR = domainWarpScalar(uv + refractOffset * 1.15, loopAngle, breath);
  float fG = domainWarpScalar(uv + refractOffset, loopAngle, breath);
  float fB = domainWarpScalar(uv + refractOffset * 0.85, loopAngle, breath);

  vec3 baseLiquid = vec3(
    iridescentPalette(fR * 0.35 * uIridescence + loopAngle * 0.159).r,
    iridescentPalette(fG * 0.35 * uIridescence + loopAngle * 0.159).g,
    iridescentPalette(fB * 0.35 * uIridescence + loopAngle * 0.159).b
  );

  float isoWave = sin(fG * 6.5 - loopAngle);
  float isoDist = abs(isoWave) / max(fwidth(isoWave), 0.004);
  float isoLine = exp(-isoDist * 0.85) * (0.45 + 0.75 * mid);

  float glassSpecular = pow(nz, 6.0) * 0.22 + exp(-abs(abs(ribLocal) - 0.92) * 18.0) * 0.28;
  vec3 col = mix(baseLiquid * 0.85, baseLiquid * 1.35 + vec3(0.95, 0.88, 1.0) * isoLine, 0.65) + vec3(0.75, 0.90, 1.0) * glassSpecular;
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
