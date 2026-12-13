/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Core Reactor Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.65, 0.72, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec3 col = vec3(0.015, 0.02, 0.035);
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.9));

  // 1. Counter-rotating toothed outer gear
  float gearA = a + t * 0.6;
  float teeth = sin(gearA * gearTeeth) * 0.03;
  float dGear = abs(r - (0.42 + teeth)) - 0.02;
  if (abs(r - 0.42) < 0.05) {
    vec3 norm = normalize(vec3(cos(gearA) * teeth * 10.0, sin(gearA) * teeth * 10.0, 0.8));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 20.0) * specularGloss;
    col = mix(col, metalColor.rgb * (0.4 + diff * 0.6) + vec3(spec), smoothstep(0.02, 0.0, dGear));
  }

  // 2. High-speed turbine blades ring
  float turbA = a - t * 1.5;
  float blades = abs(sin(turbA * 8.0));
  float dTurb = abs(r - 0.28) - 0.03;
  if (abs(r - 0.28) < 0.035) {
    col = mix(col, metalColor.rgb * (0.3 + blades * 0.7), smoothstep(0.01, 0.0, dTurb));
  }

  // 3. Central blazing plasma reactor core
  float coreDist = abs(r - 0.12 - beat * 0.02);
  float plasmaGlow = 0.015 / (coreDist + 0.015) * coreEnergy;
  col += plasmaColor.rgb * plasmaGlow;
  if (r < 0.12) {
    col += vec3(1.0) * (1.0 - r / 0.12) * (1.2 + beat * 1.5);
  }

  // 4. Sweeping laser lock reticle crosshairs
  float reticle = smoothstep(0.003, 0.0, abs(uv.x)) * smoothstep(0.48, 0.15, r);
  reticle += smoothstep(0.003, 0.0, abs(uv.y)) * smoothstep(0.48, 0.15, r);
  col += plasmaColor.rgb * reticle * 0.8;

  col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
