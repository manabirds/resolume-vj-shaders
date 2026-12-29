/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Heavy industrial techno brutalist monoliths and metallic sliding blast gates.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  vec2 grid = abs(fract(uv * 4.0 + vec2(sin(t), cos(t)) * 0.1) - 0.5);
  float line = min(grid.x, grid.y);
  float structuralEdge = smoothstep(0.05, 0.0, line);

  vec3 gunmetal = vec3(0.12, 0.14, 0.16);
  vec3 laserRed = vec3(1.0, 0.1, 0.2);

  vec3 col = gunmetal * (1.5 - length(uv));
  col += laserRed * structuralEdge * accentGlow * (0.5 + 0.5 * audioBass);

  float vignette = smoothstep(1.2, 0.2, length(uv));
  col *= vignette;
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col, 1.0);
}
