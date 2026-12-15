/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserBloom", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gateSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "tunnelFOV", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.8, "MAX": 2.5 },
    { "NAME": "strobeFlash", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.4;

  // Perspective 3D tunnel depth projection
  float r = length(uv) + 1e-4;
  vec2 p = uv / (r * tunnelFOV);
  float z = (1.0 / r) + tLoop * 8.0;

  // Mirror symmetry along vertical axis for stadium laser vibe
  vec2 symUV = vec2(abs(uv.x), uv.y);

  // Sweeping X-wing lasers
  float laser1 = smoothstep(0.015, 0.0, abs(symUV.x - symUV.y * (1.2 + 0.3 * sin(tLoop * 6.2831853))));
  float laser2 = smoothstep(0.02, 0.0, abs(symUV.x - 0.7 + 0.2 * cos(tLoop * 6.2831853 * 2.0)));

  // Repeating Hexagon gate frames
  float zCell = fract(z);
  float gateScale = mix(0.1, 1.8, fract(z * 0.25));
  float hexD = abs(sdHexagon(uv / max(gateScale, 0.05), 0.45));
  float gateGlow = smoothstep(0.08, 0.0, hexD) * smoothstep(0.0, 0.2, gateScale);

  // Neon complementary palette (Cyan & Magenta)
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 magenta = vec3(1.0, 0.05, 0.6);
  vec3 neonCol = mix(cyan, magenta, 0.5 + 0.5 * sin(z * 0.5 + hueShift * 6.2831853));

  // Beam accumulations
  vec3 col = neonCol * gateGlow * 1.5;
  col += cyan * laser1 * 2.2 * (1.0 + beat);
  col += magenta * laser2 * 1.8;

  // Volumetric floor grid reflections
  float floorGrid = smoothstep(0.04, 0.0, abs(fract(p.x * 4.0) - 0.5)) * smoothstep(0.0, -0.4, uv.y);
  col += vec3(0.05, 0.3, 0.7) * floorGrid * 0.8;

  col *= laserBloom * (1.0 + strobeFlash * sin(TIME * 40.0) * 0.3);
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
