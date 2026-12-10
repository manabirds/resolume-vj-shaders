/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4;

  // 2.5D Isometric Coordinate Transform
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridDensity * 0.5;
  vec2 cellId = floor(iso);
  vec2 cellF = fract(iso) - 0.5;

  // Wave height displacement based on seamless loop
  float d = length(cellId * 0.12);
  float height = sin(d * waveFrequency * 6.2831853 - loopT) * waveHeight * (1.0 + beat * 0.3);
  
  // Hexagonal isometric cube face classification
  float a = atan(cellF.y, cellF.x);
  float r = length(cellF);
  float sector = floor(mod(a + 3.14159265 / 6.0, 6.2831853) / (6.2831853 / 3.0));

  vec3 faceShade = vec3(0.0);
  if (sector == 0.0) faceShade = vec3(0.65); // Top
  else if (sector == 1.0) faceShade = vec3(0.35); // Left
  else faceShade = vec3(0.15); // Right

  vec3 col = vec3(0.015, 0.02, 0.03) * faceShade;

  // Glowing Neon Edges
  float hexBorder = abs(max(abs(cellF.x) * 0.866025 + abs(cellF.y) * 0.5, abs(cellF.y)) - 0.48);
  float edge = 0.015 / (hexBorder + 0.01);
  
  vec3 edgeCol = mix(neonColor.rgb, accentColor.rgb, sin(d + loopT) * 0.5 + 0.5);
  col += edgeCol * edge * edgeGlow * (0.8 + beat * 0.5) * exp(-length(uv) * 0.8);

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
