/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Conformal Mobius inversions continuously reshape glowing Apollonian tangent-circle chains, drifting smoothly across a sparse pitch-black backdrop.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioKick = shapeAudio(uAudioLow);

  vec2 p = uv * uScale;
  p += vec2(sin(t), cos(t)) * 0.15;

  float s = 1.0;
  float fold = 0.5 + uFoldOffset * 0.4;
  for (int i = 0; i < 7; i++) {
    p = abs(p - fold) - fold;
    float r2 = max(dot(p, p), 0.0001);
    float inv = (0.95 + audioKick * 0.25) / r2;
    p *= inv;
    s *= inv;
  }

  float ringDist = abs(length(p) - 1.2) / s;
  float glow = uGlow / max(ringDist, 0.0008);
  float innerRing = abs(length(p) - 0.45) / s;
  glow += (uGlow * 0.5) / max(innerRing, 0.0008);

  float hue = fract(length(p) * 0.1 + hueShift + t * 0.1);
  vec3 ringCol = 0.5 + 0.5 * cos(6.28318 * (hue + vec3(0.0, 0.33, 0.67)));
  vec3 col = ringCol * glow * (1.0 + audioKick * 1.5);

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
