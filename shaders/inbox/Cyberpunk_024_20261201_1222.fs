/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // High-speed perspective tunnel / highway floor & ceiling
  float depth = 1.0 / (r + 0.05);
  vec2 uv = vec2(a / 3.14159265, depth + t * tunnelSpeed);
  
  // Grid lines
  vec2 grid = abs(fract(uv * vec2(laserDensity * 0.5, 2.0) - 0.5) - 0.5) / fwidth(uv * vec2(laserDensity * 0.5, 2.0));
  float line = min(grid.x, grid.y);
  float gridGlow = 1.0 - min(line * 0.15, 1.0);
  
  // Sweeping Volumetric Concert Lasers
  float laserPattern = 0.0;
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float sweepA = a + sin(t * 1.5 + fi * 1.57) * 0.8;
    float beam = sin(sweepA * laserDensity);
    float beamGlow = pow(clamp(1.0 - abs(beam), 0.0, 1.0), 16.0);
    laserPattern += beamGlow * (0.3 / (r + 0.2));
  }
  
  // Energy Center Pulsing Ring
  float ring = abs(sin(r * 20.0 - t * 4.0));
  float ringGlow = smoothstep(0.08, 0.0, ring) * (0.2 / (r + 0.1));
  
  // Combine elements
  float intensity = (gridGlow * 0.6 + laserPattern + ringGlow) * glowIntensity;
  
  // Strobe effect (DEFAULT 0.0)
  if (strobe > 0.001) {
    intensity *= mix(1.0, step(0.5, fract(TIME * 20.0)), strobe);
  }
  
  // Colorization with hueShift
  float hue = fract(hueShift + depth * 0.05 + t * 0.1 + a * 0.1);
  vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0)) * intensity;
  
  // Soft highlight compression & strict black background blend
  col = col / (1.0 + col * 0.5);
  float alpha = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}