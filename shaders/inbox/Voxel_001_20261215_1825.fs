/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 2.5D Isometric Voxel Cube Wave Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.3;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso);
  
  float h = sin(id.x * 0.4 + cycle) * cos(id.y * 0.4 + cycle) * waveHeight * (1.0 + beat);
  
  float dTop = max(abs(f.x - 0.5), abs(f.y - 0.5));
  float edge = smoothstep(0.42, 0.48, dTop);
  
  vec3 topCol = vec3(0.08, 0.1, 0.14) * (1.0 + h * 0.5);
  vec3 leftCol = vec3(0.04, 0.05, 0.08);
  vec3 rightCol = vec3(0.02, 0.03, 0.05);
  
  vec3 col = mix(topCol, edgeColor.rgb * edgeGlow * (1.2 + h), edge);
  float darkVig = smoothstep(1.4, 0.3, length(uv));
  col *= darkVig;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
