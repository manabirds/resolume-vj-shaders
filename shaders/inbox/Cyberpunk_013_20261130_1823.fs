/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "ringRadius", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "laserScan", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdCircle(vec2 p, float r) {
  return abs(length(p) - r);
}

void main() {
  float t = TIME * speed;
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  // Perspective distortion for grid
  vec2 pGrid = st;
  float z = abs(pGrid.y) + 0.15;
  pGrid.x /= z;
  pGrid.y = 1.0 / z + t * 0.5;
  
  // Cyber Grid Lines
  vec2 gridLines = abs(fract(pGrid * (gridDensity * 0.2) - 0.5) - 0.5) / (gridDensity * 0.02);
  float gridPattern = min(gridLines.x, gridLines.y);
  float gridGlow = exp(-gridPattern * 1.2) * smoothstep(0.0, 0.4, abs(st.y));
  
  // Hologram Scanner Rings
  float r = length(st);
  float ring1 = smoothstep(0.015, 0.0, sdCircle(st, ringRadius + sin(t * 1.5) * 0.05));
  float ring2 = smoothstep(0.008, 0.0, sdCircle(st, ringRadius * 0.6 + cos(t * 2.0) * 0.03));
  float ringGlow = exp(-sdCircle(st, ringRadius) * 20.0) * 0.5;
  
  // Laser Beam Sweep
  float scanBeam = smoothstep(0.05, 0.0, abs(st.y - sin(t * 2.0) * laserScan * 0.4));
  scanBeam *= step(abs(st.x), 0.7);
  
  // Color Composition
  vec3 baseColor = hsv2rgb(vec3(hueShift + 0.55, 0.85, 1.0)); // Cyan/Magenta cyber base
  vec3 laserColor = hsv2rgb(vec3(hueShift + 0.9, 0.9, 1.0));
  
  vec3 finalColor = vec3(0.0);
  finalColor += baseColor * gridGlow * 0.6;
  finalColor += laserColor * (ring1 + ring2 + ringGlow) * 0.8;
  finalColor += laserColor * scanBeam * 1.2;
  
  // Soft glow scaling and tone mapping
  finalColor *= glowIntensity;
  finalColor = finalColor / (1.0 + finalColor);
  
  gl_FragColor = vec4(finalColor, 1.0);
}