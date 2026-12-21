/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Topographic elevation contour lines overlay [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop)) * 0.6;

  vec2 p = uv;
  p.y = p.y / (1.0 - p.y * uTilt);
  p *= uScale;

  float h = sin(p.x + tCircle.x) * cos(p.y + tCircle.y) * 0.5 + 0.5;
  h += (sin(p.x * 2.2 - tCircle.y) * cos(p.y * 2.2 + tCircle.x) * 0.5 + 0.5) * 0.5;
  h += (sin(p.x * 4.4 + tCircle.x * 1.5) * 0.5 + 0.5) * 0.25;
  h /= 1.75;

  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float scaledH = h * uLevels;
  float lineDist = abs(fract(scaledH) - 0.5) / max(fwidth(scaledH), 0.0001);
  float line = 1.0 - smoothstep(0.0, 1.4, lineDist);

  vec3 cyanTone = vec3(0.05, 0.85, 1.0);
  vec3 goldTone = vec3(1.0, 0.78, 0.18);
  vec3 lineCol = mix(cyanTone, goldTone, smoothstep(0.3, 0.8, h));
  lineCol *= (1.2 + midPulse * 2.2);

  vec3 col = lineCol * line;
  col = rgbHue(col, hueShift);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
