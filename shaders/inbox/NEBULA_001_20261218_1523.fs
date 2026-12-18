/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float noise(vec2 p) { return sin(p.x) * sin(p.y); }
float fbm(vec2 p) {
  float v = 0.0; float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for(int i=0; i<4; i++) { v += a * noise(p); p = rot * p * 2.0; a *= 0.5; }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float progress = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 circ = vec2(cos(progress), sin(progress));
  
  vec2 p = uv * uScale + circ;
  float n = fbm(p * uDensity);
  float filament = pow(1.0 - abs(n), 3.0);
  
  vec3 col = mix(vec3(0.05, 0.0, 0.15), vec3(0.0, 0.8, 0.9), filament);
  col = mix(col, vec3(1.0, 0.7, 0.2), pow(filament, 2.0));
  
  float stars = step(0.98, fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453));
  col += vec3(stars) * uStarfield;
  col *= 1.0 + pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  
  gl_FragColor = vec4(col, 1.0);
}
