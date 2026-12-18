/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Core with Interlocking Gears and 2.5D Lighting",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28318 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mapGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p) - r;
  float tooth = sin(a * teeth) * 0.025;
  return d - tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Orbiting 3D point light source
  vec3 lightPos = vec3(cos(t + lightAngle) * 0.8, sin(t + lightAngle) * 0.8, 0.45);
  vec3 p3 = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - p3);
  
  // Multi-tier mechanical elements
  float g1 = abs(mapGear(uv, 0.65, gearTeeth * 2.0, t * 0.5)) - 0.015;
  float g2 = abs(mapGear(uv, 0.48, gearTeeth, -t * 0.75)) - 0.012;
  float ring = abs(r - coreRadius) - 0.008;
  
  // Turbine blades
  float blades = abs(sin(a * 8.0 + t * 2.0)) * 0.05 + abs(r - 0.22) - 0.01;
  
  // Combined 2.5D height field
  float h = 0.0;
  h += smoothstep(0.02, 0.0, g1) * 0.3;
  h += smoothstep(0.02, 0.0, g2) * 0.4;
  h += smoothstep(0.015, 0.0, ring) * 0.6;
  h += smoothstep(0.015, 0.0, blades) * 0.5;
  
  // Analytical normal approximation
  vec2 eps = vec2(0.003, 0.0);
  float hR = smoothstep(0.02, 0.0, abs(mapGear(uv + eps.xy, 0.48, gearTeeth, -t * 0.75)) - 0.012);
  float hU = smoothstep(0.02, 0.0, abs(mapGear(uv + eps.yx, 0.48, gearTeeth, -t * 0.75)) - 0.012);
  vec3 norm = normalize(vec3((h - hR) / eps.x, (h - hU) / eps.x, 0.25));
  
  // Metallic Blinn-Phong shading
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfDir), 0.0), 32.0);
  
  // Core plasma glow & Reticle lock
  float coreGlow = 0.015 / (abs(r - 0.12) + 0.005) * (1.0 + beat * 2.0);
  float crosshair = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y))) * step(r, 0.28) * step(0.16, r);
  
  vec3 metalCol = vec3(0.18, 0.22, 0.28) * diff + vec3(0.8, 0.9, 1.0) * spec * specularGlow;
  vec3 neonCol = vec3(0.0, 0.8, 1.0) * coreGlow + vec3(1.0, 0.3, 0.1) * crosshair;
  
  vec3 finalCol = metalCol * step(0.05, h) + neonCol;
  finalCol *= smoothstep(0.85, 0.2, r);
  
  gl_FragColor = vec4(finalCol, 1.0);
}
