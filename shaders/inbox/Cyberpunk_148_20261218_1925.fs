/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
#define PI 3.14159265359

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float zSpeed = TIME * speed * 2.5;
  float loopZ = mod(zSpeed, 4.0);
  vec3 col = vec3(0.0);
  
  // Perspective Neon Gates
  for (int i = 1; i <= 14; i++) {
    float fi = float(i);
    float z = fi * 1.0 - loopZ;
    if (z > 0.1) {
      float pScale = tunnelFov / z;
      vec2 p = uv / pScale;
      
      float dHex = abs(sdHexagon(p, 1.2)) - 0.035;
      float ringEdge = smoothstep(0.02 * pScale, 0.0, dHex);
      float glow = exp(-max(dHex, 0.0) * 8.0 * pScale) * (1.0 / (z * 0.4 + 0.6));
      
      vec3 gCol = mix(neonColorA.rgb, neonColorB.rgb, 0.5 + 0.5 * sin(fi * 0.8 + TIME * 2.0));
      col += (gCol * ringEdge * 1.5 + gCol * glow * 0.7) * laserIntensity;
    }
  }
  
  // Symmetric concert laser beams
  vec2 symUV = vec2(abs(uv.x), uv.y);
  float beatPunch = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5;
  
  for (int j = 0; j < 3; j++) {
    float fj = float(j);
    float angle = 0.55 + fj * 0.22 + sin(TIME * 1.5 + fj) * 0.08;
    vec2 laserDir = vec2(cos(angle), sin(angle));
    float dLaser = abs(dot(symUV - vec2(0.0, -0.6), vec2(-laserDir.y, laserDir.x)));
    float beam = exp(-dLaser * 45.0) * (1.0 + beatPunch * 2.0);
    col += neonColorB.rgb * beam * 0.8 * laserIntensity;
  }
  
  // Center core glow
  col += neonColorA.rgb * (0.015 / (length(uv) + 0.02)) * (1.0 + audioMed);
  
  // Tonemap compression
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
