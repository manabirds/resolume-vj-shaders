/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Mainstage EDM Neon Gate Rush",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "reflection", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanLaser", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaLaser", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.866025 + p.y * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.45);
  
  vec3 col = vec3(0.005, 0.008, 0.015);
  
  // Perspective Neon Gates rushing forward
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float z = fract(fi / 12.0 - loopProgress * gateDensity);
    if (z <= 0.02) continue;
    
    // 3D perspective mapping
    float depth = z * 4.5;
    float pScale = 1.6 / depth;
    vec2 pUV = uv * pScale;
    
    // Mirror symmetry along vertical axis
    pUV.x = abs(pUV.x);
    
    float h = hexDist(pUV);
    float gateLine = abs(h - 1.2);
    
    // Thick bloom line
    float glow = (0.012 * (1.0 + beat)) / (gateLine + 0.02);
    glow *= smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.65, z);
    
    vec3 gateColor = (mod(fi, 2.0) < 1.0) ? cyanLaser.rgb : magentaLaser.rgb;
    col += gateColor * glow * laserGlow;
  }
  
  // Sweeping V-fan concert lasers
  float laserA = abs(uv.x) - uv.y * 0.55 - 0.08;
  float laserGlowF = 0.004 / (abs(laserA) + 0.012);
  col += cyanLaser.rgb * laserGlowF * laserGlow * (0.8 + beat);
  
  // Floor & Ceiling Grid perspective reflections
  float yNorm = abs(uv.y);
  if (yNorm > 0.1) {
    float gridZ = 1.0 / yNorm;
    float gridX = uv.x * gridZ;
    float modZ = fract(gridZ * 0.5 - loopProgress * 4.0);
    float gridLine = smoothstep(0.9, 0.98, sin(gridX * 6.0)) + smoothstep(0.85, 0.98, sin(modZ * 6.2831853));
    col += magentaLaser.rgb * gridLine * (0.08 / (yNorm + 0.2)) * reflection;
  }
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
