/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "teethCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "energyColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float rBase, float teeth, float tRot) {
  float a = atan(p.y, p.x) + tRot;
  float r = length(p);
  float tooth = sin(a * teeth) * 0.035;
  return abs(r - (rBase + tooth)) - 0.012;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Interlocking counter-rotating mechanical gears
  float g1 = sdGear(uv, coreRadius, teethCount, t);
  float g2 = sdGear(uv, coreRadius * 1.45, teethCount * 1.5, -t * 0.666);
  float g3 = sdGear(uv, coreRadius * 0.55, teethCount * 0.5, t * 1.5);

  // 3D Point lighting for metallic bevel
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  vec2 eps = vec2(0.004, 0.0);
  float dx = sdGear(uv + eps.xy, coreRadius, teethCount, t) - sdGear(uv - eps.xy, coreRadius, teethCount, t);
  float dy = sdGear(uv + eps.yx, coreRadius, teethCount, t) - sdGear(uv - eps.yx, coreRadius, teethCount, t);
  vec3 normal = normalize(vec3(dx, dy, 0.06));
  float spec = pow(max(dot(normal, lightDir), 0.0), 16.0);

  // Radial turbine blades inside core
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float turbine = abs(sin(a * 6.0 + t * 2.0)) * smoothstep(coreRadius * 0.5, 0.0, r);

  // Reticle laser crosshairs
  float crosshair = min(abs(uv.x), abs(uv.y)) - 0.0015;
  float chGlow = smoothstep(coreRadius * 1.6, coreRadius * 0.4, r) * (0.003 / (abs(crosshair) + 0.002));

  // Neon plasma ring glow
  float glow = (0.006 / (g1 + 0.004) + 0.005 / (g2 + 0.004) + 0.006 / (g3 + 0.004)) * plasmaGlow;
  glow *= (1.0 + beat * 0.8);

  vec3 col = energyColor.rgb * (glow * 0.8 + spec * 0.9) + vec3(spec);
  col += vec3(0.0, 0.6, 1.0) * turbine * (1.0 + beat);
  col += energyColor.rgb * chGlow * 0.7;

  // Layer 3 alpha rule
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
