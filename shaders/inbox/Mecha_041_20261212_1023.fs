/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "specularGleam", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reactorColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "warningColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.05, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (audioBass * 0.8 + 0.2);

  vec3 col = vec3(0.0);
  float teeth = floor(gearTeeth);

  // Outer Gear 1
  float a1 = a + tLoop;
  float gear1Dist = abs(r - (0.7 + 0.04 * sin(a1 * teeth))) - 0.025;
  float gear1Glow = (0.005 * coreEnergy) / (abs(gear1Dist) + 0.008);

  // Inner Gear 2 (counter-rotating)
  float a2 = a - tLoop * 1.5;
  float gear2Dist = abs(r - (0.48 + 0.03 * sin(a2 * (teeth - 4.0)))) - 0.02;
  float gear2Glow = (0.004 * coreEnergy) / (abs(gear2Dist) + 0.008);

  // Turbine Blades
  float a3 = a + tLoop * 0.6;
  float turbine = pow(abs(sin(a3 * 8.0)), 12.0) * smoothstep(0.45, 0.22, r) * smoothstep(0.18, 0.25, r);

  // Central Plasma Core
  float coreBall = smoothstep(0.2, 0.01, r);
  float corePulse = (0.012 * coreEnergy * (1.0 + beat * 0.8)) / (r + 0.02);

  // 3D Point Light for metallic specularity
  vec2 lightPos = vec2(cos(tLoop), sin(tLoop)) * 0.45;
  float lightDist = length(uv - lightPos);
  float spec = pow(max(1.0 - lightDist * 1.8, 0.0), 4.0) * specularGleam;

  vec3 cReact = mix(reactorColor.rgb, warningColor.rgb, hueShift);
  vec3 cWarn = mix(warningColor.rgb, reactorColor.rgb, hueShift);

  col += cReact * (gear1Glow + gear2Glow * 0.85);
  col += vec3(0.5, 0.7, 0.9) * spec * (gear1Glow + gear2Glow);
  col += cWarn * turbine * 2.2;
  col += cReact * coreBall * 1.5 + vec3(1.0) * corePulse * 0.4;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
