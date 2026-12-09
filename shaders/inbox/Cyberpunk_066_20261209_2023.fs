/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed neon hexagon tunnel for EDM mainstage LED walls.",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorMode", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;

  // Mirror symmetry for festival mainstage impact
  vec2 p = uv;
  p.x = abs(p.x);

  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float zTravel = (TIME * speed * 2.5) + (phase * 0.4);

  vec3 finalColor = vec3(0.0);
  const int GATES = 22;

  for (int i = 1; i <= GATES; i++) {
    float fi = float(i);
    // Depth coordinate along tunnel
    float z = fi * (0.8 / gateDensity) - mod(zTravel, 0.8 / gateDensity);
    if (z <= 0.05) continue;

    // 2.5D Perspective Projection
    float scale = 1.0 / z;
    float rot = z * twistAmount * 0.4 + (TIME * speed * 0.2);
    float cR = cos(rot);
    float sR = sin(rot);
    mat2 rotMat = mat2(cR, -sR, sR, cR);

    vec2 projP = rotMat * p;
    float hexDist = abs(sdHexagon(projP, 0.85 * scale)) - (beamWidth * scale * (1.0 + beatPulse * 0.4));

    if (hexDist < 0.25) {
      // Distance attenuation & soft volumetric falloff
      float sharp = smoothstep(0.008, 0.0, hexDist);
      float glow = exp(-max(hexDist, 0.0) * (18.0 / (glowPower + 0.01))) * 0.85;
      float intensity = (sharp * 1.4 + glow) / (z * 0.65 + 0.35);

      // Alternating Neon Cyan / Hot Magenta EDM Palette
      float colorSelect = mod(fi + floor(zTravel / (0.8 / gateDensity)), 2.0);
      vec3 baseColor = (colorSelect > 0.5) ? vec3(0.0, 0.95, 1.0) : vec3(1.0, 0.05, 0.65);
      if (colorMode > 0.5) {
        baseColor = (colorSelect > 0.5) ? vec3(0.1, 1.0, 0.3) : vec3(0.65, 0.05, 1.0);
      }
      baseColor = hsv2rgb(fract(vec3(hueShift, 0.0, 0.0) + vec3((colorSelect > 0.5 ? 0.52 : 0.9), 0.9, 1.0)));

      // Extra core white flash for bright edge
      vec3 col = mix(baseColor, vec3(1.0), sharp * 0.75);
      finalColor += col * intensity * 0.32;
    }
  }

  // Subtle central laser beam flare
  float centerGlow = exp(-length(uv) * 4.0) * (0.2 + 0.4 * beatPulse);
  vec3 flareCol = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0));
  finalColor += flareCol * centerGlow;

  // Soft highlight compression & anti-whiteout
  finalColor = finalColor / (1.0 + finalColor * 0.35);

  // Layer 3 Add/Screen Alpha rule
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}