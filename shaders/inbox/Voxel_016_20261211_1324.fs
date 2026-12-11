/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonHue", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "topShadeBoost", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// 2.5D Analytical Isometric Cube Projection
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float audioBounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass * 0.4;

  // Isometric shearing matrix
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gridUV = iso * uv * gridScale;

  vec2 cellId = floor(gridUV);
  vec2 f = fract(gridUV);

  // Distance-based wave elevation
  float distOrigin = length(cellId / gridScale);
  float elevation = sin(distOrigin * 3.5 - tCycle) * cos(cellId.x * 0.3 + tCycle * 0.5);
  elevation += audioBounce * sin(distOrigin * 5.0);
  float heightOff = elevation * waveHeight;

  // Determine top, left, right faces analytically within rhombus
  vec2 pInCell = f - 0.5;
  float sideL = step(pInCell.x + pInCell.y * 1.732, 0.0);
  float sideR = step(-pInCell.x + pInCell.y * 1.732, 0.0);
  float isTop = (1.0 - sideL) * (1.0 - sideR);

  // Facet 3D directional shading
  float shade = mix(0.18, 0.35, sideL);
  shade = mix(shade, 0.55, sideR);
  shade = mix(shade, 0.85 + topShadeBoost * 0.3, isTop);

  // Crisp neon edges
  float edge = 1.0 - smoothstep(0.0, 0.09, min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y)));
  
  vec3 neonCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + neonHue * 6.283 + elevation * 1.2);
  vec3 faceColor = vec3(shade * 0.25) + neonCol * (isTop * 0.15);
  vec3 finalColor = faceColor + neonCol * edge * edgeGlow;

  // Subtle center vignette for background role
  finalColor *= smoothstep(1.8, 0.2, length(uv));

  gl_FragColor = vec4(finalColor, 1.0);
}
