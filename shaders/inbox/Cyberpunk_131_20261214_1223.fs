/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bloomGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  float r = length(uv);
  float z = (1.0 / (r * tunnelFov + 0.08)) + (loopT / 6.2831853) * 4.0;
  float cellZ = mod(z, gateRepeat);
  float gateId = floor(z / gateRepeat);

  vec2 p = uv * z;
  float dHex = abs(sdHexagon(p, 1.2)) - 0.08;
  float gateRing = smoothstep(0.08, 0.01, abs(cellZ - gateRepeat * 0.5));
  float gateLine = smoothstep(0.12, 0.01, abs(dHex)) * gateRing;

  float rayA = max(0.0, cos(atan(uv.y, uv.x) * 6.0));
  float laserRay = pow(rayA, 16.0) * smoothstep(0.05, 0.6, r);

  vec3 colA = mix(neonA.rgb, hsv2rgb(vec3(hueShift, 0.85, 1.0)), 0.35);
  vec3 colB = mix(neonB.rgb, hsv2rgb(vec3(fract(hueShift + 0.5), 0.85, 1.0)), 0.35);
  vec3 gateRGB = mix(colA, colB, sin(gateId * 0.8 + loopT) * 0.5 + 0.5);

  vec3 col = vec3(0.01, 0.01, 0.02);
  col += gateRGB * gateLine * bloomGlow * (1.3 + beat * 0.8);
  col += colA * laserRay * bloomGlow * (0.8 + beat * 0.5);

  float centerGlow = 0.005 / (r * r + 0.008) * bloomGlow;
  col += colB * centerGlow * 0.5;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
