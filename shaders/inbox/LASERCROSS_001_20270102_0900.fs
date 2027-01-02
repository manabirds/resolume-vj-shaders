/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin laser beams fired from symmetric corner and side apertures sweep rhythmically across pitch-black space, sparking brilliant additive hotspots wherever rays intersect.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.0025, "MIN": 0.0008, "MAX": 0.008 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.3, "MAX": 0.95 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 pSym = vec2(abs(uv.x), uv.y);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.2 + 0.15 * sin(TIME * 3.0)), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  const int NUM_BEAMS = 6;

  for (int i = 0; i < NUM_BEAMS; i++) {
    float fi = float(i);
    vec2 emitter = vec2(uEmitterSpread, -0.45 + fi * 0.18);
    float angle = 3.14159265 * 0.85 + sin(tLoop + fi * 0.65) * uSweepAmp;
    vec2 target = emitter + vec2(cos(angle), sin(angle)) * 2.0;

    float d = sdSegment(pSym, emitter, target);
    float fw = max(fwidth(d), 1e-4);
    float core = exp(-pow(d / (uBeamWidth + fw), 1.6) * 1.5);
    float glow = exp(-d * 32.0) * uGlow * (0.8 + 0.6 * kick);

    vec3 beamCol = mix(vec3(0.05, 0.75, 1.0), vec3(0.9, 0.1, 0.7), fi / 5.0);
    col += beamCol * (core * 1.4 + glow);
  }

  // Additive white highlights at dense intersections
  float intensity = max(col.r, max(col.g, col.b));
  if (intensity > 1.2) {
    col += vec3(0.8, 0.9, 1.0) * (intensity - 1.2) * 1.5;
  }

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
