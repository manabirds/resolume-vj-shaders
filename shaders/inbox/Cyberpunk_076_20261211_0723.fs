/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D perspective neon hexagonal gates rushing forward with volumetric concert lasers",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "laserColorA", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "laserColorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.5, 1.0] },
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + 0.35 * audioBass);
  
  vec3 col = vec3(0.0);
  float dCenter = length(uv);
  
  for (float i = 0.0; i < 8.0; i++) {
    float progress = fract(cycle * 3.0 + i / 8.0);
    float z = 1.0 - progress;
    if (z <= 0.01) continue;
    
    float scale = 1.0 / (z * 1.5 + 0.1);
    vec2 gateUV = uv * scale;
    
    mat2 rot = mat2(cos(z * 2.0), -sin(z * 2.0), sin(z * 2.0), cos(z * 2.0));
    float dHex = abs(sdHexagon(rot * gateUV, 1.0)) - gateWidth;
    
    float glow = (0.015 / (abs(dHex) + 0.015)) * smoothstep(0.0, 0.2, progress) * smoothstep(1.0, 0.6, progress);
    vec3 cGate = mix(laserColorA.rgb, laserColorB.rgb, fract(i * 0.25 + cycle));
    col += cGate * glow * laserGlow * (1.0 + beat * 0.8);
  }
  
  float fan1 = abs(uv.x - uv.y * 1.2);
  float fan2 = abs(uv.x + uv.y * 1.2);
  float laserBeams = (0.003 / (fan1 + 0.005) + 0.003 / (fan2 + 0.005)) * smoothstep(0.8, 0.0, dCenter);
  col += laserColorB.rgb * laserBeams * (0.8 + audioMed * 0.6);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
