/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "An undulating architectural wave of rising and falling 3D isometric cubes features sharp directional shading.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 grid = fract(uv) - 0.5;
  vec2 id = floor(uv);
  
  float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * uHeight;
  float box = max(abs(grid.x), abs(grid.y));
  float cube = smoothstep(0.45, 0.42, box + h);
  
  vec3 col = vec3(0.0, 0.6, 0.9) * cube * uGlow;
  col += vec3(0.9, 0.2, 0.8) * smoothstep(0.42, 0.4, box + h) * 0.5;
  
  gl_FragColor = vec4(col, 1.0);
}
