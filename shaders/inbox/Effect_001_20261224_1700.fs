/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Resolume FF_EFFECT input video filter with chromatic aberration and scanline glitch.",
  "CATEGORIES": ["Effect"],
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "aberration",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float glitch = step(0.95, fract(sin(t * 12.0) * 43758.5453)) * glitchIntensity;
  
  vec2 offset = vec2(aberration + glitch * 0.02, 0.0);
  vec4 rCol = IMG_NORM_PIXEL(inputImage, clamp(uv + offset, 0.0, 1.0));
  vec4 gCol = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0));
  vec4 bCol = IMG_NORM_PIXEL(inputImage, clamp(uv - offset, 0.0, 1.0));
  
  vec3 col = vec3(rCol.r, gCol.g, bCol.b);
  float scanline = sin(uv.y * RENDERSIZE.y * 1.5 + TIME * 10.0) * 0.15 + 0.85;
  col *= scanline;
  
  gl_FragColor = vec4(col, 1.0);
}
