/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kaleidoscopic 6-fold sector-folded hexagonal grid with propagating cyan/magenta energy waves and dark center safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float hexDist(vec2 p) {
  vec2 ap = abs(p);
  return max(dot(ap, normalize(vec2(1.0, 1.7320508))), ap.x);
}

float cellHash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float midAudio = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
  float loop8 = TIME * (TAU / 8.0);
  float phase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float sector = TAU / 6.0;
  float kTheta = abs(mod(theta + 0.5 * sector, sector) - 0.5 * sector);
  vec2 kUv = vec2(cos(kTheta), sin(kTheta)) * r;

  vec2 p = kUv * uScale;
  vec2 rHex = vec2(1.0, 1.7320508);
  vec2 h = rHex * 0.5;
  vec2 a = mod(p, rHex) - h;
  vec2 b = mod(p - h, rHex) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = p - gv;

  float dEdge = 0.5 - hexDist(gv);
  float borderMask = 1.0 - smoothstep(uEdgeWidth * 0.35, uEdgeWidth * 1.45, dEdge);
  float glowHalo = exp(-dEdge * (14.0 / max(uEdgeWidth * 20.0, 0.4)));

  float radialWave = sin(length(id) * 1.15 - phase * 2.0);
  float diagWave = sin((id.x + id.y) * 0.85 - phase * 2.0);
  float wave = mix(radialWave, diagWave, uWaveMode);
  float wavePulse = pow(0.5 + 0.5 * wave, 3.0);

  float idRnd = cellHash(id);
  float cellFlash = pow(0.5 + 0.5 * sin(phase * 2.0 + idRnd * TAU), 4.0) * midAudio;

  vec3 cCyan = vec3(0.08, 0.92, 1.00);
  vec3 cIce = vec3(0.45, 0.78, 1.00);
  vec3 cMagenta = vec3(1.00, 0.22, 0.75);

  vec3 borderCol = mix(cCyan, cMagenta, clamp(wavePulse * 0.75 + idRnd * 0.25, 0.0, 1.0));
  borderCol = mix(borderCol, cIce, 0.35 * (1.0 - wavePulse));

  vec3 col = borderCol * (borderMask * 0.9 + glowHalo * 0.45) * (0.35 + wavePulse * 1.25 + midAudio * 0.9);
  col += mix(cIce, cMagenta, idRnd) * cellFlash * (1.0 - borderMask) * 0.65;

  float safeGap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(safeGap - 0.03, safeGap + 0.065, r);
  col *= centerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
