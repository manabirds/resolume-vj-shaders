/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed neon festival tunnel gates",
  "CREDIT": "VJ Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateThickness", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "pulseBeat", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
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
  vec3 finalColor = vec3(0.0);
  float t = TIME * speed * 2.0;
  float pulse = 1.0 + 0.12 * sin(TIME * 6.0) * pulseBeat;

  // Multi-layer volumetric perspective gate tunnel
  const int GATES = 22;
  for (int i = 1; i <= GATES; i++) {
    float fi = float(i);
    // Z-depth progression rushing forward
    float z = fract(float(GATES - i) / float(GATES) * gateDensity - t * 0.18);
    if (z <= 0.01) continue;

    float depth = z * 14.0;
    float scale = 1.0 / (depth + 0.15);

    // Twist angle along depth
    float ang = depth * 0.15 * tunnelTwist + sin(t * 0.5 + depth * 0.2) * 0.3;
    float ca = cos(ang), sa = sin(ang);
    vec2 p = mat2(ca, -sa, sa, ca) * uv;

    // Scaled coordinates for 2.5D gate projection
    vec2 pGate = p / scale;
    float hexDist = abs(sdHexagon(pGate, 1.75 * pulse));

    // Crisp gate contour with wide volumetric glow
    float core = smoothstep(gateThickness * 10.0, 0.0, hexDist);
    float bloom = 0.018 / (hexDist * hexDist + 0.015);
    float gateShape = core * 1.5 + bloom * glowIntensity;

    // EDM Dual Neon Palette: Electric Cyan to Hot Magenta
    float colorGrad = fract(hueShift + z * 0.7 + fi * 0.04);
    vec3 gateColor = hsv2rgb(vec3(mix(0.52, 0.88, colorGrad), 0.9, 1.0));

    // Depth fog attenuation
    float atten = smoothstep(14.0, 1.5, depth) * smoothstep(0.0, 0.6, z);
    finalColor += gateShape * gateColor * atten;
  }

  // Mirror-symmetric concert laser guide rails along edges
  if (laserBeams > 0.0) {
    vec2 luv = abs(uv);
    float diag = abs(luv.x * 0.866 - luv.y * 0.5) - 0.002;
    float laser = (0.003 / (diag + 0.008)) * smoothstep(0.05, 0.8, length(uv));
    vec3 laserCol = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0));
    finalColor += laser * laserCol * laserBeams * glowIntensity;
  }

  // Anti-whiteout highlight compression
  finalColor = finalColor / (1.0 + finalColor * 0.45);

  // Layer 3 overlay alpha calculation (never use dot luminance)
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}