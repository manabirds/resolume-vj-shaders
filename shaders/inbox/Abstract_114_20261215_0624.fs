/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv) * zoom;
  float a = atan(uv.y, uv.x) + vortexTwist * r + tCircle.x * 0.5;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p += vec2(sin(fi * p.y + tCircle.x), cos(fi * p.x + tCircle.y)) * 0.3;
  }
  
  float v = sin(p.x + p.y + (1.0 + audioBass * 0.3));
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (v + hueShift + vec3(0.0, 0.33, 0.67) * colorSaturation));
  col += pow(abs(v), 4.0) * 0.4;
  
  gl_FragColor = vec4(col, 1.0);
}
