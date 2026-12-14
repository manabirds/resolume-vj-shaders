/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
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
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float loopProg = fract(TIME * speed * 0.125);
  vec3 col = vec3(0.0);

  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= gateCount) break;
    float zOffset = fract(i / gateCount - loopProg);
    float z = zOffset * 4.0 + 0.25;
    float scale = 1.0 / z;
    float rotAng = z * twistAmount * 0.5 + sin(loopProg * 6.2831853) * 0.3;
    float cR = cos(rotAng); float sR = sin(rotAng);
    mat2 rot = mat2(cR, -sR, sR, cR);
    vec2 p = rot * (uv * z);
    
    float hexD = abs(sdHexagon(p, 1.1 + beatPulse * 0.15)) - 0.02;
    float beam = 0.012 / (max(hexD, 0.0001) + 0.008);
    beam *= smoothstep(4.0, 0.5, z);

    vec3 baseCol = mix(accentColor.rgb, laserColor.rgb, fract(i * 0.3 + hueShift));
    col += baseCol * beam * neonGlow;
  }

  float rad = length(uv);
  col += laserColor.rgb * (0.015 / (rad + 0.05)) * (0.4 + 0.6 * audioHigh);
  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
