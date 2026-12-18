/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-arc Truchet circuit pulses for Layer 3 overlay",
  "CREDIT": "Resolume Expert",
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

vec3 truchetPass(vec2 uv, float scale, float t, float kick) {
  vec2 gv = fract(uv * scale) - 0.5;
  vec2 id = floor(uv * scale);
  float n = hash21(id);
  if (n > 0.5) gv.x = -gv.x;

  vec2 p1 = gv - vec2(0.5, 0.5);
  vec2 p2 = gv - vec2(-0.5, -0.5);
  float d1 = abs(length(p1) - 0.5);
  float d2 = abs(length(p2) - 0.5);
  float d = min(d1, d2);

  vec2 pTarget = (d1 < d2) ? p1 : p2;
  float angle = atan(pTarget.y, pTarget.x);
  float pulse = sin(angle * 4.0 - t * 4.0 + n * 6.28318);
  pulse = smoothstep(0.2, 0.95, pulse) * (1.0 + kick * 2.0);

  float wire = smoothstep(uLineWidth, 0.0, d);
  vec3 baseCol = mix(vec3(0.05, 0.5, 1.0), vec3(1.0, 0.1, 0.7), n);
  return baseCol * (wire * 0.4 + wire * pulse * 2.2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec3 col = truchetPass(uv, uScale, t, kick);
  if (uMultiScale > 0.01) {
    col += truchetPass(uv + 0.35, uScale * 2.0, t * 1.5, kick) * uMultiScale * 0.6;
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
