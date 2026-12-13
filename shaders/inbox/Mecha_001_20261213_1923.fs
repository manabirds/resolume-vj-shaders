/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.035;
  return abs(d - (r + tooth)) - 0.025;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed / 8.0) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.15 + audioBass * 0.2;

  float dist = length(uv);
  float angle = atan(uv.y, uv.x);

  // Orbiting point light
  vec3 lightPos = vec3(cos(loopAngle) * 0.5, sin(loopAngle) * 0.5, 0.45);
  vec3 p3 = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - p3);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  // Interlocking mechanical gears
  float g1 = sdGear(uv, coreRadius + 0.15, gearTeeth, loopAngle * 1.0);
  float g2 = sdGear(uv, coreRadius + 0.28, gearTeeth * 1.5, -loopAngle * 0.7);
  float g3 = sdGear(uv, coreRadius + 0.40, gearTeeth * 2.0, loopAngle * 0.4);
  float mechSDF = min(g1, min(g2, g3));

  // 2.5D normal & specular lighting
  vec2 eps = vec2(0.003, 0.0);
  float dC = mechSDF;
  float dX = sdGear(uv + eps.xy, coreRadius + 0.15, gearTeeth, loopAngle) - dC;
  float dY = sdGear(uv + eps.yx, coreRadius + 0.15, gearTeeth, loopAngle) - dC;
  vec3 n = normalize(vec3(-dX, -dY, metallicRoughness));
  float diff = max(dot(n, lightDir), 0.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(n, halfVec), 0.0), 32.0);

  vec3 metal = vec3(0.18, 0.2, 0.24) * diff + vec3(0.8, 0.9, 1.0) * spec;
  float gearMask = smoothstep(0.015, 0.0, mechSDF);

  // Reactor core plasma & laser reticle
  float coreEdge = abs(dist - (coreRadius + beatPulse));
  float coreGlow = 0.018 / (coreEdge + 0.015) * plasmaGlow;
  float blades = sin(angle * 8.0 + loopAngle * 2.0) * 0.5 + 0.5;
  float turbine = smoothstep(0.4, 0.6, blades) * smoothstep(coreRadius + 0.05, coreRadius - 0.05, dist);

  // Sweep scanner
  float sweep = max(0.0, cos(angle - loopAngle * 1.5));
  sweep = pow(sweep, 16.0) * smoothstep(0.6, 0.0, dist);

  vec3 baseNeon = neonColor.rgb;
  vec3 tint = hsv2rgb(vec3(fract(hueShift + angle * 0.05), 0.75, 1.0));
  vec3 finalColor = metal * gearMask;
  finalColor += baseNeon * coreGlow * (turbine * 0.8 + 0.6);
  finalColor += tint * sweep * 1.2;
  finalColor += vec3(1.0, 0.4, 0.1) * (0.008 / (abs(dist - (coreRadius * 0.4)) + 0.01)) * plasmaGlow;

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
