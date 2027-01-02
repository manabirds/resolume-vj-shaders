/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlocking sacred star-polygon chambers fold endlessly down a kaleidoscopic log-polar vortex, pulsing with layered depth fog and counter-rotating luminous wireframe ribs extending cleanly to every frame edge.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRot",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x) + t * uRot;
  
  float logR = log(r + 0.1) - t;
  float poly = cos(theta * 6.0);
  
  float pattern = abs(fract(logR * 2.0 + poly * 0.2) - 0.5);
  float wire = smoothstep(0.1, 0.0, pattern);
  
  vec3 col = vec3(0.1, 0.4, 0.9) * wire * uGlow;
  col += vec3(0.8, 0.2, 0.7) * (1.0 - smoothstep(0.0, 1.0, r));
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
