/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserBloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "floorReflection", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonA", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.x) * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float beatEnv = pow(0.5 + 0.5 * cos(loopTime * 6.2831853 * 4.0), 4.0) + audioBass * 0.4;
  
  vec3 col = vec3(0.0);
  float zTravel = loopTime * 2.0;
  
  for(int i = 1; i <= 14; i++) {
    float fi = float(i) * 0.5 * tunnelDensity;
    float z = mod(fi - zTravel, 7.0);
    if(z <= 0.2) continue;
    
    float scale = 1.0 / z;
    vec2 projUV = uv * scale * 2.8;
    
    float hD = abs(hexDist(projUV) - 1.0);
    float gateGlow = exp(-hD * 24.0) * laserBloom;
    
    float fGate = fract(float(i) * 0.5 + hueShift);
    vec3 gateCol = mix(neonA.rgb, neonB.rgb, step(0.5, fract(float(i) * 0.5)));
    gateCol = hsv2rgb(vec3(fract(gateCol.r + hueShift), 0.9, 1.0));
    
    float depthFade = smoothstep(7.0, 1.5, z) * smoothstep(0.2, 0.8, z);
    col += gateCol * gateGlow * depthFade * (1.0 + beatEnv * 0.6);
  }
  
  float vMirror = abs(uv.x);
  float laserFan = exp(-abs(uv.y - vMirror * 0.5) * 40.0) + exp(-abs(uv.y + vMirror * 0.5) * 40.0);
  vec3 fanCol = hsv2rgb(vec3(fract(neonB.r + hueShift), 0.95, 1.0));
  col += fanCol * laserFan * (0.4 + beatEnv * 0.8) * laserBloom;
  
  if (uv.y < -0.35) {
    float floorDist = abs(uv.y + 0.35);
    float gridLine = exp(-mod(uv.x / floorDist + loopTime * 4.0, 0.4) * 15.0);
    col += vec3(0.1, 0.3, 0.5) * gridLine * exp(-floorDist * 6.0) * floorReflection;
  }
  
  col = clamp(col, 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
