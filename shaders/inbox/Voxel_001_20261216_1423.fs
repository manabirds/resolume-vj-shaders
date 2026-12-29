/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 2.5D Isometric Voxel Cube Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 24.0, "MIN": 10.0, "MAX": 45.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.8);

  // Isometric 2.5D projection skew
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (gridScale * 0.5);
  vec2 id = floor(iso);
  vec2 f = fract(iso);

  // Seamless undulation wave per voxel
  float dFromCenter = length(id * 0.08);
  float wave = sin(dFromCenter * 3.0 - tLoop) * cos(id.x * 0.35 + tLoop * 0.5);
  wave += beat * 0.3 * sin(id.y * 0.4 + tLoop);
  float h = clamp(0.5 + 0.5 * wave * waveHeight, 0.0, 1.0);

  // Cube Face Partition (Top, Left, Right)
  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  vec3 faceShade = vec3(0.08); // Matte dark body

  if (f.x + f.y < 1.0) {
    faceShade = vec3(0.24); // Top face highlight
  } else if (f.x > f.y) {
    faceShade = vec3(0.14); // Right face
  } else {
    faceShade = vec3(0.06); // Left face
  }

  // Wireframe neon edge
  float edge = smoothstep(0.08, 0.0, edgeDist);
  vec3 edgeCol = hsv(fract(hueShift + h * 0.4 + tLoop * 0.05), 0.85, 1.0) * neonColor.rgb;

  vec3 col = faceShade + edgeCol * (edge * edgeGlow * 3.5 + 0.05 * h);

  // Soft ambient depth falloff
  col *= smoothstep(1.8, 0.3, length(uv));
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col, 1.0);
}
