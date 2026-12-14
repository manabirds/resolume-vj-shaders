/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Wave Field",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  // Isometric transform
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso);
  
  float h = sin(id.x * 0.4 + id.y * 0.4 + t) * waveHeight;
  
  // Top face, left face, right face shading
  vec3 faceCol = vec3(0.1);
  if (f.x > f.y) faceCol = vec3(0.4); // Top face highlight
  else faceCol = vec3(0.2); // Side face
  
  // Cube neon edges
  float edge = smoothstep(0.05, 0.0, f.x) + smoothstep(0.05, 0.0, f.y) + smoothstep(0.95, 1.0, f.x);
  
  vec3 neonCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + h + hueShift * tau);
  vec3 finalCol = faceCol + edge * neonCol * glowIntensity;
  
  gl_FragColor = vec4(finalCol, 1.0);
}
