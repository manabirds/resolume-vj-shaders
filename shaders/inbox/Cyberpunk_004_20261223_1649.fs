/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Gate & Laser Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.6 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;

  vec3 col = vec3(0.0);
  float camZ = mod(TIME * speed * 2.0, 1.0);

  // Repeating 3D Neon Hexagon Gates
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float z = fi - camZ;
    if (z <= 0.1) continue;
    
    float scale = 1.0 / z;
    vec2 pGate = uv / scale;
    float rotAng = sin(t * 0.5 + fi * 0.3) * 0.2;
    float cr = cos(rotAng), sr = sin(rotAng);
    pGate = mat2(cr, -sr, sr, cr) * pGate;
    
    float dHex = abs(sdHexagon(pGate, 0.75 + kick * 0.15)) * scale;
    float gateGlow = (0.007 * glowIntensity) / (dHex + 0.002) * (1.0 / z);
    vec3 gateCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.0, 0.6), fract(fi * 0.25 + hueShift));
    col += gateCol * gateGlow;
  }

  // Symmetrical Laser Fans from center
  vec2 pLaser = vec2(abs(uv.x), uv.y + 0.2);
  for (int j = 0; j < 5; j++) {
    float fj = float(j);
    float lAng = (0.15 + fj * 0.18) * laserSpread + sin(t * 2.0 + fj) * 0.08;
    vec2 lDir = vec2(cos(lAng), sin(lAng));
    float lDist = abs(pLaser.x * lDir.y - pLaser.y * lDir.x);
    float beam = (0.0025 * glowIntensity) / (lDist + 0.0015);
    col += vec3(0.1, 0.95, 0.6) * beam * smoothstep(1.2, 0.0, length(uv));
  }

  // Floor mirror reflection line
  float floorD = abs(uv.y + 0.45);
  col += vec3(0.2, 0.5, 1.0) * (0.004 / (floorD + 0.003)) * (0.4 + kick * 0.6);

  col = col / (col + vec3(0.85));
  gl_FragColor = vec4(col, 1.0);
}
