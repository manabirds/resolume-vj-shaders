/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Festival Neon Hexagonal Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.75, 1.0] }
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
  float r = length(uv);
  if (r < 0.001) { gl_FragColor = vec4(0.0); return; }

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + 0.6 * audioBass);

  float z = 1.0 / (r + 0.08) - ang * 1.5;
  float zCell = mod(z, 1.0);
  float zId = floor(z);

  float rotAngle = z * twist * 0.3 + sin(ang) * 0.2;
  float cA = cos(rotAngle), sA = sin(rotAngle);
  vec2 rotUV = mat2(cA, -sA, sA, cA) * uv;

  float hexSize = 0.45 / (r + 0.2);
  float hexDist = abs(sdHexagon(rotUV * (1.0 / (r + 0.08)), 0.65));
  float edge = smoothstep(laserWidth * (1.0 + beat * 0.8), 0.0, hexDist);

  vec3 c1 = neonCyan.rgb;
  vec3 c2 = neonMagenta.rgb;
  vec3 gateCol = mix(c1, c2, 0.5 + 0.5 * sin(zId * 1.2 + ang));

  float laserFan = abs(sin(atan(uv.y, uv.x) * 6.0 + ang * 2.0));
  float laserVol = exp(-laserFan * 8.0) * (0.3 + beat * 0.7);

  vec3 col = gateCol * edge * 2.5 * glowIntensity;
  col += mix(c2, c1, laserFan) * laserVol * exp(-r * 2.5) * glowIntensity;
  col += c1 * exp(-r * 5.0) * (0.8 + beat * 1.5) * glowIntensity;

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
