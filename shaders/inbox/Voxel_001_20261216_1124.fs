/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "neonEdgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // 2.5D Analytical Isometric Hexagonal Grid Transformation
  vec2 isoUv = uv * 14.0 * gridDensity;
  const mat2 isoMat = mat2(1.7320508, 0.0, 1.0, 2.0);
  const mat2 invIso = mat2(0.5773502, 0.0, -0.288675, 0.5);
  
  vec2 hexCoord = invIso * isoUv;
  vec2 cellId = floor(hexCoord);
  vec2 local = fract(hexCoord) - 0.5;
  
  // Undulating Isometric Voxel Elevation Wave
  float distWave = length(cellId * 0.15);
  float wave = sin(distWave * 3.0 - tLoop * 2.0) * waveHeight;
  float elev = wave + beatPulse * 0.6;
  
  // Hex-Cube 3-Way Face Division: Top (0), Left (1), Right (2)
  float a = atan(local.y, local.x);
  float faceId = 0.0;
  float faceShade = 0.85; // Top face
  if (a > -2.094395 && a < -0.523598) {
    faceId = 1.0;
    faceShade = 0.45; // Left face
  } else if (a >= -0.523598 && a < 1.047197) {
    faceId = 2.0;
    faceShade = 0.65; // Right face
  }
  
  // Matte Architectural Face Shading
  vec3 baseMatte = vec3(0.08, 0.10, 0.13) * faceShade;
  
  // Glowing Neon Isometric Cube Edges
  float dEdge = min(abs(local.x), min(abs(local.y), abs(local.x - local.y)));
  float edgeBeam = exp(-dEdge * 28.0) * neonEdgeGlow;
  
  vec3 edgeCol = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(elev * 2.0 + hueShift * 6.2831853));
  
  vec3 col = baseMatte + edgeCol * edgeBeam * (0.7 + 0.6 * beatPulse);
  
  // Atmospheric Distance Vignette
  col *= smoothstep(1.3, 0.2, length(uv));
  
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
