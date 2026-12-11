/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "thickness", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Polar kaleidoscope symmetry
  float symAngle = 6.283185 / floor(symmetry);
  a = mod(a, symAngle) - symAngle * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Infinite depth zoom
  float z = mod(log(r + 0.001) * tunnelDepth - t, 1.0);
  vec2 tunnelP = p * exp(-z);
  
  // Geometric patterns
  float poly1 = abs(abs(tunnelP.x) + abs(tunnelP.y) - 0.2);
  float poly2 = abs(length(tunnelP) - 0.15);
  float star = abs(sin(a * symmetry + t) * 0.1 + r - 0.3);
  
  float pattern = min(poly1, min(poly2, star));
  float line = smoothstep(thickness, 0.0, pattern);
  
  // Audio responsiveness & neon bloom
  float audioBoost = 1.0 + audioBass * 0.8;
  vec3 col = hsv2rgb(vec3(hueShift + z * 0.5, 0.9, 1.0)) * line * glow * audioBoost;
  col += hsv2rgb(vec3(hueShift + 0.3, 0.7, 0.8)) * (0.005 / (pattern + 0.005)) * 0.2;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
