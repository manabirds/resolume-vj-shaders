/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM High-Speed Neon Gate Rush",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.866025 + p.y * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.5;

  // Fast 2.5D Perspective Projection
  float r = length(uv) + 0.001;
  float z = 1.0 / r;
  float travel = mod(TIME * speed * 2.0, 1.0);
  
  // Hexagonal neon gates receding toward center
  vec3 col = vec3(0.0);
  for (int i = 0; i < 9; i++) {
    float fi = float(i);
    float gateZ = fract(fi / 9.0 - travel);
    float currentScale = gateZ * (2.8 + beatKick * 0.8);
    if (currentScale < 0.05) continue;

    vec2 gateUV = uv / currentScale;
    // Subtle twist rotation
    float rotAng = sin(loopTau + fi * 0.3) * 0.25;
    mat2 rotM = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
    gateUV = rotM * gateUV;

    float d = abs(hexDist(gateUV) - 0.85);
    float beam = (0.015 / (d + 0.008)) * smoothstep(0.0, 0.3, gateZ) * smoothstep(1.0, 0.7, gateZ);
    
    vec3 gateColor = mix(primaryColor.rgb, accentColor.rgb, fract(fi * 0.2 + loopTau * 0.15));
    col += gateColor * beam * glowIntensity;
  }

  // Laser floor & ceiling mirror grid lines
  float gridLine = smoothstep(0.04, 0.0, abs(fract(uv.x * z * 0.4) - 0.5) / z);
  vec3 laserCol = mix(accentColor.rgb, primaryColor.rgb, 0.5 + 0.5 * sin(loopTau));
  col += laserCol * gridLine * 0.7 * smoothstep(0.1, 0.6, abs(uv.y));

  // Strobe safety (default 0)
  col *= (1.0 + strobe * sin(TIME * 60.0) * 0.5);

  // Soft highlight compression
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
