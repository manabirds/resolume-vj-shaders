/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Interlocking planetary gears and slotted titanium coolant fins surround an incandescent reactor core while an orbiting point light rakes razor specular glints across machined metal bevels.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uReactorEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28318 }
  ]
}*/
mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float gearSDF(vec2 p, float r, float teeth, float toothH) {
  float ang = atan(p.y, p.x);
  float d = length(p) - r;
  float tooth = cos(ang * teeth) * toothH;
  return d - tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float surge = pow(clamp(audioBass * 1.2, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  // Orbiting 3D point light source
  vec3 lightPos = vec3(1.2 * cos(t + uLightAngle), 1.2 * sin(t + uLightAngle), 1.5);
  
  // Core Reactor & Coolant fins
  float fin = cos(ang * 24.0 - t * 2.0);
  float finMask = smoothstep(0.28, 0.42, r) * smoothstep(0.48, 0.44, r);
  
  // Outer Sun Gear & Planetary gear ring
  vec2 gearUV1 = rot2D(t * 0.8) * uv;
  float g1 = gearSDF(gearUV1, 0.62, 32.0, 0.02);
  
  vec2 gearUV2 = rot2D(-t * 1.2) * (uv - vec2(0.28 * cos(t), 0.28 * sin(t)));
  float g2 = gearSDF(gearUV2, 0.22, 16.0, 0.018);
  
  // Combine 2.5D surface height
  float h = 0.0;
  h += smoothstep(0.01, 0.0, g1) * 0.4;
  h += smoothstep(0.01, 0.0, g2) * 0.35;
  h += finMask * (fin * 0.5 + 0.5) * 0.3;
  h -= smoothstep(0.24, 0.0, r) * 0.25; // Center plasma cavity
  
  // Analytical Normal Estimation
  vec2 eps = vec2(0.005, 0.0);
  float hR = smoothstep(0.01, 0.0, gearSDF(gearUV1 + eps.xy, 0.62, 32.0, 0.02)) * 0.4;
  float hU = smoothstep(0.01, 0.0, gearSDF(gearUV1 + eps.yx, 0.62, 32.0, 0.02)) * 0.4;
  vec3 norm = normalize(vec3((h - hR) * 20.0, (h - hU) * 20.0, 1.0));
  
  // Shading
  vec3 p3D = vec3(uv, h);
  vec3 lDir = normalize(lightPos - p3D);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(norm, hDir), 0.0), 32.0);
  float rim = pow(1.0 - max(dot(vDir, norm), 0.0), 2.5);
  
  // Core incandescent plasma
  float plasma = exp(-r * 8.5) * (1.5 + surge * 3.0) * uReactorEnergy;
  vec3 coreCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.2, 0.95, 1.0), exp(-r * 18.0));
  
  // Machined Titanium & Neon edge coloring
  vec3 metalCol = vec3(0.15, 0.18, 0.22) * diff + vec3(0.8, 0.9, 1.0) * spec * 0.8;
  vec3 neonRim = vec3(0.0, 0.85, 1.0) * rim * 1.2 * uGlow;
  
  vec3 col = metalCol + neonRim + coreCol * plasma;
  
  // Tonemapping
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
