/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "plasmaEnergy", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.1, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  // Outer counter-rotating toothed mechanical gear
  float gear1A = a + t * 0.8;
  float teeth1 = sin(gear1A * gearTeeth) * 0.035;
  float gear1D = abs(r - (coreRadius + 0.25 + teeth1));
  float gear1Glow = 0.003 / (gear1D + 0.005);
  col += vec3(0.6, 0.7, 0.8) * gear1Glow * step(0.15, r);
  
  // Inner reverse-spinning gear
  float gear2A = a - t * 1.2;
  float teeth2 = cos(gear2A * (gearTeeth * 0.75)) * 0.025;
  float gear2D = abs(r - (coreRadius + 0.12 + teeth2));
  col += laserColor.rgb * (0.0025 / (gear2D + 0.004));
  
  // Glowing Central Plasma Reactor Core
  float coreEdge = abs(r - coreRadius * (1.0 + beat * 0.15));
  float plasma = (0.008 * plasmaEnergy) / (coreEdge + 0.006);
  col += coreColor.rgb * plasma;
  
  // 4 Rotating sci-fi reticle crossbars
  float crossbars = max(0.0, cos(a * 4.0 + t * 1.5));
  crossbars = pow(crossbars, 32.0) * smoothstep(0.45, 0.2, r);
  col += vec3(1.0) * crossbars * 0.8;
  
  // Color cycling via hueShift
  if (hueShift > 0.001) {
    col = hsv2rgb(fract(vec3(hueShift + length(col) * 0.2, 0.8, max(col.r, max(col.g, col.b)))));
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
