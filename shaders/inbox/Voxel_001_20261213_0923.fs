/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "voxelScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "topColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "sideColor", "TYPE": "color", "DEFAULT": [0.85, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  // Isometric coordinate transform
  vec2 p = uv * voxelScale;
  vec2 iso = vec2(p.x * 0.866025 - p.y * 0.5, p.y);
  
  // Hexagonal grid tiling for analytical 3D cubes
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  vec2 cell = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? h.xy : h.zw;
  vec2 cellID = p - cell;
  
  // Seamless wave motion on height
  float distOrigin = length(cellID * 0.15);
  float wave = sin(distOrigin * 3.0 - t) * waveHeight;
  wave += cos(cellID.x * 0.3 + t) * 0.4 + sin(cellID.y * 0.3 - t) * 0.4;
  
  // 3-Face Cube Partition: Top (flat diamond), Left side, Right side
  float a = atan(cell.y, cell.x);
  float r = length(cell);
  
  vec3 faceLighting = vec3(0.0);
  vec3 faceCol = vec3(0.05);
  
  if (cell.y > abs(cell.x) * 0.57735) {
    // Top Face (direct skylight)
    faceLighting = vec3(0.9, 0.95, 1.0);
    faceCol = mix(topColor.rgb, vec3(0.9), 0.25);
  } else if (cell.x < 0.0) {
    // Left Face (shadow/ambient)
    faceLighting = vec3(0.45, 0.48, 0.55);
    faceCol = sideColor.rgb * 0.6;
  } else {
    // Right Face (fill/accent)
    faceLighting = vec3(0.7, 0.72, 0.8);
    faceCol = sideColor.rgb * 0.9;
  }
  
  // Cube Neon Edges
  float edge1 = abs(cell.y - abs(cell.x) * 0.57735);
  float edge2 = abs(cell.x);
  float edgeD = min(edge1, (cell.y < 0.0) ? edge2 : 1.0);
  float edgeLine = smoothstep(0.06, 0.01, edgeD);
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  vec3 col = faceCol * faceLighting * (0.8 + wave * 0.25);
  col += topColor.rgb * edgeLine * edgeGlow * (1.0 + beat * 0.8);
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
