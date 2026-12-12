/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "laserFans", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv) + 0.0001;
  float pZ = 1.0 / r;
  float zTravel = mod(pZ + TIME * speed * 2.0, tunnelDensity);

  vec2 p = uv * pZ;
  float rot = t * 0.4;
  mat2 mRot = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  p = mRot * p;

  float dGate = abs(sdHex(p, 2.5 + sin(zTravel * 0.8) * 0.3)) - 0.05;
  float gateBloom = (0.05 / (abs(dGate) + 0.04)) * neonGlow * (0.7 + beat * 0.6);

  float a = atan(uv.y, abs(uv.x));
  float fan = pow(abs(cos(a * laserFans + t * 2.0)), 24.0) * (0.5 + 0.5 * beat);
  fan *= smoothstep(0.05, 0.4, r);

  vec3 c1 = primaryNeon.rgb;
  vec3 c2 = secondaryNeon.rgb;
  if (hueShift > 0.01) {
    c1 = mix(c1, c2, hueShift);
    c2 = mix(c2, vec3(1.0, 0.8, 0.1), hueShift);
  }

  vec3 col = c1 * gateBloom * clamp(pZ * 0.2, 0.0, 2.0);
  col += c2 * fan * 1.5;
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(col, 1.0);
}
