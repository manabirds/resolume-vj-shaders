/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "neonEdges", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float bass = (audioBass > 0.001) ? audioBass : (0.5 + 0.5 * cos(phase * 6.2831853));
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gridUV = iso * uv * gridScale;
  vec2 cellID = floor(gridUV);
  vec2 f = fract(gridUV) - 0.5;
  
  float wave = sin(cellID.x * 0.4 + tCirc.x * 2.0) * cos(cellID.y * 0.4 + tCirc.y * 2.0) * waveHeight;
  wave += bass * 0.5 * sin(length(cellID) * 0.5 - loopTime * 2.0);
  
  float shade = 0.5;
  if (f.y > f.x && f.y > -f.x) shade = 0.95;
  else if (f.x > f.y) shade = 0.65;
  else shade = 0.35;
  
  float edge = smoothstep(0.42, 0.48, max(abs(f.x), abs(f.y))) * neonEdges;
  vec3 neon = hsv2rgb(vec3(fract(cellID.x * 0.05 + cellID.y * 0.05 + hueShift), 0.85, 1.0)) * accentColor.rgb;
  
  vec3 baseCube = vec3(0.04, 0.05, 0.07) * (1.0 + wave * 0.3) * shade;
  vec3 col = baseCube + neon * edge * (0.8 + wave * 0.3);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
