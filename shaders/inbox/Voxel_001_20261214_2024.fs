/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorMode", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  // Isometric projection coordinates
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * gridScale * 0.5;
  vec2 cellId = floor(iso);
  vec2 cellF = fract(iso);

  // Undulating wave height for each voxel
  float distOrigin = length(cellId / gridScale * 2.0);
  float wave = sin(distOrigin * 5.0 - loopT * 3.0 + 0.5 * audioBass) * waveHeight;

  // Determine top, left, right faces of isometric cube
  float faceTop = step(cellF.x, 1.0 - cellF.y);
  float shade = mix(0.45, 0.85, faceTop);
  if(cellF.x > cellF.y) shade *= 0.7; // Side face distinction

  // Neon cube edges
  float edgeDist = min(min(cellF.x, 1.0 - cellF.x), min(cellF.y, 1.0 - cellF.y));
  float edge = smoothstep(0.08, 0.0, edgeDist) * edgeGlow;

  // Dynamic neon palette (Cyan / Amber / Magenta)
  vec3 neon = hsv2rgb(vec3(fract(colorMode + wave * 0.2 + hueShift + distOrigin * 0.3), 0.85, 1.0));
  vec3 cubeFace = vec3(0.08, 0.1, 0.14) * shade + neon * (wave * 0.25 + 0.1);
  vec3 finalCol = cubeFace + neon * edge * (1.2 + 0.5 * audioHigh);

  // Depth fading
  finalCol *= smoothstep(1.4, 0.3, length(uv));
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
