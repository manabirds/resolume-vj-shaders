/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicShine", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "reactorGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.45, 0.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Orbiting 3D point light for metallic surface highlights
  vec3 lightPos = vec3(cos(timeAng) * 0.7, sin(timeAng) * 0.7, 0.6);
  vec3 n = normalize(vec3(uv, 0.25));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), viewDir), 0.0), 24.0) * metallicShine;
  vec3 metalBase = vec3(0.12, 0.15, 0.18) + diff * 0.25 + spec * 0.6;

  // Multi-tier Interlocking Gears
  // Outer Gear 1 (Clockwise)
  float g1Rot = a + timeAng * 0.5;
  float teeth1 = cos(g1Rot * floor(gearTeeth)) * 0.025;
  float gear1 = smoothstep(0.01, 0.0, abs(r - (0.42 + teeth1)) - 0.035);

  // Inner Gear 2 (Counter-Clockwise)
  float g2Rot = a - timeAng * 0.75;
  float teeth2 = cos(g2Rot * floor(gearTeeth * 0.75)) * 0.02;
  float gear2 = smoothstep(0.01, 0.0, abs(r - (0.28 + teeth2)) - 0.025);

  // Radial Turbine Blades
  float blades = smoothstep(0.02, 0.0, abs(sin(a * 8.0 + timeAng)) - 0.2) * step(0.12, r) * step(r, 0.25);

  vec3 gears = (gear1 + gear2 + blades) * metalBase;

  // Central Plasma Core & Glowing Rings
  float coreRadius = 0.09 * (1.0 + bassKick * 0.3);
  float core = 0.005 / (abs(r - coreRadius) + 0.008);
  float outerGlowRing = 0.004 / (abs(r - 0.35) + 0.015);
  
  vec3 plasma = mix(plasmaColor.rgb, accentColor.rgb, 0.3 + 0.3 * sin(timeAng + hueShift * 6.2831853));
  vec3 glowLayer = (core * 1.5 + outerGlowRing) * plasma * reactorGlow;

  // Sweeping Targeting Reticle
  float reticleAng = mod(a - timeAng * 2.0, 6.2831853);
  float radarSweep = exp(-reticleAng * 1.5) * step(r, 0.45) * 0.4;
  glowLayer += accentColor.rgb * radarSweep;

  vec3 col = gears + glowLayer;
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
