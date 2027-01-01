/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy architectural techno industrial structures feature brushed-metal specular highlights and sharp neon rims.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec2 grid = abs(fract(uv * 3.0 - 0.5) - 0.5);
  float box = max(grid.x, grid.y);
  float edge = smoothstep(0.45, 0.48, box) - smoothstep(0.48, 0.5, box);
  
  float gate = abs(uv.x) - (0.3 + 0.05 * sin(t));
  float gateMask = smoothstep(0.05, 0.0, abs(gate));
  
  vec3 col = vec3(0.0);
  vec3 neon = vec3(1.0, 0.1, 0.3);
  col += neon * gateMask * (1.0 + uAudioBass * 2.0) * uGlow;
  col += vec3(0.2, 0.8, 1.0) * edge * 0.5;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
