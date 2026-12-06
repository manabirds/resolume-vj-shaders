/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Hexagon Gate Tunnel",
  "CREDIT": "VJ Shader Artist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "beamIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.55, 0.15, 0.85) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv = abs(uv); // 4-way mirror symmetry for explosive festival stage impact

  float t = TIME * speed * 2.0;
  float r = length(uv);
  
  // Perspective mapping: depth z rushes toward the camera
  float depth = 1.0 / max(r, 0.05);
  float z = depth * 0.5 - t * 1.5;
  
  // Angle coordinate with twist along depth
  float angle = atan(uv.y, uv.x);
  float twistAngle = angle + twist * depth * 0.15;
  
  // Transformed polar coordinate for gates
  vec2 p = vec2(cos(twistAngle), sin(twistAngle)) * (r * depth * 0.7 * gateScale);
  
  // Repeat rings/gates in depth
  float cellZ = fract(z * gateDensity * 0.3) - 0.5;
  float gateIndex = floor(z * gateDensity * 0.3);
  
  // Hexagon distance
  float hexD = abs(sdHexagon(p, 1.35)) - 0.04;
  float dist3D = sqrt(hexD * hexD + cellZ * cellZ * 2.2);
  
  // Thick neon bloom calculation
  float core = smoothstep(0.06 * glowWidth, 0.005, dist3D);
  float glow = (0.045 * glowWidth) / (dist3D * dist3D * 12.0 + 0.035);
  float totalGlow = (core * 2.0 + glow) * beamIntensity;
  
  // Rhythmic festival pulse
  float pulse = 0.85 + 0.25 * sin(TIME * pulseSpeed * 6.0 + gateIndex * 1.2);
  totalGlow *= pulse;
  
  // Atmospheric depth falloff (dark center corridor, fade into distance)
  float fade = smoothstep(0.04, 0.35, r) * smoothstep(5.0, 0.5, depth);
  totalGlow *= fade;
  
  // Electric Cyan & Hot Magenta dynamic gradient
  vec3 neonCol = palette(gateIndex * 0.12 + r * 0.4 + t * 0.1);
  vec3 col = neonCol * totalGlow;
  
  // Center laser streaks connecting gates
  float laserLines = abs(sin(twistAngle * 3.0));
  float laserGlow = (0.015 * glowWidth) / (laserLines + 0.05) * smoothstep(0.1, 0.6, r);
  col += vec3(0.0, 0.8, 1.0) * laserGlow * 0.4 * beamIntensity;
  
  // Anti-whiteout highlight compression
  col = col / (vec3(1.0) + col * 0.45);
  
  // Pure black negative space preserved for clean Add/Screen blending
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}