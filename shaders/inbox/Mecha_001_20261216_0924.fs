/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28 },
    { "NAME": "pulseEnergy", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5) * pulseEnergy;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);

  // Inner Gear (Counter-Clockwise)
  float a1 = a + loopAng;
  float teeth1 = 0.04 * cos(gearTeeth * a1);
  float dGear1 = abs(r - (coreSize + teeth1)) - 0.02;
  float gearMask1 = smoothstep(0.015, 0.0, dGear1);

  // Outer Gear (Clockwise)
  float a2 = a - loopAng * 0.7;
  float teeth2 = 0.05 * sin((gearTeeth * 1.5) * a2);
  float dGear2 = abs(r - (coreSize * 1.6 + teeth2)) - 0.03;
  float gearMask2 = smoothstep(0.02, 0.0, dGear2);

  // 2.5D Lighting on Gears
  vec3 lDir = normalize(vec3(cos(lightAngle + loopAng * 0.5), sin(lightAngle + loopAng * 0.5), 0.8));
  vec3 norm1 = normalize(vec3(cos(a1), sin(a1), 0.4));
  vec3 norm2 = normalize(vec3(cos(a2), sin(a2), 0.5));
  float diff1 = max(dot(norm1, lDir), 0.0);
  float diff2 = max(dot(norm2, lDir), 0.0);
  float spec1 = pow(diff1, 16.0);
  float spec2 = pow(diff2, 20.0);

  vec3 metalCol1 = vec3(0.3, 0.35, 0.4) * diff1 + spec1 * 0.8;
  vec3 metalCol2 = vec3(0.4, 0.45, 0.5) * diff2 + spec2 * 0.9;
  col += metalCol1 * gearMask1 + metalCol2 * gearMask2;

  // Plasma Core Ring & Sparks
  float ring = 0.012 / (abs(r - (coreSize * 0.7 + beatPulse * 0.03)) + 0.008);
  float blade = pow(abs(cos(a * 4.0 + loopAng * 2.0)), 8.0) * smoothstep(coreSize * 1.8, 0.0, r);
  float innerPlasma = smoothstep(coreSize * 0.5, 0.0, r) * (1.2 + beatPulse);

  vec3 neonBase = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0)) * coreColor.rgb;
  col += neonBase * (ring * 0.6 + innerPlasma * 0.8 + blade * 0.4) * glowIntensity;

  // Sweeping Targeting Reticle
  float sweep = pow(max(0.0, cos(a - loopAng * 1.5)), 32.0) * smoothstep(coreSize * 2.2, coreSize * 0.5, r);
  col += vec3(1.0, 0.3, 0.2) * sweep * glowIntensity;

  // Layer 3 Additive Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
