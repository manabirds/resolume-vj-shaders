/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "metalShininess", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserReticle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float gearSDF(vec2 p, float r, float teeth, float w) {
  float a = atan(p.y, p.x);
  float d = length(p);
  float tooth = cos(a * teeth) * 0.04;
  return abs(d - r + tooth) - w;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = (0.3 + 0.7 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  
  mat2 rot1 = mat2(cos(t), -sin(t), sin(t), cos(t));
  mat2 rot2 = mat2(cos(-t * 0.8), -sin(-t * 0.8), sin(-t * 0.8), cos(-t * 0.8));
  
  vec2 p1 = rot1 * uv;
  vec2 p2 = rot2 * uv;
  
  float g1 = gearSDF(p1, coreRadius * 1.5, gearTeeth, 0.035);
  float g2 = gearSDF(p2, coreRadius * 1.0, floor(gearTeeth * 0.75), 0.03);
  float centerCore = length(uv) - (coreRadius * 0.5 + bass * 0.05);
  float turbine = abs(sin(atan(uv.y, uv.x) * 6.0 + t * 2.0)) * 0.03 + abs(length(uv) - coreRadius * 0.8) - 0.02;
  
  float dMecha = min(min(g1, g2), min(centerCore, turbine));
  
  vec2 eps = vec2(0.003, 0.0);
  float h = 0.05 / (0.05 + max(0.0, dMecha));
  vec3 n = normalize(vec3(
    (0.05 / (0.05 + max(0.0, gearSDF(rot1 * (uv + eps.xy), coreRadius * 1.5, gearTeeth, 0.035))) - h),
    (0.05 / (0.05 + max(0.0, gearSDF(rot1 * (uv + eps.yx), coreRadius * 1.5, gearTeeth, 0.035))) - h),
    0.15
  ));
  
  vec3 lightPos = vec3(cos(t) * 0.7, sin(t) * 0.7, 0.8);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), metalShininess);
  float rim = 1.0 - max(dot(n, vDir), 0.0);
  
  vec3 metalCol = vec3(0.12, 0.16, 0.22) * (diff + 0.15) + vec3(0.7, 0.85, 1.0) * spec;
  vec3 neonCyan = vec3(0.05, 0.9, 1.0);
  vec3 neonOrange = vec3(1.0, 0.45, 0.05);
  
  float coreGlow = 0.02 / (abs(centerCore) + 0.02) * plasmaGlow;
  float ringGlow = 0.012 / (abs(g1) + 0.012) + 0.012 / (abs(g2) + 0.012);
  
  vec3 finalCol = metalCol + rim * neonCyan * 0.6;
  finalCol += neonOrange * coreGlow * (1.2 + bass * 1.5);
  finalCol += neonCyan * ringGlow * 0.8;
  
  if (laserReticle > 0.5) {
    float sweep = smoothstep(0.98, 1.0, cos(atan(uv.y, uv.x) - t * 3.0));
    finalCol += vec3(0.0, 1.0, 0.7) * sweep * step(0.1, length(uv)) * step(length(uv), coreRadius * 1.6) * 0.6;
  }
  
  finalCol = finalCol / (1.0 + finalCol * 0.3);
  gl_FragColor = vec4(finalCol, 1.0);
}
