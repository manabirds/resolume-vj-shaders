/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reactorCyan", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.3, "MAX": 2.2 }
  ]
}*/
float sdRingGear(vec2 p, float rIn, float rOut, float teeth, float rot) {
  float r = length(p);
  float a = atan(p.y, p.x) + rot;
  float tooth = sin(a * teeth) * 0.035;
  float ring = max(r - (rOut + tooth), (rIn - tooth) - r);
  return ring;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float teeth = floor(gearTeeth);
  float g1 = sdRingGear(uv, 0.55, 0.72, teeth, t);
  float g2 = sdRingGear(uv, 0.32, 0.45, teeth * 0.5, -t * 1.5);

  float gearSDF = min(g1, g2);
  vec2 eps = vec2(0.005, 0.0);
  vec3 n = normalize(vec3(
    min(sdRingGear(uv + eps.xy, 0.55, 0.72, teeth, t), sdRingGear(uv + eps.xy, 0.32, 0.45, teeth * 0.5, -t * 1.5)) - gearSDF,
    min(sdRingGear(uv + eps.yx, 0.55, 0.72, teeth, t), sdRingGear(uv + eps.yx, 0.32, 0.45, teeth * 0.5, -t * 1.5)) - gearSDF,
    0.05
  ));

  vec3 lightDir = normalize(vec3(cos(t) * 0.8, sin(t) * 0.8, 0.6));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  float diff = max(dot(n, lightDir), 0.08);
  float spec = pow(max(dot(n, halfDir), 0.0), 32.0) * metalReflect;
  vec3 metalCol = (vec3(0.2, 0.25, 0.3) * diff + vec3(0.9, 0.95, 1.0) * spec) * step(gearSDF, 0.0);

  float r = length(uv);
  float plasmaCore = (0.04 / (r + 0.035)) * coreEnergy * (1.2 + beat * 0.8);
  float reticle = smoothstep(0.015, 0.0, abs(uv.x * uv.y)) * smoothstep(0.8, 0.2, r);

  vec3 beam = reactorCyan.rgb * (plasmaCore + reticle * 0.6) * specularGlow;
  vec3 col = metalCol + beam;
  col = col / (1.0 + col * 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
