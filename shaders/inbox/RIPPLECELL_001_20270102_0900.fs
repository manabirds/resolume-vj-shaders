/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-source standing-wave interference patterns quantize into crisp anti-aliased diamond-square cells that brighten and extinguish cleanly on a pitch-black lattice.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;

  // 45-degree rotated diamond coordinates
  mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 dUV = rot45 * uv * uScale;
  vec2 gv = fract(dUV) - 0.5;
  vec2 id = floor(dUV);

  // Multi-source wave interference sum
  float standing = 0.0;
  const int SOURCES = 5;
  for (int i = 0; i < SOURCES; i++) {
    float fi = float(i);
    float srcAng = fi * 1.256637 + t * 0.5;
    vec2 src = vec2(cos(srcAng), sin(srcAng)) * (0.35 + bass * 0.15);
    float dist = length(uv - src);
    standing += cos(dist * 22.0 - t * 4.0);
  }
  standing /= float(SOURCES);
  float ampSq = standing * standing;

  // Anti-aliased diamond cell borders
  float border = max(abs(gv.x), abs(gv.y));
  float edge = smoothstep(0.48, 0.44 - med * 0.1, border);
  float collapse = mix(1.0, step(0.15, ampSq), uCellCollapse);

  vec3 cyan = vec3(0.05, 0.85, 1.0);
  vec3 magenta = vec3(1.0, 0.15, 0.7);
  vec3 cellCol = mix(cyan, magenta, clamp(ampSq * 1.5, 0.0, 1.0));
  vec3 col = cellCol * ampSq * edge * collapse * (1.2 + bass * 0.8) * uGlow;

  // Edge vignette fade to avoid abrupt boundary
  float vignette = smoothstep(0.85, 0.5, length(uv));
  col *= vignette;

  col = acesApprox(col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(luma * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
