/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Architectural Brutalist Metal Gates with Specular Accents",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "monolithBevel", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  float slide = sin(t) * 0.18 + beat * 0.08;
  
  // Monolith pillar coordinates
  vec2 pLeft = uv - vec2(-gateOpening - slide, 0.0);
  vec2 pRight = uv - vec2(gateOpening + slide, 0.0);
  
  float dLeft = sdBox(pLeft, vec2(0.3, 0.8)) - monolithBevel;
  float dRight = sdBox(pRight, vec2(0.3, 0.8)) - monolithBevel;
  float dGates = min(dLeft, dRight);
  
  // Surface normal estimation for brushed steel
  float eps = 0.006;
  float nx = (sdBox(uv + vec2(eps, 0.0) - vec2(-gateOpening - slide, 0.0), vec2(0.3, 0.8)) -
              sdBox(uv - vec2(eps, 0.0) - vec2(-gateOpening - slide, 0.0), vec2(0.3, 0.8)));
  float ny = (sdBox(uv + vec2(0.0, eps) - vec2(-gateOpening - slide, 0.0), vec2(0.3, 0.8)) -
              sdBox(uv - vec2(0.0, eps) - vec2(-gateOpening - slide, 0.0), vec2(0.3, 0.8)));
  vec3 norm = normalize(vec3(nx, ny, eps * 10.0));
  
  vec3 lightPos = vec3(cos(t) * 0.8, 0.5, 0.7);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(norm, hDir), 0.0), specularPower);
  
  // Brushed metal grooved texture
  float grooves = sin(uv.y * 120.0) * 0.05 + cos(uv.x * 60.0) * 0.03;
  vec3 steelCol = vec3(0.18, 0.20, 0.22) * (diff + grooves + 0.25) + vec3(spec * 0.85);
  float metalMask = smoothstep(0.01, -0.01, dGates);
  
  // Center laser slit
  float laserSlit = abs(uv.x);
  float laserBeam = 0.008 / (laserSlit + 0.008);
  
  vec3 aCol = accentColor.rgb;
  if (hueShift > 0.01) {
    aCol = mix(aCol, aCol.brg, hueShift);
  }
  
  vec3 bgCol = vec3(0.03, 0.04, 0.05) + vec3(0.08) * smoothstep(0.8, 0.0, abs(uv.y));
  vec3 finalCol = mix(bgCol, steelCol, metalMask);
  
  // Rhythmic seam lasers and rim lighting
  float seamGlow = smoothstep(0.08, 0.0, abs(dGates)) * 0.6;
  finalCol += aCol * (seamGlow + laserBeam * (0.8 + beat * 0.5)) * laserGlow;
  
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.3;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
