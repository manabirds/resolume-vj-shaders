/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "metallicShininess", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserReticle", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

// 2.5D Gear Tooth Profile
float gearSDF(vec2 p, float r, float teeth, float speedMult, float tCycle) {
  float phi = atan(p.y, p.x) + tCycle * speedMult;
  float distR = length(p);
  float tooth = sin(phi * teeth) * 0.035;
  return abs(distR - (r + tooth)) - 0.025;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  float r = length(uv);
  
  // Dynamic orbiting 3D point light for 2.5D metallic normals
  vec3 lightPos = vec3(cos(tCycle) * 0.8, sin(tCycle) * 0.8, 0.7);
  vec2 grad = vec2(
    sin(uv.x * 30.0 + tCycle) * 0.1,
    cos(uv.y * 30.0 + tCycle) * 0.1
  );
  vec3 norm = normalize(vec3(-grad, 1.0));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float spec = pow(max(dot(norm, normalize(lightDir + vec3(0.0, 0.0, 1.0))), 0.0), 24.0) * metallicShininess;

  // Outer Gear Ring 1
  float g1 = gearSDF(uv, 0.75, gearTeeth * 1.5, 0.4, tCycle);
  // Counter-rotating Middle Gear Ring 2
  float g2 = gearSDF(uv, 0.52, gearTeeth, -0.6, tCycle);
  // Turbine Blades
  float bladeAngle = atan(uv.y, uv.x) + tCycle * 1.2;
  float turbine = abs(sin(bladeAngle * 10.0)) * smoothstep(0.48, 0.32, r) * smoothstep(coreRadius, 0.35, r);

  float metalPlates = min(smoothstep(0.015, 0.0, g1), 1.0) + min(smoothstep(0.015, 0.0, g2), 1.0) * 0.85;
  metalPlates += turbine * 0.7;
  vec3 col = vec3(0.12, 0.14, 0.16) * metalPlates + vec3(spec * metalPlates);

  // Central Plasma Fusion Core
  float coreDist = length(uv);
  float coreGlow = (coreRadius / (coreDist + 0.05)) * (0.8 + beat * 0.8) * plasmaIntensity;
  float coreCore = smoothstep(coreRadius * 0.6, 0.0, coreDist);
  col += plasmaColor.rgb * (coreGlow + coreCore * 1.5);

  // Laser HUD Reticle Crosshairs
  if (laserReticle > 0.01) {
    vec2 reticleP = rot(tCycle * 0.1) * uv;
    float crossHair = min(smoothstep(0.003, 0.0, abs(reticleP.x)), smoothstep(0.7, 0.0, abs(reticleP.y))) +
                      min(smoothstep(0.003, 0.0, abs(reticleP.y)), smoothstep(0.7, 0.0, abs(reticleP.x)));
    col += vec3(1.0, 0.2, 0.1) * crossHair * laserReticle * (0.6 + beat * 0.4);
  }

  gl_FragColor = vec4(col, 1.0);
}
