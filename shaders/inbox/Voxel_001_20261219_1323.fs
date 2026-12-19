/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float bassKick = pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.5;

  // Isometric transform matrix
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 isoP = iso * (uv * gridScale);
  vec2 id = floor(isoP);
  vec2 f = fract(isoP) - 0.5;

  // Wave height driven by periodic loop & bass
  float distOrigin = length(id * 0.18);
  float wave = sin(distOrigin * 3.0 - loopTau) * cos(id.x * 0.3 + loopTau * 0.5);
  wave *= (waveHeight + bassKick);

  // 3-Face directional isometric shading (Top, Left, Right)
  float edgeX = abs(f.x);
  float edgeY = abs(f.y);
  float edge = smoothstep(0.44, 0.48, max(edgeX, edgeY));
  
  // Top face vs side faces pseudo-depth
  float sideMask = step(f.y, -f.x);
  vec3 faceShade = mix(vec3(0.08, 0.09, 0.11), vec3(0.02, 0.03, 0.04), sideMask);
  faceShade *= clamp(0.5 + wave * 0.35, 0.1, 1.0);

  // Neon Cube Edges
  vec3 edgeCol = mix(primaryColor.rgb, accentColor.rgb, sin(distOrigin - loopTau) * 0.5 + 0.5);
  vec3 col = faceShade + edgeCol * edge * glowIntensity * 1.6;

  // Ambient center vignette
  col *= smoothstep(1.3, 0.2, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
