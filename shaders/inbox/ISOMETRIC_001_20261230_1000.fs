/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse hollow isometric wireframe cubes drift along a diagonal architectural tide, pulsing in edge thickness as an oblique wave sweeps across the pitch-black stage.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0) * sign(uDirection + 0.001);
  float kick = shapeAudio(uAudioLow);

  mat2 iso = mat2(1.0, 0.57735027, -1.0, 0.57735027);
  vec2 p = iso * uv * uScale * uCellDensity;
  p += vec2(loopT * 0.6, -loopT * 0.4);

  vec2 gv = fract(p) - 0.5;
  vec2 id = floor(p);

  float rnd = hash21(id);
  if (rnd < uFillDropout) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float d1 = abs(gv.x);
  float d2 = abs(gv.y);
  float d3 = abs(gv.x + gv.y);
  float wire = min(d1, min(d2, d3));

  float wavePhase = (uv.x + uv.y) * 1.5 - loopT * 1.2;
  float wave = smoothstep(uWaveWidth, 0.0, abs(sin(wavePhase)));
  float lineThick = 0.02 + wave * 0.04 + kick * 0.03;
  float edge = smoothstep(lineThick, lineThick * 0.2, wire);

  vec3 cyan = vec3(0.12, 0.85, 0.95);
  vec3 indigo = vec3(0.2, 0.35, 0.95);
  vec3 white = vec3(1.0);

  vec3 col = mix(indigo, cyan, wave);
  col = mix(col, white, edge * (0.6 + kick * 0.6));
  col *= (edge + exp(-wire * 28.0) * uGlow * wave);

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
