/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Multi-Gear Reactor Core Loop for Layer 4",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uCorePulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "reticleSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/
#define PI 3.14159265359

float sdRing(vec2 p, float r, float thickness) {
  return abs(length(p) - r) - thickness;
}

float sdGear(vec2 p, float r, float teeth, float toothDepth, float rot) {
  float ang = atan(p.y, p.x) + rot;
  float d = length(p) - r;
  d += sin(ang * teeth) * toothDepth;
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec3 lightPos = vec3(0.4 * cos(tLoop), 0.4 * sin(tLoop), 0.65);
  vec3 norm = normalize(vec3(uv * 1.5, 0.4));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfDir), 0.0), 32.0) * specularGlow;

  float g1 = abs(sdGear(uv, 0.36, uGearTeeth, 0.02, tLoop)) - 0.02;
  float g2 = abs(sdGear(uv, 0.52, uGearTeeth * 1.5, 0.025, -tLoop * 0.75)) - 0.025;
  float r1 = abs(sdRing(uv, 0.22, 0.015));
  float blades = abs(sin(theta * 8.0 + tLoop * 1.5)) * smoothstep(0.24, 0.12, r);

  vec3 metalCol = vec3(0.28, 0.32, 0.38) * diff + vec3(0.85, 0.95, 1.0) * spec;
  vec3 outColor = vec3(0.0);

  outColor += smoothstep(0.008, 0.0, g1) * metalCol;
  outColor += smoothstep(0.008, 0.0, g2) * (metalCol * 0.85 + vec3(0.1, 0.12, 0.15));

  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * uCorePulse + audioBass * 0.6;
  float core = exp(-r * 6.0 / (1.0 + pulse)) * 1.4;
  vec3 plasmaCol = vec3(0.0, 0.8, 1.0) * (core + blades * 1.2);
  plasmaCol += vec3(1.0, 0.4, 0.1) * (exp(-r1 * 40.0) * (1.0 + pulse));

  float reticleAngle = theta + TIME * reticleSpeed;
  float reticleCross = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y)))
                       * smoothstep(0.65, 0.6, r) * smoothstep(0.15, 0.2, r);
  float reticleTicks = smoothstep(0.98, 1.0, cos(reticleAngle * 24.0)) * smoothstep(0.02, 0.0, abs(r - 0.62));
  vec3 reticleCol = vec3(0.2, 1.0, 0.6) * (reticleCross * 0.7 + reticleTicks * 1.5);

  outColor += plasmaCol + reticleCol;

  if (hueShift > 0.001) {
    float ang = hueShift * 6.2831853;
    mat2 hrot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    outColor.rb = hrot * outColor.rb;
    outColor = max(outColor, 0.0);
  }

  gl_FragColor = vec4(clamp(outColor, 0.0, 1.0), 1.0);
}
