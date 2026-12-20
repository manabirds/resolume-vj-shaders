/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

vec2 truchetArc(vec2 uv, float t, out float pulse) {
  vec2 id = floor(uv);
  vec2 gv = fract(uv) - 0.5;
  float check = hash(id);
  if (check > 0.5) gv.x = -gv.x;

  vec2 c1 = gv - vec2(0.5, 0.5);
  vec2 c2 = gv - vec2(-0.5, -0.5);
  float d1 = length(c1);
  float d2 = length(c2);
  float d = min(d1, d2);
  float arcDist = abs(d - 0.5);

  vec2 c = (d1 < d2) ? c1 : c2;
  float angle = atan(c.y, c.x);
  pulse = pow(max(sin(angle * 4.0 - t * 6.0 + check * 6.28), 0.0), 6.0);
  return vec2(arcDist, pulse);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float p1 = 0.0;
  vec2 res1 = truchetArc(uv * uScale, t, p1);
  float line1 = smoothstep(uLineWidth, 0.005, res1.x);

  float p2 = 0.0;
  vec2 res2 = truchetArc(uv * (uScale * 0.5) + vec2(0.35), t * 0.7, p2);
  float line2 = smoothstep(uLineWidth * 1.5, 0.005, res2.x);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colGold = vec3(1.0, 0.7, 0.2);

  vec3 c1 = line1 * (colCyan * 0.6 + res1.y * vec3(1.0, 1.0, 1.0) * (2.0 + kick * 2.5));
  vec3 c2 = line2 * (colGold * 0.6 + res2.y * vec3(1.0, 0.8, 0.4) * (2.0 + kick * 2.5));
  vec3 col = mix(c1, c1 + c2, uMultiScale) * glowIntensity;

  if (hueShift > 0.001) col = fract(col + hueShift);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
