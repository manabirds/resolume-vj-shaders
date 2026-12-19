/*{
  "DESCRIPTION": "[Layer4 / Composite Fusion] Dual-layer composite shader fusing Aurora FBM fluid backdrop with Pulsar shockwave & Kinetic geometric laser lattice.",
  "CREDIT": "VJ Local Generator (COMPOSITE)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "COMPOSITE", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uMixOverlay", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 cosPal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67)));
}

vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  // Layer A: Domain-warped fluid plasma nebula
  vec2 p = uv * 2.4;
  for (int i = 0; i < 3; i++) {
    float fi = float(i) + 1.0;
    p += vec2(sin(p.y * fi + t * 0.7), cos(p.x * fi - t * 0.6)) * (0.38 / fi);
  }
  float plasma = 0.5 + 0.5 * sin(length(p) * 3.0 - t * 1.4);
  vec3 layerA = cosPal(plasma * 0.6 + uHueShift) * (0.28 + 0.55 * pow(plasma, 2.0));

  // Layer B: Kaleidoscopic geometric laser + pulsar shockwave
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float seg = 2.0 * PI / max(3.0, floor(uSymmetry + 0.5));
  float aFold = abs(mod(ang + t * 0.25, seg) - seg * 0.5);
  vec2 kp = vec2(cos(aFold), sin(aFold)) * r;

  float grid = exp(-abs(sin(kp.x * 16.0 - t * 3.0)) * 24.0) + exp(-abs(kp.y) * 45.0);
  float shock = pow(max(0.0, sin(r * 16.0 - t * 4.0)), 8.0) * (1.0 + bass * 2.0);
  float core = (0.02 + bass * 0.03) / (r * r + 0.008);
  vec3 layerB = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.15, 0.75), 0.5 + 0.5 * sin(r * 4.0 - t)) * (grid * 0.45 + shock * 1.4) + vec3(1.0) * (core * 0.35 + high * 0.4 * grid);

  vec3 col = acesFilm(layerA + layerB * uMixOverlay);
  gl_FragColor = vec4(col, 1.0);
}
