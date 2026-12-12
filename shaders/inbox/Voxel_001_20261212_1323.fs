/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bassReactivity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPunch = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * bassReactivity;

  // 3D Isometric Projection onto 2D skewed lattice
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.y * 2.0);
  vec2 gv = fract(iso * gridScale) - 0.5;
  vec2 id = floor(iso * gridScale);

  // Seamless elevation wave
  float distId = length(id * 0.15);
  float elevation = sin(distId * 1.5 - tLoop) * cos(id.x * 0.25 + tLoop * 0.5) * waveHeight;
  elevation += beatPunch * 0.5 * sin(id.y * 0.3 + tLoop);

  // Hexagonal isometric cube faces classification
  float a = atan(gv.y, gv.x);
  float r = length(gv);
  float edge = smoothstep(0.48, 0.42, r);
  float wire = smoothstep(0.42, 0.46, r) - smoothstep(0.46, 0.50, r);

  // Face Shading (Top, Left, Right)
  float faceShade = 0.2;
  if (gv.y > abs(gv.x) * 0.57735) {
    faceShade = 0.65; // Top face (brightest)
  } else if (gv.x < 0.0) {
    faceShade = 0.35; // Left face (mid tone)
  } else {
    faceShade = 0.18; // Right face (darkest)
  }
  faceShade += elevation * 0.2;

  // Neon edge accent
  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + elevation * 0.2 + primaryColor.r * 0.5), 0.85, 0.95));
  vec3 faceCol = baseCol * faceShade;
  vec3 edgeCol = mix(vec3(0.1, 1.0, 0.8), vec3(1.0, 0.2, 0.6), sin(distId + tLoop) * 0.5 + 0.5);

  vec3 col = faceCol * edge + edgeCol * wire * edgeGlow * 1.5;
  col += baseCol * smoothstep(0.45, 0.0, r) * 0.12; // Internal ambient glow

  // Edge vignette for clean background blending
  float vig = 1.0 - smoothstep(0.6, 1.4, length(uv));
  col *= vig;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
