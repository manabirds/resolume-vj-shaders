/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "bloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  st.x = abs(st.x); // Mirror symmetry
  
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  float z = mod(0.8 / (length(st) + 0.01) + t * 2.0, gateDensity);
  
  // Hexagonal neon gates
  float a = atan(st.y, st.x);
  float hex = cos(floor(0.5 + a / 1.04719) * 1.04719 - a) * length(st);
  float gateEdge = abs(fract(hex * 8.0 - z) - 0.5);
  float line = smoothstep(laserWidth, 0.0, gateEdge);
  
  // Laser beam fans
  float laserFan = smoothstep(laserWidth * 0.5, 0.0, abs(st.y - st.x * 0.5 + sin(t + st.x * 5.0) * 0.05));
  
  vec3 neonCyan = hsv2rgb(vec3(hueShift, 0.9, 1.0));
  vec3 neonMagenta = hsv2rgb(vec3(hueShift + 0.35, 0.9, 1.0));
  
  vec3 col = neonCyan * line * bloom * (1.0 + audioBass);
  col += neonMagenta * laserFan * 1.5;
  col += neonCyan * (0.01 / (gateEdge + 0.01)) * 0.3 * bloom; // Thick Volumetric Bloom
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
