/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreLaser", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "plasmaHeat", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.1, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float bass = (audioBass * 0.5) + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Interlocking mechanical gears: outer gear (rotating clockwise)
  float a1 = a + t * 0.5;
  float teeth1 = sin(a1 * gearTeeth) * 0.035;
  float gear1SDF = abs(r - (0.55 + teeth1)) - 0.04;
  
  // Inner gear (counter-rotating)
  float a2 = a - t * 0.75;
  float teeth2 = sin(a2 * (gearTeeth * 0.75)) * 0.025;
  float gear2SDF = abs(r - (0.40 + teeth2)) - 0.03;
  
  // 2.5D Lighting on metal gears
  vec3 L = normalize(vec3(cos(t), sin(t), 0.7));
  vec3 V = vec3(0.0, 0.0, 1.0);
  
  float gMask1 = smoothstep(0.015, 0.0, gear1SDF);
  float gMask2 = smoothstep(0.015, 0.0, gear2SDF);
  
  vec3 normal1 = normalize(vec3(cos(a1), sin(a1), 0.3));
  vec3 normal2 = normalize(vec3(cos(a2), sin(a2), 0.3));
  
  float spec1 = pow(max(dot(reflect(-L, normal1), V), 0.0), 32.0) * specularGlow;
  float spec2 = pow(max(dot(reflect(-L, normal2), V), 0.0), 32.0) * specularGlow;
  
  vec3 metalCol = vec3(0.12, 0.14, 0.18);
  vec3 gears = (metalCol + spec1 * vec3(0.8, 0.9, 1.0)) * gMask1;
  gears += (metalCol + spec2 * vec3(1.0, 0.85, 0.7)) * gMask2;
  
  // Central Plasma Reactor Ring
  float ringPulse = coreRadius + bass * 0.05;
  float dRing = abs(r - ringPulse);
  float ringGlow = 0.005 / (dRing + 0.004);
  
  // Turbine energy spokes
  float spokes = abs(sin(a * 4.0 + t)) * step(r, ringPulse);
  
  vec3 plasma = coreLaser.rgb * ringGlow * 1.5 + plasmaHeat.rgb * (spokes * 1.2) * (0.8 + bass * 0.8);
  
  vec3 col = gears + plasma;
  
  // Layer 3 Additive Alpha specification
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
