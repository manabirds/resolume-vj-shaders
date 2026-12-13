/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "structureScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * structureScale;
  vec2 grid = abs(fract(p) - 0.5);
  float lineDist = min(grid.x, grid.y);
  
  float gate = smoothstep(0.4, 0.45, max(abs(uv.x), abs(uv.y)));
  float frame = smoothstep(0.02, 0.05, lineDist);
  
  vec3 col = vec3(0.0);
  vec3 gunmetal = vec3(0.2, 0.22, 0.25) * (1.0 - frame);
  vec3 neonRed = vec3(1.0, 0.1, 0.2) * (1.0 - gate) * (1.0 + audioBass * 1.5);
  
  col += gunmetal;
  col += neonRed * glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
