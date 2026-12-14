/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Detail Sci-Fi Mecha Reactor Core",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.2, "MAX": 0.65 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserLockon", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.25, 0.55, 0.75, 1.0] },
    { "NAME": "energyColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  vec3 col = vec3(0.0);

  // Orbiting 3D light
  vec3 lightPos = vec3(cos(loopRad) * 0.4, sin(loopRad) * 0.4, 0.35);
  vec3 pos2d = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - pos2d);

  // Outer Gear Ring
  float teeth = gearTeeth;
  float aRot1 = a + loopRad;
  float gearSDF = r - (coreRadius + 0.03 * cos(aRot1 * teeth));
  float gearMask = smoothstep(0.015, 0.0, abs(gearSDF) - 0.02);
  vec3 n1 = normalize(vec3(cos(aRot1), sin(aRot1), 0.5));
  float diff1 = max(dot(n1, lightDir), 0.0);
  float spec1 = pow(max(dot(reflect(-lightDir, n1), vec3(0,0,1)), 0.0), 16.0);
  col += (metalColor.rgb * diff1 + vec3(1.0) * spec1 * 0.6) * gearMask;

  // Counter-rotating Inner Turbine
  float aRot2 = a - loopRad * 1.5;
  float turbine = sin(aRot2 * (teeth * 0.5)) * 0.5 + 0.5;
  float turbMask = smoothstep(0.01, 0.0, abs(r - coreRadius * 0.65) - 0.03) * turbine;
  col += energyColor.rgb * turbMask * 1.2;

  // Central Plasma Glow
  float coreGlow = 0.012 / (pow(r - 0.12 * (1.0 + beatPulse * 0.3), 2.0) + 0.003) * glowIntensity;
  col += energyColor.rgb * coreGlow;

  // Laser Targeting Reticle
  if (laserLockon > 0.05) {
    float crosshairs = min(abs(uv.x), abs(uv.y));
    float reticle = smoothstep(0.003, 0.0, crosshairs) * smoothstep(0.5, 0.25, r);
    reticle *= laserLockon * (0.7 + 0.3 * sin(loopRad * 4.0));
    col += vec3(1.0, 0.2, 0.3) * reticle * 1.5;
  }

  col = applyHue(col, hueShift);
  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
