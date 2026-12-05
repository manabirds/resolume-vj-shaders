/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha & Reactor Core with 2.5D metallic normal lighting.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.5 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapGear(vec2 p, float r, float teeth, float speedMult, float t) {
  float ang = atan(p.y, p.x) + t * speedMult;
  float d = length(p) - r;
  float tooth = sin(ang * teeth) * 0.035 * gearComplexity;
  return d + tooth;
}

float sceneSDF(vec2 p, float t) {
  vec2 cp = p / coreRadius;
  float d1 = abs(mapGear(cp, 0.65, 16.0, 0.5, t)) - 0.04;
  float d2 = abs(mapGear(cp, 0.88, 24.0, -0.35, t)) - 0.035;
  float d3 = abs(length(cp) - 0.42) - 0.025;
  float blades = abs(sin(atan(cp.y, cp.x) * 6.0 + t * 1.5)) * 0.08;
  float dCore = length(cp) - 0.28 + blades * step(0.18, length(cp));
  return min(min(d1, d2), min(d3, dCore));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  float d = sceneSDF(uv, t);
  
  // Calculate 2.5D normal via gradient
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    sceneSDF(uv + eps.xy, t) - sceneSDF(uv - eps.xy, t),
    sceneSDF(uv + eps.yx, t) - sceneSDF(uv - eps.yx, t),
    0.04
  ));
  
  // Dynamic 3D Point Light
  float lAng = t * lightOrbitSpeed;
  vec3 lightPos = vec3(cos(lAng) * 0.7, sin(lAng) * 0.7, 0.45);
  vec3 fragPos = vec3(uv, 0.0);
  vec3 lDir = normalize(lightPos - fragPos);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  // Shading components
  float diff = clamp(dot(n, lDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, hDir), 0.0, 1.0), 32.0) * specularPower;
  float rim = pow(1.0 - clamp(dot(n, vDir), 0.0, 1.0), 3.0);
  
  // Base Mech Metallic Tone
  vec3 mechBase = vec3(0.08, 0.11, 0.15);
  vec3 mechCol = (mechBase * 0.4 + diff * 0.6 + spec * 0.9) + rim * vec3(0.2, 0.6, 0.9);
  float solidMask = smoothstep(0.015, -0.005, d);
  
  // Glowing Plasma Reactor Energy & Rings
  float rLen = length(uv / coreRadius);
  float pulse = sin(t * 4.0 - rLen * 10.0) * 0.5 + 0.5;
  float energyGlow = 0.012 / (abs(d) + 0.015) * (0.8 + pulseIntensity * pulse);
  float coreGlow = 0.03 / (rLen * rLen * 6.0 + 0.04) * (1.0 + pulseIntensity * pulse * 0.6);
  
  // Rotating reticle target lines
  float reticleAng = atan(uv.y, uv.x) - t * 0.8;
  float reticleCross = smoothstep(0.02, 0.0, abs(sin(reticleAng * 2.0))) * smoothstep(0.7, 0.2, rLen) * step(0.15, rLen);
  
  // Color Palettes
  vec3 neonCyan = hsv2rgb(vec3(fract(0.55 + hueShift), 0.85, 1.0));
  vec3 plasmaAmber = hsv2rgb(vec3(fract(0.08 + hueShift), 0.95, 1.0));
  vec3 ringCol = mix(neonCyan, plasmaAmber, clamp(rLen * 1.2 - 0.2, 0.0, 1.0));
  
  vec3 finalColor = vec3(0.02, 0.025, 0.04) * (1.0 - rLen * 0.5); // Deep background
  finalColor += solidMask * mechCol;
  finalColor += energyGlow * ringCol * plasmaGlow;
  finalColor += coreGlow * neonCyan * plasmaGlow * 1.2;
  finalColor += reticleCross * plasmaAmber * 0.6 * plasmaGlow;
  
  // Tone-map & Soft Compress
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  finalColor = clamp(finalColor, 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, 1.0);
}