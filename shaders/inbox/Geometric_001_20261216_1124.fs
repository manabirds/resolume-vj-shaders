/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "zoomScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.95, 0.2, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Scale & Smooth Breathing Motion
  uv /= (zoomScale * (1.0 + 0.08 * sin(tLoop) + 0.12 * beatPulse));
  
  // Polar Kaleidoscopic Mirror Folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + tLoop * 0.25;
  
  float nFold = floor(symmetryFold);
  float sector = 6.2831853 / nFold;
  a = abs(mod(a, sector) - 0.5 * sector);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  
  // Concentric Sacred Rings and Interlocking Hex-diamonds
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float radius = fi * 0.16 / ringDensity;
    
    // Geometric Polygon Boundary
    float dPoly = abs(p.x * 0.866025 + p.y * 0.5 - radius);
    float dRing = abs(length(p) - radius);
    float dShape = min(dPoly, dRing);
    
    float beam = exp(-dShape * (40.0 + 10.0 * beatPulse));
    
    vec3 ringCol = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(fi * 0.8 + tLoop + hueShift * 6.2831853));
    col += ringCol * beam * glowIntensity * 0.65;
  }
  
  // Starburst Lattice Spokes
  float spoke = exp(-abs(p.y) * 45.0) * smoothstep(1.1, 0.1, r);
  col += accentColor.rgb * spoke * 0.5 * glowIntensity;
  
  // Central Pulsing Seed of Life Core
  float core = exp(-r * 8.0) * (1.0 + 1.5 * beatPulse);
  col += primaryColor.rgb * core * glowIntensity;
  
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
