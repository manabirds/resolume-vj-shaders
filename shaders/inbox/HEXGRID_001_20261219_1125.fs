/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Hex Grid Wave",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hexagonal energy grid overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

float sdHexagon(vec2 p, float r) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec4 h = hexCoords(uv * uScale);
  float hexD = abs(sdHexagon(h.xy, 0.5));

  float distOrigin = length(h.zw / uScale);
  float diag = dot(h.zw / uScale, vec2(0.707, 0.707));
  float wave = mix(sin(distOrigin * 6.0 - loopT * 4.0), sin(diag * 7.0 - loopT * 4.0), uWaveMode);
  wave = 0.5 + 0.5 * wave;

  float edgeGlow = (uEdgeWidth / (hexD + 0.005)) * (0.4 + 0.6 * wave);
  float cellFlash = smoothstep(0.85, 0.99, wave) * midPulse * 1.8;

  vec3 c1 = vec3(0.05, 0.85, 1.0);
  vec3 c2 = vec3(1.0, 0.1, 0.7);
  vec3 col = mix(c1, c2, sin(wave * 3.14159 + hueShift * 6.283) * 0.5 + 0.5) * edgeGlow;
  col += vec3(0.9, 0.95, 1.0) * cellFlash;

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
