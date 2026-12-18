/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float progress = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  float r = length(uv) * uZoom;
  float a = atan(uv.y, uv.x);
  
  float sector = 6.2831853 / uSymmetry;
  a = mod(a, sector) - sector * 0.5;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  p.x -= log(r) + sin(progress);
  
  float pattern = 0.0;
  for(int i=0; i<3; i++) {
    p = abs(p) / dot(p, p) - vec2(0.5);
    pattern += length(p);
  }
  
  vec3 col = 0.5 + 0.5 * sin(vec3(0.0, 1.0, 2.0) + pattern * 0.5 + progress);
  col *= smoothstep(0.0, 0.1, r);
  
  gl_FragColor = vec4(col, 1.0);
}
