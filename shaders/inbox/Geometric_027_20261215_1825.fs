/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hypnotic Sacred Geometry Fractal Mandala Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / max(symmetry, 2.0);
  a = mod(a + cycle * 0.2, sector) - 0.5 * sector;
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float radius = 0.12 * fi + 0.08 + sin(cycle + fi * 0.5) * 0.04;
    float dRing = abs(length(p - vec2(radius * 0.6, 0.0)) - radius * 0.5);
    float dPoly = abs(max(abs(p.x) * 0.866 + p.y * 0.5, abs(p.y)) - radius);
    
    float glowR = lineThickness / (dRing + 0.008);
    float glowP = lineThickness / (dPoly + 0.008);
    
    vec3 cRing = hsv2rgb(vec3(fract(fi * 0.15 + hueShift + cycle * 0.1), 0.85, 1.0));
    vec3 cPoly = hsv2rgb(vec3(fract(fi * 0.15 + 0.5 + hueShift), 0.9, 1.0));
    col += cRing * glowR * 0.5 + cPoly * glowP * 0.5;
  }
  
  col *= glowGain * (1.0 + beat * 0.5);
  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
