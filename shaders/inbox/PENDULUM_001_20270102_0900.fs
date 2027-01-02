/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An array of glowing pendulum orbs swings on hairline luminous threads from top pivots, cycling through mesmerizing polyrhythmic waves and transient spiral alignments over black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioPulse = shapeAudio(uAudioMid);

  vec3 col = vec3(0.0);
  float pivotY = 0.55;
  float armLength = 0.85;

  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) break;
    float fi = float(i);
    float pivotX = (fi - (uOrbCount - 1.0) * 0.5) * 0.065;
    vec2 pivot = vec2(pivotX, pivotY);

    float freq = 2.0 + fi * uDetune;
    float angle = 0.65 * sin(t * freq);
    vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * armLength;

    float dLine = sdSegment(uv, pivot, orbPos);
    float lineGlow = 0.001 / max(dLine, 0.0005);
    float dOrb = length(uv - orbPos);
    float orbCore = smoothstep(uOrbSize, 0.0, dOrb);
    float orbGlow = (uOrbSize * 0.35) / max(dOrb, 0.001);

    float hue = fract(fi / uOrbCount + hueShift);
    vec3 orbColor = 0.5 + 0.5 * cos(6.28318 * (hue + vec3(0.0, 0.33, 0.67)));
    col += vec3(0.6, 0.8, 1.0) * lineGlow * 0.4;
    col += (orbColor * orbGlow + vec3(1.0) * orbCore) * (0.8 + 1.2 * audioPulse);
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
