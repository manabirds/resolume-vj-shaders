/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "laserReticle", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.75, 0.8, 0.9, 1.0] }
  ]
}*/
float sdRing(vec2 p, float r, float th) {
  return abs(length(p) - r) - th;
}

float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float rad = length(p);
  float tooth = sin(a * teeth) * 0.04;
  return abs(rad - (r + tooth)) - 0.035;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.2);

  float dGear1 = sdGear(uv, 0.72, gearTeeth, loopAngle);
  float dGear2 = sdGear(uv, 0.52, gearTeeth * 0.75, -loopAngle * 1.5);
  float dRing1 = sdRing(uv, 0.35, 0.015);
  float dCore = length(uv) - 0.16;

  float mechaDist = min(min(dGear1, dGear2), dRing1);
  float eps = 0.01;
  vec2 n2d = vec2(
    sdGear(uv + vec2(eps, 0.0), 0.72, gearTeeth, loopAngle) - sdGear(uv - vec2(eps, 0.0), 0.72, gearTeeth, loopAngle),
    sdGear(uv + vec2(0.0, eps), 0.72, gearTeeth, loopAngle) - sdGear(uv - vec2(0.0, eps), 0.72, gearTeeth, loopAngle)
  );
  vec3 norm = normalize(vec3(n2d, 0.15));
  vec3 lightDir = normalize(vec3(cos(loopAngle), sin(loopAngle), 0.75));
  float spec = pow(max(dot(norm, lightDir), 0.0), metallicRoughness);

  float mechaMask = smoothstep(0.02, 0.0, mechaDist);
  vec3 metal = metalColor.rgb * (0.2 + 0.8 * spec) * mechaMask;

  float plasma = (0.04 / (abs(dCore) + 0.04)) * coreGlow * (1.0 + beat * 0.8);
  float ringGlow = (0.015 / (abs(dRing1) + 0.015)) * 0.8;
  vec3 cCol = coreColor.rgb;
  if (hueShift > 0.01) cCol = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0));

  float reticle = 0.0;
  if (laserReticle > 0.05) {
    float crossHair = min(abs(uv.x), abs(uv.y));
    reticle = smoothstep(0.005, 0.0, crossHair) * smoothstep(0.85, 0.2, length(uv)) * laserReticle;
  }

  vec3 finalColor = metal + cCol * (plasma + ringGlow) + vec3(1.0, 0.2, 0.3) * reticle;
  finalColor += cCol * smoothstep(0.0, 0.04, -dCore) * 0.8;

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
