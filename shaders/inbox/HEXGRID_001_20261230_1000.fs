/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A tilted honeycomb lattice emerges sporadically out of deep blackness only where colliding soliton wave packets ignite razor-thin hexagonal cell borders.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midKick = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  float angle = 0.28;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  vec2 p = rot * uv * uScale;
  vec4 hc = hexCoords(p);
  float d = 0.5 - hexDist(hc.xy);
  float edge = smoothstep(uEdgeWidth, 0.0, abs(d));
  float radWave = sin(length(hc.zw * 0.4) * 3.5 - t * 4.0);
  float diagWave = cos((hc.z + hc.w) * 0.6 + t * 3.0);
  float soliton = mix(radWave, diagWave, uWaveMode);
  float surge = pow(clamp(soliton * 0.5 + 0.5, 0.0, 1.0), 5.0);
  float cellFlash = sin(dot(hc.zw, vec2(12.7, 31.4)) + t * 2.0) * 0.5 + 0.5;
  cellFlash = pow(cellFlash, 12.0) * midKick * 3.0;
  vec3 cCyan = vec3(0.0, 0.85, 1.0);
  vec3 cIce = vec3(0.7, 0.95, 1.0);
  vec3 cMag = vec3(0.9, 0.15, 0.7);
  vec3 col = mix(cCyan, cMag, sin(t + length(hc.zw) * 0.2) * 0.5 + 0.5);
  col = mix(col, cIce, cellFlash);
  col *= edge * (surge * 2.0 + cellFlash + 0.08);
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
