/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "warningColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdCog(vec2 p, float r, float teeth, float speedMult, float t) {
  float a = atan(p.y, p.x) + t * speedMult;
  float d = length(p);
  float cog = sin(a * teeth) * 0.04;
  return abs(d - r - cog) - 0.02;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  vec3 col = vec3(0.0);
  float r = length(uv);

  // Central Plasma Reactor Core
  float core = abs(r - (0.2 + 0.05 * beat)) - 0.015;
  float coreGlow = (0.018 * coreIntensity) / (max(core, 0.001) + 0.015);
  col += coreColor.rgb * coreGlow;

  // Inner Counter-Rotating Gear Ring
  float g1 = sdCog(uv, 0.38, gearTeeth, 0.8, tLoop);
  col += vec3(0.7, 0.75, 0.8) * ((0.006 * laserGlow) / (max(g1, 0.001) + 0.012));

  // Outer Clockwise Heavy Gear Ring
  float g2 = sdCog(uv, 0.65, gearTeeth * 1.5, -0.5, tLoop);
  col += mix(coreColor.rgb, warningColor.rgb, 0.5) * ((0.007 * laserGlow) / (max(g2, 0.001) + 0.012));

  // Sweeping Targeting Reticle & Turbine Lines
  float sweepAng = tLoop * 3.0;
  vec2 sweepDir = vec2(cos(sweepAng), sin(sweepAng));
  float reticle = abs(dot(uv, vec2(-sweepDir.y, sweepDir.x))) * step(r, 0.8);
  col += warningColor.rgb * ((0.005 * laserGlow) / (reticle + 0.02)) * (0.4 + 0.6 * beat);

  // Radial notches
  float ticks = abs(sin(atan(uv.y, uv.x) * 36.0)) * smoothstep(0.48, 0.52, r) * smoothstep(0.56, 0.52, r);
  col += vec3(0.9, 0.95, 1.0) * ticks * laserGlow;

  col = mix(col, col.brg, hueShift);
  gl_FragColor = vec4(col, 1.0);
}
