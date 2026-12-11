/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorCycle", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float swirl = a + vortexTwist * r - t;

  vec2 p = vec2(cos(swirl), sin(swirl)) * r;
  float v1 = sin(p.x * 4.0 + sin(t));
  float v2 = cos(p.y * 4.0 + cos(t));
  float v3 = sin((p.x + p.y) * 3.0 + t + audioBass * 1.2);
  float plasma = (v1 + v2 + v3) / 3.0;

  vec3 c1 = vec3(0.5, 0.5, 0.5);
  vec3 c2 = vec3(0.5, 0.5, 0.5);
  vec3 c3 = vec3(1.0, 1.0, 1.0);
  vec3 c4 = vec3(0.0 + hueShift, 0.33 + hueShift, 0.67 + hueShift);

  vec3 col = pal(plasma + r * 0.5, c1, c2, c3, c4);
  col = mix(col, colorCycle.rgb * (plasma * 0.5 + 0.5), 0.35);
  col += vec3(0.008 / (r + 0.05)) * colorCycle.rgb * (1.0 + audioBass * 0.6);
  col *= glowIntensity * saturation;

  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
