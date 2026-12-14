/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 0.8, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.9, 0.05, 0.7, 1.0] }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 cLoop = vec2(cos(tLoop), sin(tLoop));

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Multi-pass Domain Warping
  vec2 p = uv * swirlDensity;
  p += vec2(sin(p.y + cLoop.x), cos(p.x + cLoop.y));
  p += vec2(cos(p.y * 1.5 - tLoop * 0.5), sin(p.x * 1.5 + tLoop * 0.5)) * 0.5;

  float v = sin(p.x + sin(p.y * 1.2 + tLoop)) * cos(p.y + cos(p.x * 1.2 - tLoop));
  v += sin(r * 6.0 - tLoop) * 0.4;
  v += (0.2 + 0.3 * audioMed) * sin(a * 5.0 + tLoop);

  // Layer 2 background: non-intrusive center, rich saturation at perimeter
  vec3 rainbow = pal(v * colorSpread + hueShift, vec3(0.5), vec3(0.5), vec3(1.0, 1.0, 0.5), vec3(0.0, 0.33, 0.67));
  vec3 bgCol = mix(secondaryColor.rgb, primaryColor.rgb, 0.5 + 0.5 * sin(v * 3.14159));
  vec3 col = mix(bgCol, rainbow, 0.65) * (0.6 + 0.4 * v);

  col *= (0.75 + glowIntensity * 0.25);
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
