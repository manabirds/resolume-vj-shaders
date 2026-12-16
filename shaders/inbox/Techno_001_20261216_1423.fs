/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Architectural Industrial Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.05, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x); // Brutalist symmetry

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);

  vec3 col = vec3(0.0);
  vec3 laserCol = accentColor.rgb;

  // Brutalist Monolith Pillars in Perspective
  float numPillars = floor(pillarCount);
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > numPillars) break;
    float z = i * 0.22;
    float pX = (0.2 + i * 0.15 * gateOpening) + sin(tLoop) * 0.02;
    float dBox = max(abs(uv.x - pX) - 0.04, abs(uv.y) - 0.65);

    // 2.5D Directional Metallic Lighting on Concrete/Steel
    if (dBox < 0.0) {
      vec3 norm = normalize(vec3(dFdx(dBox) * 30.0, dFdy(dBox) * 30.0, 0.6));
      vec3 light = normalize(vec3(0.4, 0.7, 0.9));
      float diff = max(dot(norm, light), 0.0);
      float spec = pow(max(dot(reflect(-light, norm), vec3(0,0,1)), 0.0), 12.0);
      col += vec3(0.35, 0.38, 0.42) * (0.2 + 0.8 * diff) + spec * 0.4;
    }

    // Sharp Neon Rim on edges
    float edge = abs(dBox);
    col += laserCol * (0.0018 / (edge * edge + 0.0004)) * glowIntensity * 0.4;
  }

  // Industrial Cross Trusses (Diagonal Wireframes)
  float truss = abs(abs(uv.x * 1.5 - uv.y) - 0.18);
  col += vec3(0.5, 0.55, 0.6) * smoothstep(0.015, 0.0, truss) * 0.25;

  // Center Heavy Hydraulic Blast Gate Laser Line
  float centerLaser = abs(uv.x - (0.08 + beat * 0.04));
  float cGlow = (0.0035 / (centerLaser * centerLaser + 0.0005)) * glowIntensity * (1.0 + beat * 0.6);
  col += laserCol * cGlow;

  // Stark floor warning beacon
  float floorLine = abs(uv.y + 0.55);
  col += laserCol * (0.002 / (floorLine * floorLine + 0.0008)) * glowIntensity * 0.5;

  col = col / (1.0 + col * 0.8);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
