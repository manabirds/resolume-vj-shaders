/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Sacred Geometry Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t, vec3 h) {
  return 0.5 + 0.5 * cos(6.2831853 * (t + h));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioVolume * 0.8 + 0.2);
  
  // Kaleidoscope folded angle
  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  float foldedA = abs(mod(a + tLoop * 0.2, sector) - 0.5 * sector);
  vec2 p = vec2(cos(foldedA), sin(foldedA)) * r;
  
  // Logarithmic infinite tunnel coordinate
  float z = mod(log(max(r, 0.001)) * tunnelDepth - tLoop, 2.0);
  
  // Sacred geometry rings & interlacing petals
  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float radius = 0.15 + fi * 0.18 + beatPulse * 0.04 * pulse;
    float ringDist = abs(length(p - vec2(radius * 0.5, 0.0)) - radius * 0.5);
    float flower = 0.004 / (ringDist + 0.008);
    
    float polyDist = abs(max(abs(p.x) * 0.866025 + p.y * 0.5, abs(p.y)) - radius);
    float polyLine = 0.003 / (polyDist + 0.007);
    
    vec3 pal = palette(fi * 0.25 + z * 0.3, vec3(hueShift, hueShift + 0.33, hueShift + 0.67));
    col += pal * (flower * 0.8 + polyLine * 0.7) * glowIntensity;
  }
  
  // Center core glow
  float core = 0.015 / (r + 0.02);
  col += vec3(1.0, 0.9, 0.7) * core * (0.8 + beatPulse * pulse);
  
  // Tunnel dark depth & compression
  col *= smoothstep(1.2, 0.1, r);
  col = col / (1.0 + col * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}
