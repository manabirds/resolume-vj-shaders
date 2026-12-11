/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveAmp", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatWave = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.5 + 0.5 * audioBass);

  // 2.5D Isometric Hex Coordinate Projection
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, uv.y - uv.x * 1.7320508) * gridDensity * 0.5;
  vec2 id = floor(iso);
  vec2 f = fract(iso);

  float distOrigin = length(id / gridDensity);
  float height = sin(distOrigin * 8.0 - tLoop * 2.0) * waveAmp + beatWave * 0.4;
  
  // Three isometric faces: Top, Left, Right
  float faceSelect = step(f.x, f.y);
  float dEdge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float hexEdge = min(dEdge, abs(f.x - f.y));
  
  // Directional Shading per cube face
  vec3 faceShade = mix(vec3(0.5), vec3(0.2), faceSelect);
  if (f.x + f.y > 1.0) faceShade = vec3(0.85);

  vec3 baseTone = mix(primaryColor.rgb, accentColor.rgb, clamp(height * 0.5 + 0.5, 0.0, 1.0));
  vec3 col = baseTone * faceShade * (0.3 + 0.7 * (height * 0.3 + 0.7));

  // Neon cube edges
  float edgeLine = smoothstep(0.06, 0.01, hexEdge);
  col += baseTone * edgeLine * edgeGlow * 1.4;
  
  // Ambient occlusion vignette
  col *= smoothstep(1.3, 0.3, length(uv));

  gl_FragColor = vec4(col, 1.0);
}
