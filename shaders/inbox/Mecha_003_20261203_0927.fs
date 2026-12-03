/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-layered cyber mechanical reactor with rotating gears and neon edge glow.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "neonEdges", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "metallicSheen", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float toothH, float tSpeed) {
  float a = atan(p.y, p.x) + tSpeed;
  float d = length(p);
  float wave = sin(a * teeth);
  float tooth = smoothstep(-0.2, 0.2, wave) * toothH;
  return d - (r + tooth);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  vec3 col = vec3(0.015, 0.02, 0.035);
  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  // Layer 1: Outer Hexagonal Chassis & Circuit Rays
  float spokes = abs(cos(ang * 8.0));
  float spokeMask = smoothstep(0.4, 0.85, r) * (1.0 - smoothstep(0.85, 0.9, r));
  col += vec3(0.08, 0.12, 0.2) * spokeMask * smoothstep(0.85, 0.98, spokes);

  // Layer 2: Counter-Rotating Outer Toothed Gear (Clockwise)
  float g1 = sdGear(uv, 0.68, floor(gearComplexity * 1.5), 0.045, -t * 0.4);
  float rim1 = abs(g1);
  float body1 = smoothstep(0.01, -0.01, g1) * smoothstep(0.58, 0.60, r);
  vec3 c1 = hsv2rgb(vec3(fract(hueShift + 0.05), 0.7, 0.9));
  col += c1 * (exp(-rim1 * 35.0) * neonEdges + body1 * 0.25);

  // Layer 3: Middle Interlocking Gear (Counter-Clockwise)
  float g2 = sdGear(uv, 0.44, floor(gearComplexity), 0.035, t * 0.6);
  float rim2 = abs(g2);
  float body2 = smoothstep(0.01, -0.01, g2) * smoothstep(0.36, 0.38, r);
  vec3 c2 = hsv2rgb(vec3(fract(hueShift + 0.35), 0.85, 1.0));
  col += c2 * (exp(-rim2 * 45.0) * neonEdges + body2 * 0.3);

  // Layer 4: High-Speed Radial Turbine Blades
  float blades = sin(ang * 16.0 + t * 2.5);
  float turbineRing = smoothstep(0.24, 0.26, r) * (1.0 - smoothstep(0.34, 0.36, r));
  float bladeShape = smoothstep(0.2, 0.9, blades) * turbineRing;
  col += vec3(0.25, 0.35, 0.5) * bladeShape * metallicSheen;
  col += c1 * exp(-abs(r - 0.35) * 50.0) * neonEdges * 0.8;

  // Layer 5: Hydraulic Pistons & Accent Ring
  float pRing = abs(r - 0.24);
  float notches = sin(ang * 6.0 - t * 1.2);
  col += c2 * smoothstep(0.7, 0.95, notches) * exp(-pRing * 40.0) * 1.5;

  // Layer 6: Reactor Core Rings and Energy Core
  float pulse = 0.5 + 0.5 * sin(t * 3.5 * corePulse);
  float coreRadius = 0.12 + 0.015 * pulse;
  float coreDist = abs(r - coreRadius);
  vec3 coreCol = hsv2rgb(vec3(fract(hueShift + 0.7), 0.8, 1.0));
  col += coreCol * (exp(-coreDist * 50.0) * neonEdges * 1.2);
  col += coreCol * (exp(-r * 8.0) * glowIntensity * (0.8 + 0.4 * pulse));

  // Specular Metal Sheen Angle
  float sheen = pow(max(0.0, dot(normalize(uv), vec2(0.707, 0.707))), 4.0);
  col += vec3(0.5, 0.7, 1.0) * sheen * metallicSheen * (body1 + body2) * 0.6;

  // Soft Highlight Compression & Negative Space Preservation
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}