/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Kaleidoscopic Tunnel",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 0.333, 0.666)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv) * zoom;
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscopic polar folding
  float sector = 6.2831853 / sides;
  a = abs(mod(a + t * 0.1, sector) - 0.5 * sector);
  
  // Log-polar tunnel Z wrap
  float z = mod(log(r) - t * 0.5, 1.0);
  vec2 tunnelUV = vec2(a * twist + z, z);
  
  // Sacred geometry wireframe grid
  float poly = cos(a * sides) * r;
  float grid1 = abs(sin(tunnelUV.x * 12.0 + tunnelUV.y * 6.0));
  float grid2 = abs(cos(poly * 20.0 - t * 2.0));
  
  float line = smoothstep(0.05, 0.0, grid1 * grid2);
  float glow = (0.015 / max(grid1 * grid2, 0.005)) * glowIntensity;
  
  vec3 col = hsv(hueShift + z * 0.3 + audioMed * 0.2, 0.8, 1.0) * (line + glow);
  col += hsv(hueShift + 0.5, 0.9, 1.0) * (0.003 / max(abs(r - 0.35), 0.001)); // Ring highlight
  
  gl_FragColor = vec4(col, 1.0);
}
