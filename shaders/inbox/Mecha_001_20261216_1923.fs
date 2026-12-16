/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Detail Sci-Fi Reactor Core with Metallic Shading",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.8, 0.85, 0.95, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float h) {
  float a = atan(p.y, p.x);
  float rad = length(p);
  float tooth = cos(a * teeth) * h;
  return rad - (r + tooth);
}

float sdCross(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return min(max(d.x, d.y), 0.0) + length(max(d, 0.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float loopAng = loopProg * 6.2831853;
  
  float rad = length(uv);
  float ang = atan(uv.y, uv.x);
  
  // 2.5D Normal lighting setup
  vec3 lightPos = vec3(cos(loopAng) * 0.6, sin(loopAng) * 0.6, 0.8);
  
  // Interlocking gears
  mat2 rot1 = mat2(cos(loopAng), -sin(loopAng), sin(loopAng), cos(loopAng));
  mat2 rot2 = mat2(cos(-loopAng * 0.8), -sin(-loopAng * 0.8), sin(-loopAng * 0.8), cos(-loopAng * 0.8));
  
  vec2 uv1 = rot1 * uv;
  vec2 uv2 = rot2 * uv;
  
  float g1 = abs(sdGear(uv1, coreRadius + 0.22, gearTeeth, 0.035)) - 0.025;
  float g2 = abs(sdGear(uv2, coreRadius + 0.38, gearTeeth * 1.5, 0.025)) - 0.03;
  float spokes = abs(sdCross(uv1, vec2(coreRadius + 0.25, 0.015))) - 0.005;
  
  float metalMask = min(min(g1, g2), spokes);
  
  // Height field derivative for normal vector
  float eps = 0.005;
  float hx = (abs(sdGear(rot1 * (uv + vec2(eps, 0.0)), coreRadius + 0.22, gearTeeth, 0.035)) -
              abs(sdGear(rot1 * (uv - vec2(eps, 0.0)), coreRadius + 0.22, gearTeeth, 0.035)));
  float hy = (abs(sdGear(rot1 * (uv + vec2(0.0, eps)), coreRadius + 0.22, gearTeeth, 0.035)) -
              abs(sdGear(rot1 * (uv - vec2(0.0, eps)), coreRadius + 0.22, gearTeeth, 0.035)));
  vec3 norm = normalize(vec3(-hx, -hy, eps * 12.0));
  
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(norm, lDir), 0.0);
  vec3 halfV = normalize(lDir + viewDir);
  float spec = pow(max(dot(norm, halfV), 0.0), specularGloss);
  
  vec3 baseMetal = metalColor.rgb * (diff * 0.7 + 0.2) + vec3(spec * 0.9);
  float metalCut = smoothstep(0.01, -0.01, metalMask);
  
  // Plasma Core
  float coreDist = rad - (coreRadius + beat * 0.08);
  float coreBeam = 0.015 / (abs(coreDist) + 0.015);
  float plasmaTurb = sin(ang * 8.0 + loopAng * 3.0) * 0.04 + cos(ang * 12.0 - loopAng * 2.0) * 0.02;
  float innerCore = smoothstep(coreRadius * 0.85, 0.0, rad + plasmaTurb);
  
  vec3 cCol = coreColor.rgb;
  if (hueShift > 0.01) {
    cCol = mix(cCol, cCol.gbr, hueShift);
  }
  
  vec3 finalCol = mix(vec3(0.02, 0.03, 0.05), baseMetal, metalCut);
  finalCol += cCol * (coreBeam * 1.2 + innerCore * 2.0) * (0.8 + beat * 0.6) * glowIntensity;
  
  // Concentric reticle ticks
  float ticks = abs(sin(ang * 36.0)) * step(coreRadius + 0.12, rad) * step(rad, coreRadius + 0.16);
  finalCol += cCol * ticks * 0.6;
  
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.35;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
