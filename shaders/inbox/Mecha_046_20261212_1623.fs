/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Gear 1 (Outer clockwise)
  float a1 = a + loopTime * 0.5;
  float teeth1 = cos(a1 * gearCount);
  float gear1SDF = abs(r - (coreRadius + 0.22)) - 0.04 - 0.025 * smoothstep(-0.2, 0.2, teeth1);

  // Gear 2 (Inner counter-clockwise)
  float a2 = a - loopTime * 0.75;
  float teeth2 = cos(a2 * (gearCount * 0.75));
  float gear2SDF = abs(r - (coreRadius + 0.08)) - 0.03 - 0.02 * smoothstep(-0.2, 0.2, teeth2);

  // Combine gear SDF and 2.5D normal
  float gearMap = min(gear1SDF, gear2SDF);
  vec2 eps = vec2(0.003, 0.0);
  float dX = (abs(length(uv + eps.xy) - (coreRadius + 0.15)) - abs(length(uv - eps.xy) - (coreRadius + 0.15)));
  float dY = (abs(length(uv + eps.yx) - (coreRadius + 0.15)) - abs(length(uv - eps.yx) - (coreRadius + 0.15)));
  vec3 n = normalize(vec3(dX, dY, 0.02));

  // Orbiting 3D point light
  vec3 lightPos = vec3(0.5 * cos(loopTime), 0.5 * sin(loopTime), 0.45);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(lDir + vDir);

  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, h), 0.0), specularPower);

  // Mecha metallic structure
  float gearMask = 1.0 - smoothstep(0.0, 0.006, gearMap);
  vec3 metalCol = vec3(0.15, 0.17, 0.22) * (diff + 0.2) + vec3(0.8, 0.9, 1.0) * spec;
  vec3 col = metalCol * gearMask;

  // Plasma reactor core & energy rings
  float ringGlow = 0.008 / (abs(r - (coreRadius + 0.15)) + 0.008);
  float coreGlow = 0.015 / (abs(r - (coreRadius * 0.4 + beatPulse * 0.06)) + 0.015);
  float centerCore = smoothstep(coreRadius * 0.35, 0.0, r) * (1.2 + beatPulse);

  // Sweeping reticle laser
  float sweep = max(0.0, cos(a - loopTime * 2.0));
  sweep = pow(sweep, 40.0) * smoothstep(0.65, 0.0, r);

  vec3 baseNeon = coreColor.rgb;
  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(baseNeon);
    hsv.x = fract(hsv.x + hueShift);
    baseNeon = hsv2rgb(hsv);
  }
  vec3 energyCol = baseNeon * (ringGlow * 0.8 + coreGlow * 1.2 + centerCore * 1.5 + sweep * 2.0);
  col += energyCol * glowIntensity;

  // Soft highlight compression & output
  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
