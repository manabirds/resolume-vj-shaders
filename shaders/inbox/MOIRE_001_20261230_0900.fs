/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Off-center circular wave sources slide gently beneath a counter-rotating line comb, conjuring stark high-contrast moire ghost webs that race swiftly across sparse black void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float audioKick = shapeAudio(uAudioFFT) * 1.5;
  float curOffset = uOffset * (0.8 + 0.2 * sin(t));

  // Twin off-center bipolar circular gratings
  vec2 p1 = uv - vec2(curOffset, 0.0);
  vec2 p2 = uv + vec2(curOffset, 0.0);
  float r1 = length(p1);
  float r2 = length(p2);

  // High-frequency circular waves
  float wave1 = sin(r1 * uDensity - t * 2.0);
  float wave2 = sin(r2 * uDensity + t * 2.0);

  // Rotating linear comb grating
  float lineRot = t * 0.4;
  vec2 combDir = vec2(cos(lineRot), sin(lineRot));
  float comb = sin(dot(uv, combDir) * uDensity * 0.85);

  // Multiplicative interference beat
  float moire = (wave1 + wave2) * 0.5 * comb;

  // Exponential laser sharpness with anti-aliasing
  float sharp = exp(-abs(moire) * (uSharpness + audioKick * 6.0));
  sharp /= max(fwidth(moire) * 4.0, 1.0);

  // Open logo negative space in dead center
  float centerFade = smoothstep(0.18, 0.45, length(uv));
  float edgeFade = smoothstep(1.35, 0.95, length(uv));

  vec3 colLaserCyan = vec3(0.1, 0.92, 1.0);
  vec3 colLaserWhite = vec3(0.95, 0.98, 1.0);
  vec3 col = mix(colLaserCyan, colLaserWhite, sharp * 0.6) * sharp * centerFade * edgeFade;

  // Tonemap & Black floor cutoff
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
