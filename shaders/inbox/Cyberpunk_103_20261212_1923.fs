/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelRate", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.0);

  // Seamless high-speed Hexagonal Gate progression
  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float z = fract(fi / 8.0 - (t / 6.2831853) * tunnelRate / 8.0);
    if (z <= 0.01) continue;

    float scale = (1.0 - z) * (1.8 + beat * 0.4);
    vec2 p = uv / max(0.001, scale);
    float dHex = abs(sdHexagon(p, gateWidth)) - 0.035;
    float beam = exp(-dHex * 35.0) * smoothstep(0.0, 0.2, z) * (1.0 - z);

    vec3 gateCol = mix(neonCyan.rgb, neonMagenta.rgb, fract(fi * 0.25 + t * 0.1));
    col += gateCol * beam * 1.2;
  }

  // Symmetric concert laser fans
  vec2 mUv = vec2(abs(uv.x), uv.y);
  float fan1 = abs(sin(atan(mUv.y + 0.3, mUv.x) * 12.0 + t));
  float fanBeam = smoothstep(0.92, 0.99, fan1) * exp(-length(uv) * 1.5);
  col += neonCyan.rgb * fanBeam * (0.8 + beat * 0.8);

  // Horizon grid reflection
  if (uv.y < -0.15) {
    float depth = -0.3 / (uv.y + 0.15);
    float gridX = abs(fract(uv.x * depth * 2.0 + 0.5) - 0.5);
    float gridZ = abs(fract(depth * 0.4 - t * 0.8) - 0.5);
    float gridLines = smoothstep(0.08, 0.01, min(gridX, gridZ)) * exp(-depth * 0.15);
    col += mix(neonMagenta.rgb, neonCyan.rgb, 0.5) * gridLines * 0.6;
  }

  col *= laserGlow;
  gl_FragColor = vec4(col, 1.0);
}
