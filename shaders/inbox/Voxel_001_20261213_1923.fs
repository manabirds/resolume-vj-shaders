/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "voxelScale", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = fract(TIME * speed / 8.0);
  float tLoop = loopProg * 6.2831853;
  float bPulse = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5) * waveHeight;

  // Isometric 2.5D Hexagonal Transform
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.y * 2.0) * (voxelScale * 0.25);
  vec2 gridId = floor(iso);
  vec2 f = fract(iso);

  // Seamless cyclic wave height
  float distGrid = length(gridId * 0.12);
  float wave = sin(distGrid - tLoop) * cos(gridId.x * 0.2 + tLoop * 0.5) * waveHeight + bPulse;

  // Iso cube face determination
  float faceTop = step(f.x + f.y, 1.0);
  float faceLeft = step(f.x, f.y) * (1.0 - faceTop);
  float faceRight = (1.0 - step(f.x, f.y)) * (1.0 - faceTop);

  // 3D Directional shading
  vec3 faceShade = vec3(0.03);
  if (faceTop > 0.5) faceShade = vec3(0.22, 0.24, 0.28) * (1.0 + wave * 0.4);
  else if (faceLeft > 0.5) faceShade = vec3(0.10, 0.11, 0.14);
  else faceShade = vec3(0.05, 0.06, 0.08);

  // Crisp neon edges
  float edge = smoothstep(0.06, 0.01, abs(f.x - f.y))
             + smoothstep(0.06, 0.01, abs(f.x + f.y - 1.0))
             + smoothstep(0.06, 0.01, f.x) + smoothstep(0.06, 0.01, f.y);
  edge = clamp(edge, 0.0, 1.0) * edgeGlow;

  vec3 edgeCol = hsv2rgb(vec3(fract(hueShift + wave * 0.3 + distGrid * 0.08), 0.85, 1.0));
  edgeCol = mix(neonColor.rgb, edgeCol, 0.65);

  // Dim the center slightly for logo readability (Role: Background)
  float vignette = smoothstep(0.1, 0.85, length(uv));
  vec3 col = faceShade + edgeCol * edge * (0.4 + 0.6 * vignette);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
