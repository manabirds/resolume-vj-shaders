/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  vec4 h = hexCoords(uv * uScale);
  vec2 gv = h.xy;
  vec2 id = h.zw;

  float d = hexDist(gv);
  float border = smoothstep(0.5, 0.5 - uEdgeWidth, d);
  float edge = smoothstep(0.5 - uEdgeWidth, 0.49, d) * border;

  float radWave = sin(length(id * 0.3) * 6.0 - t * 2.0);
  float diagWave = sin((id.x + id.y) * 0.8 - t * 2.0);
  float wave = mix(radWave, diagWave, uWaveMode);
  float waveBright = smoothstep(0.3, 1.0, wave);

  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  float cellFlash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
  cellFlash = step(0.85, cellFlash) * audio * 1.8;

  vec3 colCyan = vec3(0.0, 0.95, 1.0);
  vec3 colMag = vec3(1.0, 0.15, 0.8);
  vec3 colBase = mix(colCyan, colMag, 0.5 + 0.5 * sin(t + id.x * 0.2 + hueShift * 6.28318));

  vec3 col = colBase * (edge * (1.2 + waveBright * 2.5 + cellFlash * 2.0));
  col += vec3(0.9, 0.95, 1.0) * edge * waveBright * 1.2;

  float luma = max(col.r, max(col.g, col.b));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.08, luma));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
