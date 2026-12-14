/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "bloomThick", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserFlare", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.0);
  float aspect = RENDERSIZE.x / RENDERSIZE.y;
  
  // Perspective Neon Gates looping inward/outward
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float z = fract(fi / gateCount - tLoop);
    float depth = 1.0 / (z * 4.0 + 0.15);
    
    // Gate scale and screen coordinates
    vec2 gUv = uv * depth;
    // Hexagonal / Diamond gate SDF
    vec2 q = abs(gUv);
    float gateSdf = max(q.x * 0.866025 + q.y * 0.5, q.y) - 1.2;
    float dist = abs(gateSdf);
    
    // Thick volumetric neon glow
    float glow = (0.015 * bloomThick) / (dist + 0.008 * depth);
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, fract(fi * 0.3 + hueShift));
    col += gateCol * glow * smoothstep(0.0, 0.2, z) * (1.0 - z);
  }
  
  // Symmetrical laser fan rays
  float angle = atan(uv.y, abs(uv.x));
  float fan = pow(max(0.0, cos(angle * 8.0 + tLoop * 6.2831853)), 16.0) * laserFlare;
  col += primaryColor.rgb * fan * smoothstep(0.8, 0.1, length(uv)) * (0.8 + beat * 0.8);
  
  // Deep reflective floor grid line
  if (uv.y < -0.1) {
    float floorY = -0.1 / uv.y;
    float floorX = uv.x * floorY;
    float grid = smoothstep(0.05, 0.0, abs(fract(floorX * 4.0) - 0.5)) * 0.3;
    col += secondaryColor.rgb * grid * smoothstep(5.0, 0.5, floorY);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
