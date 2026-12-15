/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(loopAngle), sin(loopAngle));
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.7 + 0.5 * audioBass);

  // Isometric coordinate transform (30-degree shear)
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridDensity;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);

  // Cube height wave modulation
  float wave = sin(cell.x * 0.35 + tCircle.x * 3.0) * cos(cell.y * 0.35 + tCircle.y * 3.0) * waveHeight;
  wave += beatPulse * 0.15;

  // Determine top, left, right faces
  float faceShade = 0.25;
  vec3 faceNorm = vec3(0.0, 0.0, 1.0);
  if (f.x > f.y) {
    faceShade = 0.55;
    faceNorm = vec3(-0.7, 0.0, 0.7);
  } else {
    faceShade = 0.35;
    faceNorm = vec3(0.0, -0.7, 0.7);
  }

  // Neon Cube Wireframe Edges
  float dEdge1 = abs(f.x - f.y);
  float dEdge2 = min(f.x, 1.0 - f.x);
  float dEdge3 = min(f.y, 1.0 - f.y);
  float edgeMin = min(dEdge1, min(dEdge2, dEdge3));
  float wireGlow = edgeGlow / (edgeMin + 0.015);

  // Shading and lighting
  vec3 baseMat = vec3(faceShade * (0.4 + wave * 0.3));
  vec3 neonCol = hsv2rgb(vec3(fract(cell.x * 0.05 + cell.y * 0.05 + hueShift + wave * 0.4), 0.85, 1.0));

  vec3 col = baseMat * 0.3 + neonCol * pow(wireGlow, 1.3) * glowIntensity;
  col = col / (1.0 + col * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
