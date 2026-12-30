/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-edged diamond wireframe frames expand outward from a protected pitch-black logo void in quantized strobe steps, sparking sharp chromatic cross-flares wherever nested corners intersect.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;

  float dir = sign(uDirection) == 0.0 ? 1.0 : sign(uDirection);
  float beatBoost = shapeAudio(uAudioLow) * 1.5 + shapeAudio(uAudioMid) * 0.8;

  // Strobe stepped expansion wave
  float cycleTime = (TIME * uSpeed * 0.6 + phase * 2.0) * dir;
  float quantStep = floor(cycleTime * 4.0) / 4.0 + smoothstep(0.0, 0.2, fract(cycleTime * 4.0)) * 0.25;
  float wave = fract((l1 * uScale) - quantStep);

  // Razor sharp wireframes
  float dLine = abs(wave - 0.5) - 0.44;
  float wire = 1.0 - smoothstep(0.0, 0.035, abs(dLine));
  wire += exp(-abs(dLine) * 35.0) * 0.8;

  // Intersection corner flares
  vec2 diag = abs(uv);
  float crossAxis = min(abs(diag.x - diag.y * uAspectSkew), min(abs(uv.x), abs(uv.y)));
  float flare = exp(-crossAxis * 40.0) * exp(-abs(l1 - 0.55) * 8.0) * uFlareGain * (1.0 + beatBoost);

  // Protected center logo void
  float safeZone = smoothstep(uCenterGap - 0.04, uCenterGap + 0.06, l1);
  float outerCut = smoothstep(1.3, 0.95, l1);

  vec3 colIceWhite = vec3(0.92, 0.97, 1.0);
  vec3 colCyan = vec3(0.1, 0.85, 1.0);
  vec3 colViolet = vec3(0.9, 0.2, 0.95);

  vec3 col = wire * colCyan * (0.8 + 0.4 * sin(l1 * 12.0));
  col += flare * (colIceWhite + colViolet * 0.6) * 1.6;
  col += exp(-abs(dLine) * 12.0) * colViolet * uGlow * 0.5;
  col *= safeZone * outerCut;

  // Anti-whiteout tonemap & black floor
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
