/*{
  "DESCRIPTION": "TESSERACT_001 - Full-bleed rotating 4D tesseract hypercube wireframe v3 with neon depth projection (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TESSERACT", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.88, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual nested rotating square frames simulating 4D hypercube projection
  float beat = 1.0 + 0.12 * uAudioLow;
  vec2 p1 = rot2(t * 0.38) * uv;
  vec2 p2 = rot2(-t * 0.27) * uv;

  float outerR = 0.36 * beat;
  float innerR = (0.18 + 0.06 * sin(t * 1.1)) * beat;

  vec2 vO0 = vec2(-outerR, -outerR);
  vec2 vO1 = vec2( outerR, -outerR);
  vec2 vO2 = vec2( outerR,  outerR);
  vec2 vO3 = vec2(-outerR,  outerR);

  vec2 vI0 = rot2(0.45 * sin(t * 0.6)) * vec2(-innerR, -innerR);
  vec2 vI1 = rot2(0.45 * sin(t * 0.6)) * vec2( innerR, -innerR);
  vec2 vI2 = rot2(0.45 * sin(t * 0.6)) * vec2( innerR,  innerR);
  vec2 vI3 = rot2(0.45 * sin(t * 0.6)) * vec2(-innerR,  innerR);

  float dOuter = min(min(sdSeg(p1, vO0, vO1), sdSeg(p1, vO1, vO2)), min(sdSeg(p1, vO2, vO3), sdSeg(p1, vO3, vO0)));
  float dInner = min(min(sdSeg(p2, vI0, vI1), sdSeg(p2, vI1, vI2)), min(sdSeg(p2, vI2, vI3), sdSeg(p2, vI3, vI0)));
  float dLink = min(min(sdSeg(p1, vO0, vI0), sdSeg(p1, vO1, vI1)), min(sdSeg(p1, vO2, vI2), sdSeg(p1, vO3, vI3)));

  float dAll = min(min(dOuter, dInner), dLink);
  float core = exp(-dAll * 58.0);
  float halo = exp(-dAll * 11.0) * 0.42;

  // Ambient subtle 4D coordinate grid filling 16:9 edges
  float bg = exp(-abs(fract(uv.x * 8.0 + t * 0.25) - 0.5) * 32.0) * 0.14
           + exp(-abs(fract(uv.y * 8.0 - t * 0.18) - 0.5) * 32.0) * 0.14;

  vec3 col = mix(uColorA.rgb, uColorB.rgb, smoothstep(0.0, 0.45, length(uv))) * (core * 1.38 + halo + bg);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * (exp(-dOuter * 70.0) * 0.5 + exp(-length(uv) * 7.0) * 0.65) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
