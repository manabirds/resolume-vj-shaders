/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core & Gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmp * (1.0 + audioBass * 0.9);

  vec3 col = vec3(0.0);
  vec3 coreColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.3, 0.0), hueShift);

  // Outer Toothed Mechanical Gear (Rotating Forward)
  float teethOuter = floor(gearTeeth);
  float g1R = 0.55 * coreRadius;
  float tooth1 = sin(a * teethOuter + tLoop * 2.0) * 0.025;
  float dGear1 = abs(r - (g1R + tooth1)) - 0.015;
  float gearRim1 = smoothstep(0.015, 0.0, abs(dGear1));

  // Inner Toothed Gear (Counter-Rotating)
  float teethInner = floor(gearTeeth * 0.75);
  float g2R = 0.38 * coreRadius;
  float tooth2 = sin(a * teethInner - tLoop * 2.5) * 0.02;
  float dGear2 = abs(r - (g2R + tooth2)) - 0.012;
  float gearRim2 = smoothstep(0.012, 0.0, abs(dGear2));

  // 2.5D metallic shading for gears
  vec3 metalCol = vec3(0.65, 0.7, 0.78);
  col += metalCol * (gearRim1 * 0.8 + gearRim2 * 0.9);

  // Sweeping Laser Reticle
  float sweepAngle = mod(tLoop * 2.0, 6.2831853);
  float sweepDiff = abs(mod(a - sweepAngle + 3.14159, 6.2831853) - 3.14159);
  float sweepRay = smoothstep(0.08, 0.0, sweepDiff) * smoothstep(coreRadius * 0.7, 0.1, r);
  col += coreColor * sweepRay * glowIntensity * 1.4;

  // Glowing Central Plasma Core Ring
  float coreRing = abs(r - (0.2 * coreRadius + beat * 0.04));
  float coreGlow = (0.0035 / (coreRing * coreRing + 0.0006)) * glowIntensity;
  col += coreColor * coreGlow * (1.0 + beat * 0.8);

  // Central Pulsing Orb
  float orb = smoothstep(0.12 * coreRadius, 0.0, r);
  col += vec3(1.0, 1.0, 1.0) * orb * (0.8 + beat * 0.8);

  col = (1.0 - exp(-col * 1.3));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
