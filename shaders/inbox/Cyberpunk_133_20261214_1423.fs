/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.x) * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float bass = (0.3 + 0.7 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  
  vec3 col = vec3(0.0);
  float totalGates = floor(tunnelDensity * 3.0);
  
  for (float i = 0.0; i < 24.0; i += 1.0) {
    if (i >= totalGates) break;
    float zOffset = fract(i / totalGates - tLoop);
    float z = zOffset * 4.0 + 0.08;
    vec2 pProj = uv * z;
    
    float dHex = abs(hexDist(pProj) - (0.65 + bass * 0.1)) - gateWidth * 0.5;
    float glow = (gateWidth * 0.4) / (max(dHex, 0.001) + gateWidth * 0.4);
    
    float hue = fract(hueShift + zOffset * 0.6);
    vec3 gateCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.05, 0.7), step(0.5, fract(i * 0.5)));
    gateCol = mix(gateCol, vec3(1.0, 0.9, 0.1), zOffset * 0.3);
    
    float fog = smoothstep(4.0, 0.6, z);
    col += gateCol * pow(glow, 2.0) * fog * (1.0 / (z * 0.8 + 0.5));
  }
  
  if (laserBeams > 0.5) {
    float symX = abs(uv.x);
    float vLaser = abs(uv.y - symX * 0.75 - sin(tLoop * 6.2831853) * 0.1);
    float beamGlow = 0.008 / (vLaser + 0.008);
    col += vec3(0.0, 1.0, 0.6) * beamGlow * smoothstep(0.05, 0.8, length(uv)) * 1.2;
  }
  
  col *= bloomPower;
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
