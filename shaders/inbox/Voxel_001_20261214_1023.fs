/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cubeBaseColor", "TYPE": "color", "DEFAULT": [0.08, 0.12, 0.18, 1.0] },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Isometric projection matrix (30 deg projection)
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * 0.5 * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  // Undulating height wave
  float wave = sin(id.x * 0.35 + loopRad) * cos(id.y * 0.35 + loopRad) * waveHeight;
  wave += beatPulse * 0.15;

  // Hexagonal isometric cube boundary
  float dHex = max(abs(f.x), abs(f.y)) + max(0.0, (abs(f.x) + abs(f.y)) * 0.5 - 0.45);
  float edge = smoothstep(0.48, 0.44, dHex) - smoothstep(0.44, 0.39, dHex);

  // 3-tone facet lighting (Top, Left, Right)
  float shade = 0.5;
  if (f.y > abs(f.x) * 0.5) {
    shade = 1.0; // Top face
  } else if (f.x < 0.0) {
    shade = 0.75; // Left face
  } else {
    shade = 0.45; // Right face
  }

  vec3 col = cubeBaseColor.rgb * shade * (1.0 + wave);
  col += edgeColor.rgb * edge * glowIntensity * (1.2 + beatPulse * 0.6);

  col = applyHue(col, hueShift);
  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
