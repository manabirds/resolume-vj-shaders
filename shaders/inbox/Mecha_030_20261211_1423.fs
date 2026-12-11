/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserReticle", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 0.95, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdGear(vec2 p, float rInner, float rOuter, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float r = length(p);
  float wave = cos(a * teeth) * 0.5 + 0.5;
  float cog = smoothstep(0.3, 0.7, wave);
  float rEdge = mix(rInner, rOuter, cog);
  return r - rEdge;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv / max(scale, 0.2);
  float dist = length(p);
  vec3 col = vec3(0.0);

  // Interlocking Counter-rotating Gears
  float g1 = sdGear(p, 0.38, 0.44, floor(gearTeeth), tLoop * 0.5);
  float g1Cut = max(g1, -(dist - 0.33));
  float gear1Mask = smoothstep(0.008, 0.0, abs(g1Cut) - 0.005);

  float g2 = sdGear(p, 0.26, 0.31, floor(gearTeeth * 0.66), -tLoop * 0.75);
  float g2Cut = max(g2, -(dist - 0.22));
  float gear2Mask = smoothstep(0.008, 0.0, abs(g2Cut) - 0.005);

  // 2.5D Metallic Lighting
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.6));
  float metalSpec = pow(clamp(dot(vec3(p / (dist + 0.01), 0.6), lightDir), 0.0, 1.0), 16.0);
  vec3 gearTone = metalColor.rgb * (0.4 + metalSpec * 0.8);
  col += gearTone * (gear1Mask + gear2Mask);

  // Plasma Reactor Core Ring
  float ring = abs(dist - 0.16) - 0.01;
  float plasma = sin(atan(p.y, p.x) * 8.0 + tLoop * 3.0) * 0.5 + 0.5;
  col += coreColor.rgb * (0.015 / (abs(ring) + 0.015)) * (0.8 + plasma * 0.4) * coreGlow;

  // Sweeping Laser Crosshair
  if (laserReticle > 0.05) {
    float laserA = mod(atan(p.y, p.x) - tLoop * 1.5, 6.2831853);
    float sweep = smoothstep(0.2, 0.0, laserA) * smoothstep(0.48, 0.15, dist);
    col += vec3(0.1, 0.8, 1.0) * sweep * laserReticle * 0.9;
    float crossHair = min(abs(p.x), abs(p.y));
    col += vec3(0.8, 0.95, 1.0) * smoothstep(0.004, 0.0, crossHair) * step(0.12, dist) * step(dist, 0.46) * 0.6;
  }

  // Pulse core shockwave
  col += coreColor.rgb * (0.006 / (dist + 0.02)) * (1.0 + pulse * 2.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
