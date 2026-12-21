/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing hexagonal energy wave overlay [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float midFlash = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec4 h = hexCoords(uv * uScale);
  float d = hexDist(h.xy);
  float edge = smoothstep(uEdgeWidth, 0.0, abs(d - 0.46));
  
  float radWave = sin(length(h.zw) * 0.4 - t * 3.0);
  float diagWave = sin((h.z + h.w) * 0.3 - t * 2.5);
  float wave = mix(radWave, diagWave, uWaveMode) * 0.5 + 0.5;
  
  vec3 baseCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), wave);
  vec3 col = baseCol * edge * (1.2 + wave * 1.5 + midFlash * 2.5);
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
