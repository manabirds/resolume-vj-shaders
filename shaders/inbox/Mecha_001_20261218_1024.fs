/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
float gearSDF(vec2 p, float r, float teeth, float t) {
  float angle = atan(p.y, p.x) + t;
  float d = length(p) - r;
  float cog = sin(angle * teeth) * 0.035;
  return d - cog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  float d1 = abs(gearSDF(uv, coreRadius, gearTeeth, t)) - 0.015;
  float d2 = abs(gearSDF(uv, coreRadius * 0.68, floor(gearTeeth * 0.65), -t * 1.5)) - 0.012;
  float dRing = abs(length(uv) - coreRadius * 1.25) - 0.008;
  float coreBall = length(uv) - (0.16 + bass * 0.05);

  float shape = min(min(d1, d2), min(dRing, coreBall));
  vec2 eps = vec2(0.002, 0.0);
  vec3 n = normalize(vec3(
    shape - (abs(gearSDF(uv - eps.xy, coreRadius, gearTeeth, t)) - 0.015),
    shape - (abs(gearSDF(uv - eps.yx, coreRadius, gearTeeth, t)) - 0.015),
    0.04
  ));

  vec3 lightDir = normalize(vec3(cos(t * 2.0), sin(t * 2.0), 0.7));
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * specularBoost;
  float rim = 1.0 - clamp(abs(shape * 80.0), 0.0, 1.0);

  vec3 baseColor = mix(vec3(0.1, 0.8, 1.0), vec3(1.0, 0.2, 0.5), hueShift);
  vec3 col = baseColor * rim * laserGlow + vec3(1.0) * spec;

  float coreEnergy = exp(-length(uv) * (6.0 - bass * 2.5)) * (1.5 + bass);
  col += vec3(0.2, 0.9, 1.0) * coreEnergy * laserGlow;

  float reticle = exp(-abs(uv.x) * 200.0) * step(abs(uv.y), coreRadius * 1.3);
  reticle += exp(-abs(uv.y) * 200.0) * step(abs(uv.x), coreRadius * 1.3);
  col += vec3(0.4, 0.9, 1.0) * reticle * 0.7;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
