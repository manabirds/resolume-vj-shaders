/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Festival Neon Gate Rush Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float zTravel = mod(TIME * speed * 2.5, 4.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.01, 0.01, 0.02);

  // Perspective Neon Tunnel Gates rushing outward
  for (int i = 0; i < 14; i++) {
    float fi = float(i);
    float z = fi * 0.4 - zTravel;
    if (z < 0.1) z += 5.6;
    float pScale = (1.0 / (z * tunnelFov));
    vec2 gUv = uv / pScale;

    float dHex = abs(sdHexagon(gUv, 0.9 * gateWidth)) - 0.02;
    float gateGlow = 0.012 / (abs(dHex) + 0.035);

    vec3 gCol = mix(primaryNeon.rgb, secondaryNeon.rgb, fract(fi * 0.25 + t * 0.2));
    col += gCol * gateGlow * pScale * laserGlow * (0.8 + beat * 0.5);
  }

  // Sweeping V-fan concert laser beams
  float fanL = abs(uv.x * 1.8 + uv.y - 0.1);
  float fanR = abs(-uv.x * 1.8 + uv.y - 0.1);
  float laserCore = (0.005 / (fanL + 0.015)) + (0.005 / (fanR + 0.015));
  col += primaryNeon.rgb * laserCore * (0.5 + 0.5 * sin(uv.y * 10.0 + t * 4.0));

  // Floor reflective grid hint
  if (uv.y < -0.2) {
    float fDepth = -0.2 / uv.y;
    float fGrid = abs(fract(uv.x * fDepth * 3.0) - 0.5);
    col += secondaryNeon.rgb * (0.008 / (fGrid + 0.03)) * (1.0 / (fDepth + 0.5)) * 0.4;
  }

  col = clamp(col / (1.0 + col * 0.25), 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
