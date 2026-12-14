/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelZDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "laserFanSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanLaser", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaLaser", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.7, 1.0] }
  ]
}*/
float hexSDF(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float bass = (audioBass * 0.5) + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;
  
  vec3 col = vec3(0.01, 0.01, 0.02); // Deep concert dark space
  
  // High-Speed 3D Perspective Hexagon Gates rushing forward
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    // Seamless camera z looping
    float z = fract(fi / 8.0 - loopProgress);
    float pDepth = max(z * 3.5, 0.06);
    vec2 gateUV = uv / pDepth;
    
    // Gate rotation
    float rotA = sin(t + fi * 0.5) * 0.25;
    float ca = cos(rotA); float sa = sin(rotA);
    gateUV = vec2(gateUV.x * ca - gateUV.y * sa, gateUV.x * sa + gateUV.y * ca);
    
    float dHex = abs(hexSDF(gateUV, 0.75 + bass * 0.1));
    float gateBeam = (0.008 / (dHex + 0.006)) * (1.0 - z) * neonGlow;
    
    vec3 gateCol = mix(cyanLaser.rgb, magentaLaser.rgb, fract(fi * 0.25 + t * 0.1));
    col += gateCol * gateBeam;
  }
  
  // Mirror-symmetric Concert Laser Fans (V-shaped)
  vec2 laserUV = uv;
  laserUV.x = abs(laserUV.x) - 0.5 * laserFanSpread;
  float fan1 = abs(sin(atan(laserUV.y, laserUV.x) * 12.0 + t * 2.0));
  float fanBeam = smoothstep(0.92, 0.99, fan1) * smoothstep(1.2, 0.2, length(uv));
  col += cyanLaser.rgb * fanBeam * (1.2 + bass * 0.8);
  
  // Center Infinity Core
  float core = 0.015 / (length(uv) + 0.02);
  col += mix(magentaLaser.rgb, vec3(1.0), 0.4) * core * (0.8 + bass * 0.6);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
