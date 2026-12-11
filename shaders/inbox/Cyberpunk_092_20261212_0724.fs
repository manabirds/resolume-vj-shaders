/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "spreadAngle", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "cyanAccent", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaAccent", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.6;
  
  // Mirror symmetry along vertical axis for concert stage look
  vec2 p = vec2(abs(uv.x), uv.y);
  
  // V-shaped concert laser fans shooting down from top truss
  vec2 source = vec2(0.2, 0.65);
  vec2 dir = p - source;
  float angle = atan(dir.x, -dir.y);
  
  float sweep = sin(loopT) * 0.35 * (1.0 + beat * 0.2);
  float beamDist = sin((angle + sweep) * beamCount);
  float laserBeam = 0.012 / (abs(beamDist) + 0.018);
  laserBeam *= smoothstep(1.6, 0.0, length(dir));
  
  // Rushing high-speed hexagonal tunnel gates
  float zTunnel = mod(loopT * 2.0 - length(uv) * 4.0, 2.0);
  float hexD = max(p.x * 0.866025 + abs(uv.y) * 0.5, abs(uv.y)) - (zTunnel * 0.4 + 0.2);
  float tunnelEdge = 0.015 / (abs(hexD) + 0.02);
  
  vec3 cCyan = hsv2rgb(vec3(fract(hueShift + 0.5), 0.9, 1.0)) * cyanAccent.rgb;
  vec3 cMag = hsv2rgb(vec3(fract(hueShift + 0.85), 0.95, 1.0)) * magentaAccent.rgb;
  
  vec3 col = cCyan * (laserBeam * laserGlow * (1.0 + beat * 0.5));
  col += cMag * (tunnelEdge * laserGlow * 0.8);
  
  // Thick volumetric smoke hazing
  col += (cCyan + cMag) * 0.08 * pow(laserBeam, 0.6);
  
  // Layer 3 strict alpha calculation
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
