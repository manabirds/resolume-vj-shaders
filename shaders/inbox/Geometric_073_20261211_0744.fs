/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Kaleidoscopic Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "themeColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.25;

  float sector = 6.2831853 / symmetry;
  a = mod(a + tLoop * 0.15, sector) - 0.5 * sector;
  a = abs(a);

  vec2 p = vec2(cos(a), sin(a)) * r;

  float z = 1.0 / (r + 0.1) * zoom - (mod(TIME * speed * 2.0, 8.0) / 8.0 * 8.0);
  float zFrac = fract(z * 0.2 + pulse);

  float lines = abs(sin(z * 3.14159265 + sin(p.y * ringDensity)));
  float polyLine = abs(p.y - 0.15 * cos(p.x * 12.0 + tLoop));

  float glow1 = glowWidth / (lines + 0.002);
  float glow2 = glowWidth / (polyLine + 0.003);
  float core = smoothstep(0.12, 0.0, r);

  vec3 base = themeColor.rgb * (glow1 * 0.7 + glow2 * 0.9);
  float h = fract(hueShift + zFrac + r * 0.5);
  vec3 specCol = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));

  vec3 finalCol = mix(base, specCol, 0.45) * smoothstep(0.02, 0.15, r);
  finalCol += vec3(0.9, 0.95, 1.0) * core * (0.8 + pulse);
  finalCol = clamp(finalCol, 0.0, 1.5);

  gl_FragColor = vec4(finalCol, 1.0);
}
