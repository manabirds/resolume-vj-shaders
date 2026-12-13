/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha & Reactor Core overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float toothDepth) {
  float a = atan(p.y, p.x);
  float d = length(p);
  float teethPattern = sin(a * teeth) * toothDepth;
  return d - (r + teethPattern);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float beatSync = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + audioBass * 0.4);
  float t = loop * 6.2831853;
  
  float dist = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Interlocking counter-rotating gear systems
  mat2 rot1 = mat2(cos(t), -sin(t), sin(t), cos(t));
  mat2 rot2 = mat2(cos(-t * 1.5), -sin(-t * 1.5), sin(-t * 1.5), cos(-t * 1.5));
  
  vec2 p1 = rot1 * uv;
  vec2 p2 = rot2 * uv;
  
  float gear1 = abs(sdGear(p1, coreRadius * 0.95, gearTeeth, 0.025)) - 0.015;
  float gear2 = abs(sdGear(p2, coreRadius * 0.65, gearTeeth * 0.75, 0.02)) - 0.012;
  float ringCore = abs(dist - coreRadius * 0.38) - 0.01;
  
  // Turbine blades in inner ring
  float blades = abs(sin(angle * 8.0 + t * 2.0)) * 0.04;
  float turbine = max(abs(dist - coreRadius * 0.25) - 0.05, -blades + 0.02);
  
  // Reticle HUD lock-on sweeps
  float hudSweep = smoothstep(0.015, 0.0, abs(sin(angle * 2.0 - t * 3.0))) * smoothstep(coreRadius * 1.25, coreRadius * 0.7, dist);
  
  float mechaShape = min(min(gear1, gear2), min(ringCore, turbine));
  
  // 2.5D SDF Normal computation for metallic shading
  float eps = 0.003;
  float dX = (sdGear(rot1 * (uv + vec2(eps, 0.0)), coreRadius * 0.95, gearTeeth, 0.025) - sdGear(rot1 * (uv - vec2(eps, 0.0)), coreRadius * 0.95, gearTeeth, 0.025));
  float dY = (sdGear(rot1 * (uv + vec2(0.0, eps)), coreRadius * 0.95, gearTeeth, 0.025) - sdGear(rot1 * (uv - vec2(0.0, eps)), coreRadius * 0.95, gearTeeth, 0.025));
  vec3 normal = normalize(vec3(dX, dY, eps * 4.0));
  
  // Orbiting 3D light
  vec3 lightPos = vec3(cos(t * 2.0) * 0.6, sin(t * 2.0) * 0.6, 0.5);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  
  float diff = clamp(dot(normal, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(normal, halfVec), 0.0, 1.0), 32.0 / metallicRoughness);
  
  // Base Colors
  vec3 baseAccent = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0)) * accentColor.rgb;
  vec3 gunmetal = vec3(0.25, 0.3, 0.35) * (diff + 0.2) + spec * vec3(0.8, 0.9, 1.0);
  
  // Combine element masks
  float metalMask = smoothstep(0.008, -0.008, mechaShape);
  float plasmaGlow = 0.006 / (abs(mechaShape) + 0.005) * glowIntensity;
  float corePlasma = smoothstep(coreRadius * 0.22, 0.0, dist) * (1.2 + beatSync * 2.0);
  
  vec3 finalColor = vec3(0.0);
  finalColor += metalMask * gunmetal;
  finalColor += plasmaGlow * baseAccent;
  finalColor += corePlasma * mix(baseAccent, vec3(1.0, 0.95, 0.8), 0.6);
  finalColor += hudSweep * baseAccent * 1.5;
  
  // Soft highlight compression & strict black background
  finalColor = finalColor / (1.0 + finalColor * 0.45);
  
  // Layer 3 strict alpha rule
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}
