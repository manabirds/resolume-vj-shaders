/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.9 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float gateSlide = sin(t) * 0.15 + gateOpening;
  vec2 p = uv;

  float pillars = abs(mod(p.x * pillarCount + 0.5, 1.0) - 0.5) - 0.12;
  float truss = abs(abs(p.x * 2.0) - abs(p.y * 2.0)) - 0.03;
  float gateL = p.x + gateSlide;
  float gateR = -p.x + gateSlide;

  float structure = min(pillars, truss);
  float maskGate = step(0.0, gateL) * step(0.0, gateR);

  vec3 n = normalize(vec3(dFdx(structure) * 30.0, dFdy(structure) * 30.0, 1.0));
  vec3 lightDir = normalize(vec3(cos(t * 2.0) * 0.8, 0.6, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 hVec = normalize(lightDir + viewDir);

  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, hVec), 0.0), 16.0) * specularIntensity;
  vec3 metalCol = vec3(0.12, 0.14, 0.16) * diff + vec3(0.7, 0.75, 0.8) * spec;

  float beamY = sin(t * 3.0) * 0.4;
  float laserBeam = smoothstep(0.02 + beatPulse * 0.02, 0.0, abs(uv.y - beamY));
  float laserGrid = smoothstep(0.015, 0.0, abs(pillars)) + smoothstep(0.015, 0.0, abs(truss));

  vec3 aCol = accentColor.rgb;
  if (hueShift > 0.0) aCol = mix(aCol, aCol.gbr, hueShift);

  vec3 finalCol = metalCol * smoothstep(0.02, -0.02, structure) * maskGate;
  finalCol += aCol * (laserBeam * laserGlow * 1.5 + laserGrid * 0.4) * (1.0 + beatPulse * 0.8);
  finalCol = clamp(finalCol, 0.0, 1.0);

  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
