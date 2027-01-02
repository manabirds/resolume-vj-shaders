/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric bundles of volumetric laser rays erupt upward from bottom-edge stage projectors, fanning wide and pinching into tight luminous needles against pitch black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioFlash = shapeAudio(uAudioHigh);

  vec2 p = uv;
  p.x = abs(p.x);

  vec3 col = vec3(0.0);
  float bottomY = -0.55;

  for (int i = 0; i < 4; i++) {
    if (float(i) * 2.0 >= uEmitterCount) break;
    float emitterX = 0.12 + float(i) * 0.22;
    vec2 emitPos = vec2(emitterX, bottomY);
    vec2 ray = p - emitPos;
    float r = length(ray);
    if (ray.y > 0.01) {
      float angle = atan(ray.x, ray.y);
      float swing = sin(t * 2.0 + float(i) * 1.5) * 0.35 * uFanSpread;
      float fan = sin((angle + swing) * uBeamDensity);
      float beam = pow(abs(fan), 48.0);
      float atten = 1.0 / (r * 1.8 + 0.15);
      float hue = fract(0.5 + float(i) * 0.12 + hueShift);
      vec3 beamCol = 0.5 + 0.5 * cos(6.28318 * (hue + vec3(0.0, 0.33, 0.67)));
      col += beamCol * beam * atten * (0.8 + 1.2 * audioFlash);
      col += vec3(0.9, 1.0, 1.0) * exp(-r * 12.0) * (0.6 + audioFlash);
    }
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
