/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 24.0, "MIN": 10.0, "MAX": 45.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Isometric transform matrix
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (gridScale * 0.5);
  vec2 cell = floor(iso);
  vec2 f = fract(iso);
  
  float distWave = sin(cell.x * 0.25 + loopAngle) * cos(cell.y * 0.25 + loopAngle * 0.5) * waveHeight;
  distWave += beat * 0.4 * sin(length(cell) * 0.4 - loopAngle * 2.0);
  
  // Top / Left / Right face analytical shading
  float isTop = step(f.x + f.y, 1.0);
  float isLeft = step(f.y, f.x) * (1.0 - isTop);
  
  float shade = mix(0.2, 0.45, isLeft);
  shade = mix(shade, 0.85, isTop);
  shade += distWave * 0.15;
  
  float edge = smoothstep(0.08, 0.0, min(f.x, min(f.y, min(abs(f.x - f.y), abs(1.0 - f.x - f.y)))));
  
  vec3 nColor = neonColor.rgb;
  if (hueShift > 0.001) {
    nColor = mix(nColor, nColor.brg, hueShift);
  }
  
  vec3 col = vec3(shade * 0.35);
  col += edge * nColor * edgeGlow * (0.8 + beat * 0.8);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
