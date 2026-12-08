/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with glowing neon edges.",
  "CREDITS": "Expert VJ Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "edgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.25 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xyz, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  // Isometric Projection transform
  mat2 iso = mat2(0.866025, 0.5, -0.866025, 0.5);
  vec2 pos = iso * st * scale;
  
  // Hexagonal/Cube grid cell index and fractional uv
  vec2 gv = fract(pos) - 0.5;
  vec2 id = floor(pos);
  
  // Dynamic height map based on trig waves + Audio/Phase sync
  float t = TIME * speed;
  float audioPulse = audioBass * 0.5 + audioVolume * 0.3;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  float wave = sin(id.x * 0.4 + id.y * 0.3 + t * 2.0) * cos(id.y * 0.4 - t * 1.5);
  wave += sin(length(id) * 0.2 - t * 3.0) * 0.5;
  wave *= waveHeight + audioPulse;
  
  // 3D Isometric cube face detection (Top, Left, Right)
  // Analytical distance to cube top edges and vertical faces
  float topMask = step(gv.y, 0.25 - abs(gv.x) * 0.57735);
  float sideMask = step(0.0, gv.x);
  
  // Directional Shading (Matte 3D Dark Faces)
  vec3 topColor = vec3(0.12, 0.14, 0.18);
  vec3 leftColor = vec3(0.04, 0.05, 0.07);
  vec3 rightColor = vec3(0.07, 0.08, 0.11);
  
  vec3 faceColor = topMask > 0.5 ? topColor : (sideMask > 0.5 ? rightColor : leftColor);
  
  // Height color mapping (Cyan -> Magenta -> Amber)
  float normHeight = clamp((wave + waveHeight) / (waveHeight * 2.0), 0.0, 1.0);
  vec3 neonBase = mix(primaryColor.rgb, secondaryColor.rgb, sin(normHeight * 3.14159 + hueShift * 6.28) * 0.5 + 0.5);
  neonBase = hsv2rgb(vec3(fract(hueShift + normHeight * 0.5), 0.85, 1.0));
  
  // Calculate sharp crisp edges
  float edgeDist = min(min(abs(gv.x), abs(gv.y)), abs(gv.x * 0.57735 + gv.y));
  float edge = smoothstep(edgeWidth, edgeWidth * 0.3, edgeDist);
  
  // Corner glow / ambient height glow
  float centerDist = length(gv);
  float glow = (1.0 - smoothstep(0.0, 0.5, centerDist)) * (0.5 + normHeight * 0.5);
  
  // Combine face shading and glowing wireframe edges
  vec3 finalColor = faceColor * (0.4 + normHeight * 0.6);
  vec3 edgeGlow = neonBase * edge * glowIntensity * (1.2 + beat * 0.4 + audioHigh * 0.6);
  
  finalColor += edgeGlow;
  finalColor += neonBase * glow * glowIntensity * 0.25 * (normHeight);
  
  // Deep vignette background fade
  float vignette = smoothstep(1.8, 0.4, length(st));
  finalColor *= vignette;
  
  gl_FragColor = vec4(finalColor, 1.0);
}