/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.15, "MAX": 0.7 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 30.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  // Outer counter-rotating toothed gear
  float teeth = sin(phi * gearTeeth + t * 2.0) * 0.025;
  float gear1SDF = abs(r - (coreRadius + 0.2 + teeth)) - 0.025;
  float gear1 = smoothstep(0.008, 0.0, gear1SDF);
  
  // Inner reverse-spinning turbine blades
  float blades = sin(phi * 8.0 - t * 3.0);
  float turbineRing = smoothstep(0.01, 0.0, abs(r - coreRadius) - 0.04 * abs(blades));
  
  // Central high-energy plasma core ring
  float plasmaPulse = 1.0 + audioBass * 0.5 + 0.1 * sin(t * 4.0);
  float coreBeam = 0.015 / (abs(r - (coreRadius * 0.5 * plasmaPulse)) + 0.008);
  
  // Sweeping laser reticle crosshair
  float reticle = exp(-abs(uv.x) * 45.0) * step(r, coreRadius + 0.25) +
                  exp(-abs(uv.y) * 45.0) * step(r, coreRadius + 0.25);
                  
  // 2.5D SDF Normal computation for metallic surfaces
  vec3 n = normalize(vec3(cos(phi) * (r - coreRadius), sin(phi) * (r - coreRadius), 0.12));
  vec3 lightDir = normalize(vec3(tCirc.x * 0.7, tCirc.y * 0.7, 0.8));
  vec3 halfVec = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(n, halfVec), 0.0), specularPower);
  
  // Base gunmetal mech shading
  vec3 metal = vec3(0.2, 0.24, 0.28) * (max(dot(n, lightDir), 0.0) + 0.25) + vec3(spec * 0.75);
  col += (gear1 + turbineRing) * metal;
  
  // Cyan / Orange energy accents
  vec3 energyColor = 0.5 + 0.5 * cos(vec3(0.0, 1.8, 3.6) + phi * 0.5 + hueShift * 6.28);
  col += energyColor * coreBeam * rimGlow;
  col += vec3(0.0, 0.85, 1.0) * reticle * 0.6 * (1.0 + audioHigh);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
