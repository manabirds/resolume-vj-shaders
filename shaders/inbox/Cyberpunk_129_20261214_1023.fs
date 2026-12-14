/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.7, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 finalCol = vec3(0.0);
  float numGates = floor(gateCount);

  for (float i = 0.0; i < 16.0; i++) {
    if (i >= numGates) break;
    float zOffset = fract(i / numGates + loopProg);
    float z = zOffset * 4.0 + 0.05;
    float scale = 0.15 + (1.0 - zOffset) * 1.8;

    float rot = sin(loopRad + zOffset * 3.14159) * twist * 0.7;
    float ca = cos(rot), sa = sin(rot);
    vec2 pRot = mat2(ca, -sa, sa, ca) * uv;

    float dHex = abs(sdHexagon(pRot, scale)) - 0.012;
    float glow = 0.008 / (dHex * dHex + 0.0004) * glowIntensity;
    glow *= smoothstep(0.02, 0.15, zOffset) * (1.0 - zOffset * 0.4);

    vec3 cGate = mix(neonColorA.rgb, neonColorB.rgb, fract(zOffset * 2.0 + loopProg));
    finalCol += cGate * glow * (1.0 + beatPulse * 0.8);
  }

  if (laserBeams > 0.05) {
    vec2 laserUV = uv;
    laserUV.x = abs(laserUV.x);
    float fanAngle = 0.35 + sin(loopRad * 2.0) * 0.15;
    vec2 fanDir = vec2(sin(fanAngle), cos(fanAngle));
    float beamDist = abs(dot(laserUV, vec2(fanDir.y, -fanDir.x)));
    float beamGlow = (0.004 / (beamDist * beamDist + 0.0006)) * laserBeams * glowIntensity;
    beamGlow *= smoothstep(0.05, 0.4, length(uv));
    finalCol += neonColorA.rgb * beamGlow * (0.8 + 0.5 * audioHigh);
  }

  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.6);
  gl_FragColor = vec4(finalCol, 1.0);
}
