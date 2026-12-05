/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Gate Warp Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "pulseBpm", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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

  float t = TIME * speed * 2.2;
  float pulse = 1.0 + 0.18 * sin(TIME * pulseBpm * 6.28318);

  // Mirror symmetry along vertical axis for classic festival mainstage look
  uv.x = abs(uv.x);

  // Accumulate neon slices along depth
  const int SLICES = 22;
  float sliceStep = 0.8 / gateDensity;
  float startOffset = fract(t * 0.75) * sliceStep;

  for (int i = 0; i < SLICES; i++) {
    float z = float(i) * sliceStep - startOffset + 0.35;
    if (z <= 0.05) continue;

    float scale = 1.25 / z;
    vec2 p = uv * scale;

    // Twist perspective with depth
    float rotAngle = z * twist * 0.45 + t * 0.15;
    float cA = cos(rotAngle), sA = sin(rotAngle);
    p = mat2(cA, -sA, sA, cA) * p;

    float d;
    // Alternate gate geometry: Hexagons and Diamonds
    if (mod(float(i), 2.0) < 1.0) {
      d = abs(sdHexagon(p, 0.75 * gateScale * pulse));
    } else {
      // Diamond SDF
      vec2 dp = abs(p);
      d = abs((dp.x + dp.y) - 0.95 * gateScale * pulse) * 0.7071;
    }

    // Neon line glow calculation with depth falloff
    float core = smoothstep(beamWidth, 0.0, d);
    float bloom = exp(-d * (32.0 - 14.0 * clamp(beamWidth / 0.05, 0.0, 1.0)));
    float sliceBright = (core * 1.6 + bloom * 0.85) * (1.0 / (z * 0.7 + 0.35));

    // Vibrant festival palette: Electric Cyan (0.52) to Hot Magenta (0.88)
    float hue = fract(0.52 + float(i) * 0.075 + t * 0.06 + hueShift);
    vec3 neonCol = hsv2rgb(vec3(hue, 0.88, 1.0));

    finalColor += neonCol * sliceBright * (glowIntensity * 0.11);
  }

  // Soft highlight compression & black level preservation
  finalColor = finalColor / (1.0 + finalColor * 0.45);
  finalColor = max(finalColor - 0.02, vec3(0.0));

  // Layer 3 Add/Screen optimal alpha
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}