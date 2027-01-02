/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vivid psychedelic domain-warped aurora waves flow rapidly across the frame with high color contrast.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 q = uv + vec2(sin(t + uv.y), cos(t - uv.x));
  
  float wave = sin(q.x * 2.0 + t) * cos(q.y * 2.0 - t);
  vec3 col = vec3(0.1, 0.8, 0.9) * wave + vec3(0.9, 0.1, 0.6) * (1.0 - wave);
  col *= uGlow;
  
  gl_FragColor = vec4(col, 1.0);
}
