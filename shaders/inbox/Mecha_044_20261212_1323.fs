/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi High-Detail Reactor Core with Metallic Gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 14.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "plasmaEnergy", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float rInner, float rOuter, float teeth, float rotAngle) {
  float a = atan(p.y, p.x) + rotAngle;
  float r = length(p);
  float tooth = sin(a * teeth) * 0.05;
  return abs(r - (rInner + rOuter) * 0.5 + tooth) - (rOuter - rInner) * 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Interlocking gears at distinct radial shells
  float g1 = sdGear(uv, 0.55, 0.65, gearTeeth, tLoop * 0.8);
  float g2 = sdGear(uv, 0.70, 0.82, gearTeeth * 1.5, -tLoop * 0.8 * 0.667);
  float g3 = sdGear(uv, 0.35, 0.43, gearTeeth * 0.7, -tLoop * 1.2);

  // 2.5D Surface Normals and Specular highlights
  vec2 lPos = vec2(cos(tLoop + lightAngle * 6.28), sin(tLoop + lightAngle * 6.28)) * 0.6;
  vec2 toLight = normalize(lPos - uv);
  float specG1 = pow(clamp(dot(normalize(uv), toLight), 0.0, 1.0), 16.0);
  float specG2 = pow(clamp(dot(normalize(uv), toLight), 0.0, 1.0), 12.0);

  // Gear masks
  float maskG1 = smoothstep(0.015, 0.0, g1);
  float maskG2 = smoothstep(0.015, 0.0, g2);
  float maskG3 = smoothstep(0.015, 0.0, g3);
  vec3 metallic = vec3(0.18, 0.22, 0.26) * (1.0 + specG1 * 2.0 + specG2 * 1.5);

  // Central Plasma Core & Turbine Blades
  float turbine = sin(a * 8.0 + tLoop * 3.0) * 0.5 + 0.5;
  float coreSDF = length(uv) - (0.20 + beat * 0.06);
  float coreGlow = 0.04 / (abs(coreSDF) + 0.02) * plasmaEnergy;
  float blade = smoothstep(0.03, 0.0, abs(coreSDF + 0.05)) * turbine;

  // Reticle lock-on HUD lines
  float crosshairs = smoothstep(0.004, 0.0, abs(uv.x)) * smoothstep(0.4, 0.2, r);
  crosshairs += smoothstep(0.004, 0.0, abs(uv.y)) * smoothstep(0.4, 0.2, r);

  // Assemble Composite
  vec3 cBase = coreColor.rgb;
  vec3 col = metallic * (maskG1 + maskG2 + maskG3);
  col += cBase * coreGlow * glowIntensity;
  col += vec3(1.0, 0.8, 0.3) * blade * 1.5;
  col += vec3(0.0, 1.0, 0.8) * crosshairs * 0.8;

  // Hue shift
  float hA = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hA), -sin(hA), sin(hA), cos(hA));
  col.rb = rot * col.rb;
  col = abs(col);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
