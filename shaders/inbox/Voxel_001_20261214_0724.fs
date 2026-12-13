/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with Neon Edges",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.5);
  
  // Isometric transformation matrix
  vec2 isoUV = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * 0.5;
  isoUV *= gridDensity;
  
  vec2 cellId = floor(isoUV);
  vec2 cellUV = fract(isoUV) - 0.5;
  
  // Seamless continuous wave height
  float wave = sin(cellId.x * 0.35 + t) * cos(cellId.y * 0.35 + t * 0.8);
  float h = (wave + beat * 0.5) * waveHeight;
  
  // Hexagonal isometric cube face identification
  float a = atan(cellUV.y, cellUV.x);
  float d = length(cellUV);
  
  // 3D Directional shading: Top face (lightest), Left (medium), Right (darkest)
  vec3 faceShade = vec3(0.0);
  if (cellUV.y > 0.0 && abs(cellUV.x) < 0.45) {
    faceShade = vec3(0.45, 0.48, 0.52); // Top
  } else if (cellUV.x < 0.0) {
    faceShade = vec3(0.25, 0.28, 0.32); // Left
  } else {
    faceShade = vec3(0.12, 0.14, 0.16); // Right
  }
  
  // Hexagonal boundary neon edges
  float edge = smoothstep(0.42, 0.48, max(abs(cellUV.x) * 0.866025 + abs(cellUV.y) * 0.5, abs(cellUV.y)));
  
  // Palette & Glowing cube rims
  vec3 edgeCol = hsv(fract(hueShift + h * 0.3), 0.85, 1.0) * neonColor.rgb;
  
  vec3 col = faceShade * (0.6 + h * 0.4);
  col += edge * edgeCol * edgeGlow * 2.2;
  
  // Distance atmospheric falloff
  col *= smoothstep(1.4, 0.3, length(uv));
  col = col / (1.0 + col * 0.35);
  
  gl_FragColor = vec4(col, 1.0);
}
