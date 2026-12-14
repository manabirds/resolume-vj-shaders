/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  
  // Isometric projection coordinates
  vec2 iso = vec2(uv.x - uv.y * 1.73205, uv.x + uv.y * 1.73205) * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso);
  
  float h = sin(id.x * 0.5 + id.y * 0.5 + t) * waveHeight;
  h += audioBass * 0.3;
  
  float edge = smoothstep(0.05, 0.0, abs(f.x - 0.5)) + smoothstep(0.05, 0.0, abs(f.y - 0.5));
  vec3 neon = 0.5 + 0.5 * cos(h * 3.0 + hueShift * 6.28318 + vec3(0.0, 0.6, 1.0));
  
  vec3 col = vec3(0.02);
  col += neon * edge * edgeGlow * (0.5 + h * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}
