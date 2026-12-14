/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-tech Sci-Fi Mecha Reactor Core Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserReticle", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + 0.35 * audioBass);

  // Orbiting light for 2.5D metallic normals
  vec3 lightPos = vec3(0.5 * cos(loopT), 0.5 * sin(loopT), 0.6);

  // Counter-rotating gear rings
  float gear1Dist = abs(r - (coreRadius + 0.12));
  float teeth1 = cos(a * gearTeeth + loopT * 2.0);
  float gear1SDF = gear1Dist - 0.035 - 0.02 * smoothstep(0.2, 0.8, teeth1);

  float gear2Dist = abs(r - (coreRadius + 0.24));
  float teeth2 = cos(a * (gearTeeth * 0.75) - loopT * 1.5);
  float gear2SDF = gear2Dist - 0.028 - 0.018 * smoothstep(0.2, 0.8, teeth2);

  // Turbine blades inner
  float turbine = sin(a * 8.0 + loopT * 4.0);
  float turbineRing = smoothstep(0.04, 0.0, abs(r - coreRadius * 0.65)) * smoothstep(-0.2, 0.2, turbine);

  // Height map for analytical normal
  float h = 0.0;
  h += smoothstep(0.02, 0.0, gear1SDF) * 0.4;
  h += smoothstep(0.02, 0.0, gear2SDF) * 0.35;
  h += turbineRing * 0.25;

  vec2 dH = vec2(dFdx(h), dFdy(h)) * 12.0;
  vec3 norm = normalize(vec3(-dH, 1.0));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.2));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfVec), 0.0), specularPower) * (0.8 + 0.6 * audioHigh);
  float rim = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);

  vec3 baseMat = vec3(0.18, 0.22, 0.26) * (diff + 0.15) + vec3(0.8, 0.9, 1.0) * spec;
  vec3 neonBase = hsv2rgb(vec3(fract(neonColor.r + hueShift), 0.85, 1.0));
  baseMat += neonBase * (rim * 1.5);

  // Glowing reactor plasma core
  float coreGlow = (0.015 / (abs(r - coreRadius * (1.0 + beatPulse * 0.3)) + 0.008)) * glowIntensity;
  float centerCore = smoothstep(coreRadius * 0.5, 0.0, r) * (1.2 + beatPulse * 1.8);
  vec3 coreCol = mix(neonBase, vec3(1.0, 0.95, 0.8), centerCore * 0.6) * (coreGlow + centerCore);

  // Sweeping laser reticle
  float sweepAng = mod(a - loopT * 3.0, 6.2831853);
  float sweep = smoothstep(0.6, 0.0, sweepAng) * smoothstep(coreRadius + 0.3, coreRadius, r) * laserReticle;
  vec2 gridUV = abs(fract(uv * 12.0) - 0.5);
  float crossGrid = smoothstep(0.03, 0.0, min(gridUV.x, gridUV.y)) * smoothstep(0.5, 0.2, r) * 0.2;

  vec3 finalCol = baseMat * smoothstep(0.05, 0.01, min(gear1SDF, gear2SDF)) + coreCol + neonBase * sweep + vec3(0.4, 0.8, 1.0) * crossGrid;
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
