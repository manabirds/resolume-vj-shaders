/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Field Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Fast Isometric 2.5D Hexagonal Coordinate projection
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Perfectly seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;

  // Isometric skewed grid transformation
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.y * 2.0) * gridDensity;
  vec2 cellId = floor(iso);
  vec2 cellUV = fract(iso);

  // Seamless ripple wave over cell coordinates
  float dCenter = length(cellId / gridDensity);
  float wave = sin(dCenter * 3.5 - loopAngle + phase * 6.2831853) * waveHeight;
  wave += audioBass * 0.4 * sin(cellId.x * 0.5);

  // Determine top, left, right faces of isometric cube
  vec3 faceCol = vec3(0.0);
  float edgeDist = 0.0;
  
  // Isometric rhombic partition
  if (cellUV.x > cellUV.y) {
    if (cellUV.x + cellUV.y < 1.0) {
      // Top face (Lit from top-above)
      faceCol = vec3(0.22, 0.25, 0.28) + wave * 0.15;
      edgeDist = min(cellUV.y, min(cellUV.x, 1.0 - (cellUV.x + cellUV.y)));
    } else {
      // Right face (Shadowed)
      faceCol = vec3(0.06, 0.08, 0.10);
      edgeDist = min(1.0 - cellUV.x, min(cellUV.y, (cellUV.x + cellUV.y) - 1.0));
    }
  } else {
    // Left face (Mid-tone)
    faceCol = vec3(0.12, 0.14, 0.17);
    edgeDist = min(cellUV.x, min(1.0 - cellUV.y, abs(cellUV.x - cellUV.y)));
  }

  // Glowing Neon Cube Wireframe Edges
  float edgeLine = smoothstep(0.08, 0.01, edgeDist);
  vec3 neonCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(dCenter * 2.0 + loopAngle) * 0.5 + 0.5);
  
  vec3 finalCol = faceCol + neonCol * edgeLine * edgeGlow * (0.8 + audioMed * 0.5);
  
  // Subtle vignette for clean background layer usage (Layer 2)
  finalCol *= smoothstep(1.5, 0.4, length(uv));

  // Hue shift transformation
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    finalCol = clamp(rotHue * finalCol, 0.0, 2.0);
  }

  // Full-frame background layer (alpha = 1.0)
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
