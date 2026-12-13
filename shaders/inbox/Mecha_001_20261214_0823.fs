/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulsePower", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2d(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.6 + 0.4 * audioBass) * pulsePower;

  vec3 col = vec3(0.0);
  vec3 neonCyan = hsv(0.52 + hueShift, 0.9, 1.0);
  vec3 neonOrange = hsv(0.08 + hueShift, 0.95, 1.0);

  // Inner Rotating Turbine
  float bladeA = a + t;
  float blades = abs(sin(bladeA * 6.0));
  float turbineRing = smoothstep(0.02, 0.0, abs(r - coreRadius * 0.4));
  col += neonCyan * turbineRing * (blades * 0.8 + 0.4);

  // Counter-rotating gear 1
  float g1A = a - t * 0.5;
  float teeth1 = sin(g1A * gearTeeth);
  float gear1Dist = abs(r - (coreRadius * 0.75 + teeth1 * 0.025));
  float gear1Glow = 0.007 / (gear1Dist + 0.015) * glowIntensity;
  col += neonOrange * gear1Glow;

  // Counter-rotating gear 2 (outer)
  float g2A = a + t * 0.35;
  float teeth2 = cos(g2A * (gearTeeth * 1.5));
  float gear2Dist = abs(r - (coreRadius * 1.1 + teeth2 * 0.03));
  float gear2Glow = 0.006 / (gear2Dist + 0.012) * glowIntensity;
  col += neonCyan * gear2Glow;

  // High-Energy Plasma Reactor Core
  float coreBall = 0.035 / (r + 0.04) * (1.0 + pulse * 1.2);
  col += mix(neonCyan, vec3(1.0), 0.5) * coreBall * glowIntensity;

  // Sweeping Targeting Reticle & Crosshairs
  vec2 cross = abs(uv);
  float ch = min(smoothstep(0.004, 0.0, cross.x) * step(r, coreRadius * 1.3), smoothstep(0.004, 0.0, cross.y) * step(r, coreRadius * 1.3));
  col += neonOrange * ch * 0.7;
  float reticleBeam = smoothstep(0.01, 0.0, abs(sin(a - t * 2.0))) * smoothstep(coreRadius * 1.3, coreRadius * 0.4, r);
  col += neonCyan * reticleBeam * 0.6;

  // Layer 3 alpha blending requirement
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
