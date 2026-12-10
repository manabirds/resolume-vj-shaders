/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with hexagonal wave displacement and neon edges",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor1", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColor2", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.8, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec4 hexCoords(vec2 uv) {
  const vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(uv, uv - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(uv - hC.xy * s, uv - (hC.zw + 0.5) * s);
  return dot(h.xy, h.xy) < dot(h.zw, h.zw) ? vec4(h.xy, hC.xy) : vec4(h.zw, hC.zw + 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.4 * audioBass);
  
  vec2 p = uv * cubeScale;
  vec4 h = hexCoords(p);
  
  float distOrigin = length(h.zw);
  float hWave = sin(distOrigin * 0.4 - t * 2.0) * waveHeight * (1.0 + beat);
  
  float a = atan(h.y, h.x);
  float sector = floor(mod(a / 1.04719755 + 3.0, 6.0));
  
  float shade = 0.4;
  if (sector == 0.0 || sector == 5.0) shade = 0.95;
  else if (sector == 1.0 || sector == 2.0) shade = 0.65;
  else shade = 0.35;
  
  float r = length(h.xy);
  float edge = smoothstep(0.48, 0.5, r);
  
  vec3 cubeBase = vec3(0.05, 0.06, 0.09) * (shade * 1.5);
  vec3 neon = mix(neonColor1.rgb, neonColor2.rgb, 0.5 + 0.5 * sin(distOrigin * 0.3 - t + hWave));
  
  vec3 col = cubeBase + neon * edge * edgeGlow;
  float centerFade = smoothstep(1.5, 0.2, length(uv));
  col += neon * (0.02 / (abs(0.5 - r) + 0.02)) * edgeGlow * centerFade * 0.5;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
