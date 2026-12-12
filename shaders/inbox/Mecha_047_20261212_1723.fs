/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "teethCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.1, "MAX": 0.45 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.55, 0.65, 0.75, 1.0] },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float teeth = floor(teethCount);
  float gear1 = abs(r - 0.42) - 0.025 - sin(a * teeth + t) * 0.015;
  float gear2 = abs(r - 0.32) - 0.02 - sin(a * (teeth * 0.75) - t * 1.5) * 0.012;
  float gear3 = abs(r - 0.18) - 0.015 - sin(a * (teeth * 0.5) + t * 2.0) * 0.01;

  float gearSolid = min(gear1, min(gear2, gear3));
  float metalMask = smoothstep(0.008, 0.0, gearSolid);

  // 2.5D SDF Normal for metallic lighting
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  vec3 norm = normalize(vec3(uv * 2.0, 0.5));
  float spec = pow(max(dot(reflect(-vec3(0,0,1), norm), lightDir), 0.0), 16.0);
  vec3 metal = metalColor.rgb * (0.3 + 0.7 * spec);

  // Glowing Central Plasma Core
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + audioBass * 0.5);
  float coreDist = length(uv);
  float coreGlow = (coreRadius + pulse * 0.08) / (coreDist + 0.01);
  coreGlow = pow(coreGlow, 2.2) * glowIntensity;

  // Laser sweep lock-on
  float sweep = max(0.0, cos(a - t * 2.0));
  sweep = pow(sweep, 32.0) * smoothstep(0.5, 0.1, r) * 1.5;

  vec3 col = metal * metalMask + plasmaColor.rgb * (coreGlow * 0.35 + sweep);
  col += plasmaColor.rgb * smoothstep(0.015, 0.0, abs(gearSolid)) * 0.8;

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
  col = mix(col, col * hCol * 1.5, 0.35);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
