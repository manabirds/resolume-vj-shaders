/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.6, "MAX": 2.5 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "trussCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0);
  float t = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Sliding interlocking heavy gates
  float slide = sin(t) * 0.25;
  vec2 pSym = vec2(abs(uv.x), uv.y);

  // Heavy monolith slab geometry
  vec2 pSlab = pSym - vec2(gateWidth * 0.5 + slide, 0.0);
  float dMonolith = boxSDF(pSlab, vec2(0.45, 1.2));

  // Diagonal structural trusses
  vec2 pTruss = pSym;
  float trussRow = floor((pTruss.y + 1.0) * (trussCount * 0.5));
  float dDiag = abs(abs(fract(pTruss.y * trussCount) - 0.5) - abs(fract(pTruss.x * trussCount) - 0.5)) - 0.03;
  float dGate = min(dMonolith, max(dMonolith - 0.1, dDiag));

  // 2.5D normal reconstruction
  vec2 eps = vec2(0.005, 0.0);
  float nx = boxSDF(pSym + eps.xy - vec2(gateWidth * 0.5 + slide, 0.0), vec2(0.45, 1.2)) -
             boxSDF(pSym - eps.xy - vec2(gateWidth * 0.5 + slide, 0.0), vec2(0.45, 1.2));
  float ny = boxSDF(pSym + eps.yx - vec2(gateWidth * 0.5 + slide, 0.0), vec2(0.45, 1.2)) -
             boxSDF(pSym - eps.yx - vec2(gateWidth * 0.5 + slide, 0.0), vec2(0.45, 1.2));
  vec3 norm = normalize(vec3(nx, ny, 0.05));

  // Industrial point light orbiting in 3D
  vec3 lightPos = vec3(sin(t) * 0.8, cos(t) * 0.5, 0.6);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfDir), 0.0), 32.0) * specularIntensity;

  // Metal gunmetal shading
  vec3 steelCol = mix(vec3(0.04, 0.05, 0.06), vec3(0.35, 0.38, 0.42), diff) + spec;
  vec3 col = steelCol * step(dGate, 0.0);

  // Laser slit beam through gate center & rim light
  float slit = abs(uv.x) - (0.015 + 0.01 * sin(t * 2.0));
  float laserGlow = (0.01 / (abs(slit) + 0.005)) * (1.0 + beat * 0.8);
  float rim = smoothstep(0.04, 0.0, abs(dGate)) * neonGlow;

  vec3 accentLaser = laserColor.rgb;
  col += accentLaser * laserGlow * 0.9;
  col += accentLaser * rim * 1.2;

  // Soft clamp
  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
