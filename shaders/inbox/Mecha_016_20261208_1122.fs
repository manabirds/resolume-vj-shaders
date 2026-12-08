/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserSweepSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapGear(vec2 p, float r, float teeth, float speedMult) {
  float t = TIME * speed * speedMult;
  float a = atan(p.y, p.x) + t;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.04;
  return abs(d - r - tooth) - 0.015;
}

float mapTurbine(vec2 p, float r1, float r2, float blades, float dir) {
  float t = TIME * speed * dir * 1.5;
  float a = atan(p.y, p.x) + t;
  float d = length(p);
  float blade = sin(a * blades + d * 6.0);
  float ring = max(d - r2, r1 - d);
  return max(ring, abs(blade) - 0.15);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) * 2.0;
  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  // Audio & Beat dynamic response
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float scaleMod = coreRadius * (1.0 + 0.08 * beatPulse + 0.05 * audioVolume);

  // 2.5D SDF Normal for metallic lighting
  float g1 = mapGear(uv, scaleMod * 0.95, gearTeeth, 0.5);
  float g2 = mapGear(uv, scaleMod * 1.3, floor(gearTeeth * 1.5), -0.35);
  float blades = mapTurbine(uv, scaleMod * 0.55, scaleMod * 0.85, 8.0, 0.8);
  float frame = min(min(g1, g2), blades);

  // SDF Normals for 3D Specular Highlight
  vec2 eps = vec2(0.003, 0.0);
  vec2 grad = vec2(
    min(mapGear(uv + eps.xy, scaleMod * 0.95, gearTeeth, 0.5), mapGear(uv + eps.xy, scaleMod * 1.3, floor(gearTeeth * 1.5), -0.35)) -
    min(mapGear(uv - eps.xy, scaleMod * 0.95, gearTeeth, 0.5), mapGear(uv - eps.xy, scaleMod * 1.3, floor(gearTeeth * 1.5), -0.35)),
    min(mapGear(uv + eps.yx, scaleMod * 0.95, gearTeeth, 0.5), mapGear(uv + eps.yx, scaleMod * 1.3, floor(gearTeeth * 1.5), -0.35)) -
    min(mapGear(uv - eps.yx, scaleMod * 0.95, gearTeeth, 0.5), mapGear(uv - eps.yx, scaleMod * 1.3, floor(gearTeeth * 1.5), -0.35))
  ) / (2.0 * eps.x);

  vec3 n = normalize(vec3(-grad, 0.35));
  vec3 lightPos = vec3(cos(TIME * 1.5) * 0.8, sin(TIME * 1.5) * 0.8, 0.7);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);

  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), 18.0) * metallic;

  // Mechanical base color
  vec3 baseHue = coreColor.rgb;
  if (hueShift > 0.001) {
    vec3 hsv = vec3(fract(hueShift + TIME * 0.05), 0.8, 1.0);
    baseHue = hsv2rgb(hsv);
  }
  vec3 metalCol = vec3(0.2, 0.25, 0.3) * diff + vec3(0.8, 0.9, 1.0) * spec;
  float shapeMask = smoothstep(0.015, 0.001, frame);
  vec3 col = metalCol * shapeMask;

  // Glowing Central Plasma Reactor
  float plasmaDist = abs(r - scaleMod * 0.38);
  float plasmaRing = 0.008 / (plasmaDist * plasmaDist + 0.005);
  float innerPlasma = 0.04 / (r * r + 0.02) * (1.0 + 0.5 * beatPulse);
  vec3 pColor = mix(baseHue, vec3(1.0, 0.4, 0.2), 0.3 + 0.2 * sin(TIME * 3.0 + r * 10.0));
  col += pColor * (plasmaRing + innerPlasma) * plasmaGlow;

  // Sweeping Targeting Laser & Crosshairs
  float sweepAngle = fract(TIME * laserSweepSpeed * 0.25) * 6.2831853 - 3.1415926;
  float sweepBeam = exp(-abs(ang - sweepAngle) * 25.0) * smoothstep(scaleMod * 1.45, scaleMod * 0.3, r);
  float crosshair = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y))) * step(scaleMod * 0.3, r) * step(r, scaleMod * 1.4);
  col += vec3(1.0, 0.15, 0.25) * (sweepBeam * 1.8 + crosshair * 0.4);

  // Hexagonal boundary ring
  float hex = cos(ang * 6.0);
  float hexRing = smoothstep(0.01, 0.0, abs(r - (scaleMod * 1.42 + hex * 0.02)));
  col += baseHue * hexRing * 0.8;

  // Layer 3 Add/Screen Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}