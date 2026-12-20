/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Truchet Arc Circuit [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

vec3 renderGrid(vec2 uv, float scale, float t, float kick) {
  vec2 gv = fract(uv * scale) - 0.5;
  vec2 id = floor(uv * scale);
  float h = hash21(id);
  if (h < 0.5) gv.x = -gv.x;

  vec2 p1 = gv - vec2(0.5);
  vec2 p2 = gv - vec2(-0.5);
  float d1 = abs(length(p1) - 0.5);
  float d2 = abs(length(p2) - 0.5);
  float d = min(d1, d2);

  float a1 = atan(p1.y, p1.x);
  float a2 = atan(p2.y, p2.x);
  float pulse1 = sin(a1 * 3.0 - t * 4.0 + h * 6.28318);
  float pulse2 = sin(a2 * 3.0 + t * 4.0 + h * 6.28318);
  float pVal = (d == d1) ? pulse1 : pulse2;
  pVal = smoothstep(0.4, 0.98, pVal) * (1.0 + kick * 2.5);

  float fw = max(fwidth(d), 0.001);
  float line = smoothstep(uLineWidth * 0.5, 0.0, d - fw);
  float glow = exp(-d * 22.0) * (0.35 + pVal * 1.5);

  vec3 colBase = mix(vec3(0.0, 0.7, 1.0), vec3(0.2, 0.9, 0.4), sin(h * 6.28 + t) * 0.5 + 0.5);
  vec3 col = colBase * (line + glow);
  col += vec3(1.0) * pVal * smoothstep(0.04, 0.0, d) * 1.5;
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 c1 = renderGrid(uv, uScale, t, kick);
  vec3 c2 = renderGrid(uv + 0.35, uScale * 2.0, t * 1.2, kick);
  vec3 col = mix(c1, c1 + c2 * 0.8, uMultiScale);

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
