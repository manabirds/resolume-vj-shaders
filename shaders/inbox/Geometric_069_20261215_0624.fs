/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.2;
  float sym = 6.2831853 / floor(symmetry);
  a = abs(mod(a, sym) - sym * 0.5);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  float ring = sin(r * ringScale - t + audioBass * 0.5);
  float line = abs(sin(p.x * 20.0) * cos(p.y * 20.0));
  
  float shape = smoothstep(0.02, 0.0, abs(ring * line) - 0.05);
  vec3 baseCol = 0.5 + 0.5 * cos(t + hueShift * 6.2831 + vec3(0.0, 2.0, 4.0));
  
  vec3 col = baseCol * shape * (0.05 / (abs(ring) + 0.01)) * glow;
  gl_FragColor = vec4(col, 1.0);
}
