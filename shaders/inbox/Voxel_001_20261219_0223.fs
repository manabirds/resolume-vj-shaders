/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
vec2 isoProject(vec2 pos) {
  return vec2((pos.x - pos.y) * 0.8660254, (pos.x + pos.y) * 0.5);
}

void main() {
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Grid coordinates
  vec2 p = uv * gridScale;
  vec2 gridId = floor(p);
  vec2 local = fract(p) - 0.5;
  
  // Wave height offset per cell
  float d = length(gridId * 0.2 + tCircle);
  float wave = sin(d * 2.0 - t) * cos(gridId.x * 0.3 + t) * waveHeight;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5;
  wave += (audioBass + beat) * 0.8;
  
  // Hexagonal 2.5D Cube Face Detection
  vec2 iso = local;
  iso.y -= wave * 0.15;
  
  float faceIndex = 0.0;
  if (iso.y > abs(iso.x) * 0.57735) {
    faceIndex = 1.0; // Top face
  } else if (iso.x > 0.0) {
    faceIndex = 2.0; // Right face
  } else {
    faceIndex = 3.0; // Left face
  }
  
  // 3D Directional Shading
  float shade = 0.15;
  if (faceIndex == 1.0) shade = 0.85;
  if (faceIndex == 2.0) shade = 0.45;
  if (faceIndex == 3.0) shade = 0.25;
  
  // Crisp neon edges
  float edgeDist = min(abs(iso.y - iso.x * 0.57735), min(abs(iso.y + iso.x * 0.57735), abs(iso.x)));
  float edge = smoothstep(0.08, 0.01, edgeDist) * edgeGlow;
  
  // Color palette interpolation
  float colorMix = sin(gridId.x * 0.2 + gridId.y * 0.2 + hueShift * 6.283) * 0.5 + 0.5;
  vec3 themeColor = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
  
  vec3 baseMatte = themeColor * shade * 0.4;
  vec3 neonEdge = mix(vec3(1.0), themeColor, 0.3) * edge * 1.5;
  
  vec3 col = baseMatte + neonEdge;
  
  // Distance vignetting
  col *= smoothstep(1.5, 0.2, length(uv));
  col = max(vec3(0.0), col);
  
  gl_FragColor = vec4(col, 1.0);
}
