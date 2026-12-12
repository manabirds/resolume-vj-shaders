/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber Reactor Core",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.15, "MAX": 0.8 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float rIn, float rOut, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.04;
  return abs(d - (rIn + rOut) * 0.5) - (rOut - rIn) * 0.5 + tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  vec3 n = normalize(vec3(uv * 2.0, max(0.01, 1.0 - r * 1.5)));

  vec3 lightPos = vec3(cos(t) * 0.8, sin(t) * 0.8, 1.2);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);

  float g1 = sdGear(uv, 0.48, 0.62, gearTeeth, t);
  float g2 = sdGear(uv, 0.64, 0.76, gearTeeth * 1.5, -t * 0.8);
  float g3 = sdGear(uv, 0.28, 0.38, 8.0, t * 1.4);

  float metalMask = smoothstep(0.015, -0.015, g1) + smoothstep(0.015, -0.015, g2) + smoothstep(0.015, -0.015, g3);
  metalMask = clamp(metalMask, 0.0, 1.0);

  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfVec), 0.0), metallicRoughness) * specularGain;
  vec3 metalCol = vec3(0.18, 0.22, 0.26) * diff + vec3(0.8, 0.85, 0.95) * spec;

  float coreGlow = smoothstep(coreRadius + pulse * 0.1, 0.02, r);
  float reticle = smoothstep(0.008, 0.0, abs(uv.x)) * smoothstep(0.6, 0.0, abs(uv.y)) +
                  smoothstep(0.008, 0.0, abs(uv.y)) * smoothstep(0.6, 0.0, abs(uv.x));
  reticle += smoothstep(0.01, 0.0, abs(length(uv) - 0.7));

  vec3 pCol = plasmaColor.rgb;
  if (hueShift > 0.001) {
    pCol = mix(pCol, pCol.gbr, sin(hueShift * 6.2831853) * 0.5 + 0.5);
  }

  vec3 finalCol = metalCol * metalMask;
  finalCol += pCol * (coreGlow * 1.4 + reticle * 0.8 + pulse * 0.4);
  finalCol += vec3(0.1, 0.3, 0.5) * smoothstep(1.0, 0.2, r) * 0.2;

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
