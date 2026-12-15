/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Detail Sci-Fi Reactor Core and Interlocking Gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.15, "MAX": 0.7 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaSurge", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "reticleSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float rIn, float rOut, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float d = length(p);
  float tooth = cos(a * teeth) * 0.035;
  return abs(d - (rIn + rOut) * 0.5) - (rOut - rIn) * 0.5 + tooth;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float d = length(uv);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + 0.6 * audioBass);

  vec2 lightPos = vec2(cos(ang * 2.0) * 0.5, sin(ang * 2.0) * 0.5);
  vec3 lightDir = normalize(vec3(lightPos - uv, 0.4));

  float g1 = sdGear(uv, 0.50, 0.62, floor(gearTeeth), ang);
  float g2 = sdGear(uv, 0.32, 0.44, floor(gearTeeth * 0.75), -ang * 1.33);
  float g3 = sdGear(uv, 0.18, 0.26, floor(gearTeeth * 0.5), ang * 2.0);

  float gearSDF = min(min(g1, g2), g3);
  float eps = 0.003;
  vec2 grad = vec2(
    sdGear(uv + vec2(eps, 0.0), 0.50, 0.62, floor(gearTeeth), ang) - sdGear(uv - vec2(eps, 0.0), 0.50, 0.62, floor(gearTeeth), ang),
    sdGear(uv + vec2(0.0, eps), 0.50, 0.62, floor(gearTeeth), ang) - sdGear(uv - vec2(0.0, eps), 0.50, 0.62, floor(gearTeeth), ang)
  );
  vec3 n = normalize(vec3(-grad, eps * 1.5));
  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);
  float spec = pow(clamp(dot(n, halfV), 0.0, 1.0), 1.0 / metallicRoughness) * 2.5;

  float gearMask = smoothstep(0.008, 0.0, gearSDF);
  vec3 metalCol = vec3(0.2, 0.24, 0.28) * diff + vec3(0.9, 0.95, 1.0) * spec;

  float coreMask = smoothstep(coreRadius * 0.45, 0.0, d);
  float coreRing = smoothstep(0.015, 0.0, abs(d - coreRadius * 0.45));
  float plasma = sin(atan(uv.y, uv.x) * 6.0 + ang * 4.0 + sin(d * 20.0 - ang * 8.0));
  vec3 plasmaCol = coreColor.rgb * (1.2 + 0.6 * plasma + beat * 2.0 * plasmaSurge);

  float sweep = fract(atan(uv.y, uv.x) / 6.2831853 + ang * reticleSpeed * 0.5);
  float sweepBeam = exp(-sweep * 16.0) * smoothstep(0.75, 0.2, d);

  float reticle = abs(uv.x) < 0.002 || abs(uv.y) < 0.002 ? smoothstep(0.65, 0.1, d) : 0.0;
  reticle += smoothstep(0.004, 0.0, abs(d - 0.72));

  vec3 col = metalCol * gearMask;
  col += plasmaCol * (coreMask * 2.0 + coreRing * 1.5 + sweepBeam * 1.2) * glowIntensity;
  col += vec3(0.0, 0.8, 1.0) * reticle * 1.4 * glowIntensity;
  col += coreColor.rgb * exp(-d * 4.0) * (0.5 + beat * 0.8);

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
