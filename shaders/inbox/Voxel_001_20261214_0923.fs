/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Isometric 2.5D hexagonal transform matrix
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.y * 2.0) * gridScale;
  vec2 gId = floor(iso);
  vec2 gF = fract(iso) - 0.5;
  
  // Undulating elevation per cell
  float dCenter = length(gId / gridScale);
  float h = sin(dCenter * 4.0 - t * 2.0) * waveHeight + beat * 0.4;
  
  // Hex/Cube facet segmentation
  float a = atan(gF.y, gF.x);
  float seg = floor((a + 3.14159265) / 2.0943951);
  
  // 3D Directional facet shading (Top, Left, Right)
  float shade = 0.9;
  if (seg == 0.0) shade = 0.45;      // Left face
  else if (seg == 1.0) shade = 0.25; // Right face
  else shade = 0.85;                 // Top face
  
  // Distance to cube facet edges
  float edge = smoothstep(0.02, 0.08, abs(abs(gF.x) * 0.866025 + abs(gF.y) * 0.5 - 0.45));
  float neonEdge = (1.0 - edge) * edgeGlow;
  
  // Face color modulation
  vec3 faceCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(dCenter * 3.0 + t) * 0.5 + 0.5);
  faceCol = hsv2rgb(fract(vec3(hueShift + dCenter * 0.2, 0.85, shade)));
  
  vec3 col = faceCol * shade + neonEdge * (secondaryColor.rgb + vec3(0.2, 0.4, 0.5));
  col *= clamp(1.3 - dCenter * 0.6, 0.1, 1.0);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
