/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-Fi Mecha Reactor Core & Turbine Gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallicSpecular", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float gearSDF(vec2 p, float r, float teeth, float toothDepth) {
  float angle = atan(p.y, p.x);
  float d = length(p) - r;
  float tooth = sin(angle * teeth) * toothDepth;
  return d - tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tCirc = vec2(cos(loopTau), sin(loopTau));
  float bassKick = pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.4;

  // Orbiting 3D light vector
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 0.7));

  // Counter-rotating gear elements
  mat2 rotCW = mat2(cos(loopTau * 0.5), -sin(loopTau * 0.5), sin(loopTau * 0.5), cos(loopTau * 0.5));
  mat2 rotCCW = mat2(cos(-loopTau * 0.7), -sin(-loopTau * 0.7), sin(-loopTau * 0.7), cos(-loopTau * 0.7));

  vec2 p1 = rotCW * uv;
  vec2 p2 = rotCCW * uv;

  float outerGear = abs(gearSDF(p1, 0.42, floor(gearTeeth), 0.025)) - 0.015;
  float innerGear = abs(gearSDF(p2, 0.28, floor(gearTeeth * 0.75), 0.018)) - 0.012;
  float gearUnion = min(outerGear, innerGear);

  // 2.5D SDF Normal computation
  vec2 eps = vec2(0.003, 0.0);
  float g1 = min(gearSDF(rotCW * (uv + eps.xy), 0.42, floor(gearTeeth), 0.025),
                 gearSDF(rotCCW * (uv + eps.xy), 0.28, floor(gearTeeth * 0.75), 0.018));
  float g2 = min(gearSDF(rotCW * (uv - eps.xy), 0.42, floor(gearTeeth), 0.025),
                 gearSDF(rotCCW * (uv - eps.xy), 0.28, floor(gearTeeth * 0.75), 0.018));
  float g3 = min(gearSDF(rotCW * (uv + eps.yx), 0.42, floor(gearTeeth), 0.025),
                 gearSDF(rotCCW * (uv + eps.yx), 0.28, floor(gearTeeth * 0.75), 0.018));
  float g4 = min(gearSDF(rotCW * (uv - eps.yx), 0.42, floor(gearTeeth), 0.025),
                 gearSDF(rotCCW * (uv - eps.yx), 0.28, floor(gearTeeth * 0.75), 0.018));
  vec3 norm = normalize(vec3(g1 - g2, g3 - g4, 0.025));

  // Specular & Diffuse shading
  float diff = max(0.0, dot(norm, lightDir));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(0.0, dot(norm, halfVec)), 28.0) * metallicSpecular;

  float mask = smoothstep(0.01, -0.01, gearUnion);
  vec3 metalCol = vec3(0.12, 0.14, 0.18) + vec3(0.8, 0.85, 0.95) * spec * 1.5 + primaryColor.rgb * diff * 0.5;
  vec3 col = metalCol * mask;

  // Glowing Central Plasma Core
  float coreR = length(uv);
  float coreGlow = (0.018 / (coreR + 0.02)) * (1.0 + bassKick * 2.0);
  col += accentColor.rgb * coreGlow * smoothstep(0.35, 0.0, coreR);
  col += vec3(1.0, 1.0, 1.0) * pow(clamp(coreGlow * 0.2, 0.0, 1.0), 3.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
