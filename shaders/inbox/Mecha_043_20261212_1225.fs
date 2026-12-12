/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Interlocking mechanical gears, plasma reactor rings, and lock-on laser reticles with 2.5D normal lighting.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.88, 1.0, 1.0] },
    { "NAME": "reticleColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.15, 1.0] }
  ]
}*/
float sdToothedGear(vec2 p, float rIn, float rOut, float teeth, float toothH) {
  float d = length(p);
  float a = atan(p.y, p.x);
  float toothWave = cos(a * teeth) * toothH;
  float outerD = d - (rOut + toothWave);
  float innerD = rIn - d;
  return max(outerD, innerD);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float audioPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.6);

  vec3 col = vec3(0.0);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  // Orbiting 3D point light for 2.5D metallic normal illumination
  vec3 lightPos = vec3(cos(t) * 0.7, sin(t) * 0.7, 0.8);

  // Outer heavy mechanical gear
  float g1 = sdToothedGear(uv, 0.58, 0.72, 18.0 * gearComplexity, 0.035);
  // Counter-rotating mid gear
  mat2 rotMid = mat2(cos(-t * 0.8), sin(-t * 0.8), -sin(-t * 0.8), cos(-t * 0.8));
  float g2 = sdToothedGear(rotMid * uv, 0.36, 0.48, 12.0 * gearComplexity, 0.028);

  // 2.5D Normal lighting on gears
  float gearComb = min(max(g1, -g2), g2);
  if (gearComb < 0.015) {
    vec2 eps = vec2(0.003, 0.0);
    float dX = sdToothedGear(uv + eps.xy, 0.58, 0.72, 18.0, 0.035) - sdToothedGear(uv - eps.xy, 0.58, 0.72, 18.0, 0.035);
    float dY = sdToothedGear(uv + eps.yx, 0.58, 0.72, 18.0, 0.035) - sdToothedGear(uv - eps.yx, 0.58, 0.72, 18.0, 0.035);
    vec3 n = normalize(vec3(-dX, -dY, 0.22));
    vec3 lDir = normalize(lightPos - vec3(uv, 0.1));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) / metallicRoughness;
    col += vec3(0.2, 0.25, 0.32) * diff + vec3(0.8, 0.95, 1.0) * spec * 0.7;
  }

  // Glowing central plasma reactor
  float plasmaRing1 = abs(r - (0.24 + audioPulse * 0.04));
  col += plasmaColor.rgb * (0.007 / (plasmaRing1 + 0.022)) * coreGlow;
  float coreSpark = 0.015 / (r + 0.06);
  col += plasmaColor.rgb * coreSpark * (1.2 + audioHigh * 0.8);

  // Rotating Sci-Fi lock-on reticle ticks
  float reticleTicks = abs(sin(phi * 8.0 + t * 2.0));
  float reticleRing = abs(r - 0.84);
  if (reticleRing < 0.008 && reticleTicks > 0.6) {
    col += reticleColor.rgb * 1.4;
  }
  // Crosshair lines
  float crosshair = min(abs(uv.x), abs(uv.y));
  if (crosshair < 0.002 && r > 0.18 && r < 0.86) {
    col += reticleColor.rgb * 0.95;
  }

  // Layer 3 Additive Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
