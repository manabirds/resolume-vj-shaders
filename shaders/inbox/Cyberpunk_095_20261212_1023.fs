/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twistRate", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserBoost", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.8, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec3 rotateZ(vec3 v, float a) {
  float s = sin(a), c = cos(a);
  return vec3(c * v.x - s * v.y, s * v.x + c * v.y, v.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPeriod = 8.0 / max(speed, 0.01);
  float loopProgress = mod(TIME, loopPeriod) / loopPeriod;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.0);
  float zTravel = loopProgress * 2.0;
  float spacing = 2.0 / gateDensity;

  for (int i = 1; i <= 14; i++) {
    float fi = float(i);
    float z = fi * spacing - mod(zTravel, spacing);
    if (z <= 0.05) continue;

    float scale = 0.5 / z;
    float twist = sin((z - zTravel) * twistRate + loopProgress * 6.2831853) * 0.5;
    vec2 pRot = vec2(uv.x * cos(twist) - uv.y * sin(twist), uv.x * sin(twist) + uv.y * cos(twist));
    vec2 pScaled = pRot / scale;

    float d = abs(sdHexagon(pScaled, 0.85 + beatPulse * 0.15)) * scale;
    float glow = (0.008 * glowWidth) / (d + 0.0035);
    float depthFade = smoothstep(6.0, 0.3, z);

    float colorMix = 0.5 + 0.5 * sin(z * 1.5 + hueShift * 6.2831853 + loopProgress * 6.2831853);
    vec3 gateColor = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
    col += gateColor * glow * depthFade * (1.0 + beatPulse * 0.6);

    vec2 rayP = abs(pRot) - vec2(0.0, 0.0);
    float laserDist = min(abs(rayP.x - rayP.y * 0.577), abs(rayP.x));
    float laser = (0.0015 * laserBoost) / (laserDist + 0.005) * depthFade * 0.25;
    col += mix(secondaryColor.rgb, primaryColor.rgb, colorMix) * laser;
  }

  col = col / (1.0 + col * 0.45);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
