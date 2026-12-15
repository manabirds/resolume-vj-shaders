/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha Reactor Core Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mechaGearSDF(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p) - r;
  float tooth = cos(a * teeth) * 0.035;
  return d - tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.7 + 0.5 * audioBass);

  // Orbiting 3D point light
  vec3 lightPos = vec3(cos(loopAngle) * 0.7, sin(loopAngle) * 0.7, 0.6);
  vec3 eyePos = vec3(0.0, 0.0, 1.5);

  vec3 col = vec3(0.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Gear 1 (Clockwise outer gear)
  float g1 = mechaGearSDF(uv, coreRadius + 0.18, gearTeeth, loopAngle);
  float g1Rim = smoothstep(0.02, 0.0, abs(g1));

  // Gear 2 (Counter-clockwise inner gear)
  float g2 = mechaGearSDF(uv, coreRadius + 0.08, gearTeeth * 0.75, -loopAngle * 1.3);
  float g2Rim = smoothstep(0.015, 0.0, abs(g2));

  // Analytical normal calculation for 2.5D metallic shading
  vec2 eps = vec2(0.003, 0.0);
  float dCenter = mechaGearSDF(uv, coreRadius + 0.18, gearTeeth, loopAngle);
  vec3 n = normalize(vec3(
    mechaGearSDF(uv + eps.xy, coreRadius + 0.18, gearTeeth, loopAngle) - dCenter,
    mechaGearSDF(uv + eps.yx, coreRadius + 0.18, gearTeeth, loopAngle) - dCenter,
    0.04
  ));

  vec3 surfacePos = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - surfacePos);
  vec3 viewDir = normalize(eyePos - surfacePos);
  vec3 halfVec = normalize(lightDir + viewDir);
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfVec), 0.0), specularPower);
  vec3 metalCol = vec3(0.2, 0.28, 0.35) * diff + vec3(0.85, 0.95, 1.0) * spec;

  // Glowing Central Plasma Reactor Ring
  float ring = abs(r - coreRadius);
  float plasmaGlow = (0.012 * (1.0 + beatPulse * 0.7)) / (ring + 0.003);
  vec3 coreCol = hsv2rgb(vec3(fract(0.52 + hueShift), 0.9, 1.0));
  vec3 orangePulse = hsv2rgb(vec3(fract(0.08 + hueShift), 0.95, 1.0));

  // Turbine Blades in Core
  float blades = abs(sin(a * 6.0 + loopAngle * 2.0));
  float bladeMask = step(r, coreRadius - 0.02) * step(coreRadius * 0.35, r);
  float innerTurbine = bladeMask * pow(blades, 8.0) * 1.5;

  // Reticle Crosshairs
  float reticle = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y))) * step(r, coreRadius + 0.35) * step(coreRadius + 0.1, r);

  col += (g1Rim + g2Rim) * metalCol * 1.5;
  col += coreCol * plasmaGlow * glowIntensity;
  col += orangePulse * innerTurbine * (1.0 + beatPulse * 0.8);
  col += coreCol * reticle * 0.8;

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
