/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.75, 0.8, 0.9, 1.0] },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
float sdToothedGear(vec2 p, float r, float teeth, float rotSpeed) {
  float a = atan(p.y, p.x) + rotSpeed;
  float d = length(p);
  float tooth = sin(a * teeth) * 0.035;
  return abs(d - r + tooth) - 0.025;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse * 0.4 + audioBass * 0.4);

  vec3 col = vec3(0.01, 0.012, 0.02);

  // Interlocking Counter-Rotating Metallic Gears (2.5D Lit)
  float g1 = sdToothedGear(uv, 0.65, gearTeeth, loopT);
  float g2 = sdToothedGear(uv, 0.48, gearTeeth * 0.75, -loopT * 1.333);
  float minGear = min(g1, g2);

  if (minGear < 0.05) {
    vec2 eps = vec2(0.005, 0.0);
    float dX = min(sdToothedGear(uv + eps.xy, 0.65, gearTeeth, loopT), sdToothedGear(uv + eps.xy, 0.48, gearTeeth * 0.75, -loopT * 1.333));
    float dY = min(sdToothedGear(uv + eps.yx, 0.65, gearTeeth, loopT), sdToothedGear(uv + eps.yx, 0.48, gearTeeth * 0.75, -loopT * 1.333));
    vec3 norm = normalize(vec3(dX - minGear, dY - minGear, 0.04));
    vec3 light = normalize(vec3(cos(loopT * 2.0), sin(loopT * 2.0), 0.8));
    float spec = pow(max(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0), 18.0);
    col = metalColor.rgb * (0.2 + 0.4 * max(dot(norm, light), 0.0)) + vec3(1.0) * spec * 0.7;
  }

  // Glowing Outer Energy Line
  col += plasmaColor.rgb * (0.008 / (minGear + 0.006)) * glowIntensity * 0.4;

  // High-Energy Central Reactor Plasma Core
  float coreDist = length(uv);
  float coreEdge = abs(coreDist - coreRadius * (1.0 + beat * 0.25));
  col += plasmaColor.rgb * (0.012 / (coreEdge + 0.008)) * (1.2 + beat);

  // Radial Turbine Blades
  float bladeAngle = atan(uv.y, uv.x);
  float blades = pow(clamp(sin(bladeAngle * 8.0 + loopT * 3.0), 0.0, 1.0), 12.0);
  if (coreDist > coreRadius && coreDist < 0.46) {
    col += mix(plasmaColor.rgb, vec3(1.0), 0.5) * blades * 1.4;
  }

  // Core Center Hotspot
  col += vec3(1.0) * (0.025 / (coreDist + 0.04)) * (1.0 + beat);

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
