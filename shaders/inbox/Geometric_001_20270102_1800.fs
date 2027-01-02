/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "An infinite polygonal tunnel of glowing sacred geometry mandalas recedes into an eternal luminous abyss.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float z = fract(1.0 / max(r, 0.01) - t);
  
  float mandala = sin(a * 6.0 + t * 2.0) * cos(z * 6.2831853);
  float line = smoothstep(0.1, 0.0, abs(mandala));
  
  vec3 col = vec3(0.0, 0.9, 0.7) * line * z * uGlow;
  gl_FragColor = vec4(col, 1.0);
}
