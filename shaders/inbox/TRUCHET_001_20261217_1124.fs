/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

vec4 renderTruchet(vec2 uv, float scale, float tLoop, float width) {
  vec2 st = uv * scale;
  vec2 id = floor(st);
  vec2 gv = fract(st) - 0.5;
  float h = hash21(id);
  if (h > 0.5) gv.x = -gv.x;

  vec2 p1 = gv - vec2(0.5);
  vec2 p2 = gv - vec2(-0.5);
  float d1 = abs(length(p1) - 0.5);
  float d2 = abs(length(p2) - 0.5);
  float d = min(d1, d2);

  float a1 = atan(p1.y, p1.x);
  float a2 = atan(p2.y, p2.x);
  float angle = (d1 < d2) ? a1 : a2;

  float pulse = pow(0.5 + 0.5 * sin(angle * 4.0 - tLoop * 6.2831853 + h * 6.28), 8.0);
  float line = smoothstep(width, width * 0.2, d);
  float glow = exp(-d * 22.0 / max(width, 0.02));
  return vec4(line, glow, pulse, h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * uSpeed / 8.0);
  float bass = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float effWidth = uLineWidth * (1.0 + bass * 0.4);

  vec4 layer1 = renderTruchet(uv, uScale, tLoop, effWidth);
  vec4 layer2 = renderTruchet(uv + 0.35, uScale * 2.0, tLoop * 1.5, effWidth * 0.8);

  float basePattern = layer1.x + layer2.x * uMultiScale;
  float glowPattern = layer1.y * (0.8 + layer1.z * 1.5) + (layer2.y * (0.6 + layer2.z * 1.2)) * uMultiScale;
  float intensity = basePattern * 0.7 + glowPattern * 0.9 + bass * 0.5;

  vec3 col = hsv2rgb(vec3(fract(0.55 + hueShift + layer1.w * 0.15), 0.85, intensity));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
