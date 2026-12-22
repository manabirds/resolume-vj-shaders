/*{
  "ISFVSN": "2.0",
  "CREDIT": "VJ Shader",
  "CATEGORIES": [
    "Techno"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 1,
      "MAX": 8
    },
    {
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * scale;
  p += vec2(sin(t), cos(t)) * 0.1;
  vec2 grid = abs(fract(p) - 0.5);
  float line = min(grid.x, grid.y);
  float circuit = smoothstep(0.05, 0.02, line);
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5);
  vec3 metal = vec3(0.15, 0.18, 0.22);
  vec3 glow = vec3(1.0, 0.1, 0.3) * circuit * (1.0 + med * 2.0);
  vec3 col = metal + glow;
  col += vec3(0.02 * sin(uv.x * 20.0 + t));
  gl_FragColor = vec4(col, 1.0);
}
