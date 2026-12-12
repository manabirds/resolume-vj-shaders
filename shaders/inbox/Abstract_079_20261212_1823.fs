/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "colorDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.7, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float twistA = a + r * vortexTwist - tCircle.x * 0.8;
  vec2 p = vec2(cos(twistA), sin(twistA)) * r;

  float v1 = sin(p.x * colorDensity + tCircle.y * 2.0);
  float v2 = sin(p.y * colorDensity + tCircle.x * 2.0);
  float v3 = sin((p.x + p.y) * colorDensity * 0.7 + t);
  float plasma = (v1 + v2 + v3) / 3.0;

  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + plasma + hueShift + pulse * 0.2));
  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  col = mix(col, col * tintColor.rgb, 0.35);
  col *= (1.0 - smoothstep(0.8, 1.5, r)) * glowIntensity * (1.0 + pulse * 0.5);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
