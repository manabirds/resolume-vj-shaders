/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed Mainstage EDM Neon Gate Tunnel Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdRegularPolygon(vec2 p, float r, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  // Perspective projection into Z
  float z = 1.0 / max(r, 0.04);
  float zTravel = z - (TIME * speed * 2.0 + phase * 0.5);
  float zCell = mod(zTravel, gateRepeat);

  // Centered polygon gate tunnel cross-section
  vec2 pT = (uv * z);
  float polyD = abs(sdRegularPolygon(pT, 1.8, floor(symmetry))) - 0.05;
  float gateBeam = (0.025 / (abs(polyD) + 0.015)) * laserGlow;

  // Gate slice markers rushing forward
  float gateSlice = smoothstep(0.12, 0.0, abs(zCell - gateRepeat * 0.5));
  gateBeam *= (0.4 + 1.2 * gateSlice + 0.5 * audioBass);

  // Concert laser fans
  float laserFan = pow(abs(cos(atan(uv.y, uv.x) * 4.0 + sin(loopT * 2.0) * 0.5)), 24.0);
  float laserVol = laserFan * smoothstep(0.05, 0.5, r) * (0.8 + 0.6 * audioHigh);

  // Electric Cyan & Hot Magenta palette
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 magenta = accentColor.rgb;
  if(hueShift > 0.01) {
    cyan = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + hueShift * 6.2831853);
    magenta = 0.5 + 0.5 * cos(vec3(3.0, 1.0, 5.0) + hueShift * 6.2831853);
  }

  vec3 tunnelCol = mix(cyan, magenta, sin(zTravel * 0.8) * 0.5 + 0.5) * gateBeam;
  tunnelCol += mix(magenta, cyan, 0.5 + 0.5 * cos(loopT)) * laserVol * 1.5;
  tunnelCol *= smoothstep(0.02, 0.25, r); // Keep central vanish point dark and clean

  gl_FragColor = vec4(clamp(tunnelCol, 0.0, 1.0), 1.0);
}
