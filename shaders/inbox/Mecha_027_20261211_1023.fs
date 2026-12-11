/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float speedMult, float tLoop) {
  float a = atan(p.y, p.x) + tLoop * speedMult;
  float d = length(p) - r;
  float tooth = sin(a * teeth) * 0.035;
  return d + tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  float g1 = abs(sdGear(uv, 0.42, gearDensity, 1.0, tLoop)) - 0.025;
  float g2 = abs(sdGear(uv, 0.62, gearDensity * 1.5, -0.66, tLoop)) - 0.022;
  float gearMask = min(g1, g2);

  vec2 eps = vec2(0.003, 0.0);
  float dC = gearMask;
  float dX = min(abs(sdGear(uv + eps.xy, 0.42, gearDensity, 1.0, tLoop)) - 0.025, abs(sdGear(uv + eps.xy, 0.62, gearDensity * 1.5, -0.66, tLoop)) - 0.022);
  float dY = min(abs(sdGear(uv + eps.yx, 0.42, gearDensity, 1.0, tLoop)) - 0.025, abs(sdGear(uv + eps.yx, 0.62, gearDensity * 1.5, -0.66, tLoop)) - 0.022);
  vec3 normal = normalize(vec3((dX - dC) / eps.x, (dY - dC) / eps.x, 0.25));

  vec3 lightPos = vec3(cos(tLoop) * 0.7, sin(tLoop) * 0.7, 0.6);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfV), 0.0), metallicRoughness);
  float rim = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

  float gearSolid = smoothstep(0.02, 0.0, gearMask);
  vec3 metalCol = vec3(0.2, 0.25, 0.3) * diff + vec3(0.85, 0.95, 1.0) * spec * 1.2 + primaryColor.rgb * rim * 1.5;

  float ringPulse = coreRadius + beatPulse * 0.06;
  float coreDist = abs(r - ringPulse);
  float coreGlow = (0.015 / (coreDist + 0.015)) * glowIntensity;
  float plasmaRing = smoothstep(0.04, 0.0, abs(r - (ringPulse + 0.12)));
  float spokes = pow(abs(cos(ang * 4.0 - tLoop * 2.0)), 12.0) * smoothstep(0.7, 0.2, r);

  vec3 coreColor = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(tLoop + r * 10.0));
  coreColor = hsv2rgb(vec3(fract(hueShift + 0.1 * sin(tLoop)), 0.8, 1.0));

  vec3 col = vec3(0.02, 0.025, 0.04);
  col += gearSolid * metalCol;
  col += coreGlow * coreColor;
  col += plasmaRing * secondaryColor.rgb * (1.0 + beatPulse);
  col += spokes * primaryColor.rgb * 0.8;

  float laserReticle = smoothstep(0.003, 0.0, abs(uv.x * uv.y)) * smoothstep(0.8, 0.1, r) * 0.4;
  col += vec3(laserReticle);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
