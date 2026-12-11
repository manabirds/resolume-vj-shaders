/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High contrast sacred geometry kaleidoscope mandala overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse + audioBass * 0.5;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a + t * 0.2, sector) - 0.5 * sector) + r * twist * sin(t * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float d = 1e5;
  for(int i = 1; i <= 6; i++) {
    float fi = float(i);
    float rad = fi * (0.12 + beat * 0.02);
    float poly = abs(p.x * cos(fi) + p.y * sin(fi)) - rad * 0.4;
    float circle = abs(r - rad) - 0.002;
    float star = abs(dot(p, vec2(cos(fi * 1.5), sin(fi * 1.5)))) - 0.003;
    d = min(d, min(abs(poly), min(circle, star)));
  }
  
  vec3 pal = hsv2rgb(vec3(fract(r * 0.8 - t * 0.15 + hueShift), 0.85, 1.0));
  float beam = 0.0035 / (d + 0.0025);
  vec3 col = pal * beam * lineGlow;
  
  col += hsv2rgb(vec3(fract(0.6 + hueShift), 0.9, 1.0)) * (0.002 / (abs(r - 0.03) + 0.001)) * (1.0 + beat);
  col *= smoothstep(1.1, 0.2, r);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
