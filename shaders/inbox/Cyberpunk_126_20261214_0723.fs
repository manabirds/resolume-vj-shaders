/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Gate & Laser Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanMagentaMix", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.6);
  
  vec3 col = vec3(0.005, 0.005, 0.015);
  
  // Primary palette (EDM Electric Cyan & Hot Magenta)
  vec3 colCyan = vec3(0.0, 0.92, 1.0);
  vec3 colMagenta = vec3(1.0, 0.08, 0.65);
  vec3 neonBase = mix(colCyan, colMagenta, cyanMagentaMix);
  
  // High-speed Perspective Gates Loop
  float totalGates = gateCount;
  for(float i = 0.0; i < 16.0; i++) {
    if (i >= totalGates) break;
    float z = fract(loop * 2.0 + i / totalGates);
    float pScale = mix(0.04, 2.5, z * z);
    vec2 gateUV = uv / pScale;
    
    float hexD = abs(sdHexagon(gateUV, 0.75 + beat * 0.15)) - 0.02;
    float gateGlow = (0.012 * pScale) / (abs(hexD) + 0.015) * glowIntensity;
    
    vec3 gateCol = mix(colCyan, colMagenta, fract(i * 0.35 + hueShift));
    col += gateGlow * gateCol * (1.0 - z * 0.3);
  }
  
  // Mirror-symmetric X-wing / V-fan concert laser beams
  vec2 symUV = vec2(abs(uv.x), uv.y);
  for(int j = 0; j < 4; j++) {
    float fanAngle = (0.2 + float(j) * 0.18) * laserSpread;
    vec2 laserDir = vec2(cos(fanAngle), sin(fanAngle));
    float lDist = abs(dot(symUV, vec2(-laserDir.y, laserDir.x)));
    float beamGlow = 0.0035 / (lDist + 0.008) * smoothstep(0.0, 0.8, length(uv));
    
    vec3 beamCol = (mod(float(j), 2.0) == 0.0) ? colCyan : colMagenta;
    col += beamGlow * beamCol * glowIntensity * (0.8 + beat);
  }
  
  // Reflective Floor Grid lines
  if (uv.y < -0.15) {
    float fy = -0.15 / uv.y;
    float fx = uv.x * fy;
    float gridX = abs(fract(fx * 4.0) - 0.5);
    float gridZ = abs(fract(fy * 1.5 - loop * 4.0) - 0.5);
    float gridLines = smoothstep(0.48, 0.5, max(1.0 - gridX * 2.0, 1.0 - gridZ * 2.0));
    col += gridLines * neonBase * 0.25 * clamp(1.0 - fy * 0.1, 0.0, 1.0);
  }
  
  // Soft highlight compression & output
  col = col / (1.0 + col * 0.38);
  gl_FragColor = vec4(col, 1.0);
}
