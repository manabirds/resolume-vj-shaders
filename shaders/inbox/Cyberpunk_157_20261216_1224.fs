/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "neonSpread", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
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
  float tLoop = fract(TIME * speed / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Mirror symmetry for concert EDM wall
  uv.x = abs(uv.x);

  vec3 finalCol = vec3(0.0);
  float numLayers = tunnelDensity;

  // Seamless repeating z-slices rushing to camera
  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= numLayers) break;
    float zProgress = fract(i / numLayers - tLoop);
    float z = zProgress * 4.0 + 0.25; // Depth separation

    // 3D perspective projection
    vec2 pProj = uv * z;

    // Hexagonal gate geometry
    float gateSize = 0.8 + 0.1 * sin(zProgress * 6.2831853 + phase * 6.2831853);
    float dHex = abs(sdHexagon(pProj, gateSize)) - 0.025;

    // Side laser trusses
    float dTruss = abs(pProj.y - pProj.x * 0.577) - 0.015;
    float d = min(dHex, dTruss);

    // Thick volumetric EDM neon glow
    float glow = (0.015 / (abs(d) + 0.008)) * (1.0 - zProgress * 0.7);
    glow *= (1.0 + beat * 0.6);

    vec3 gateCol = mix(neonCyan.rgb, neonMagenta.rgb, fract(zProgress * 2.0 + hueShift));
    finalCol += gateCol * glow * glowIntensity * (1.0 / z);
  }

  // Central high-energy laser beam
  float centerBeam = 0.003 / (abs(uv.x) + 0.002) * exp(-abs(uv.y) * 2.0);
  finalCol += neonCyan.rgb * centerBeam * 0.4 * (1.0 + beat);

  // Anti-whiteout soft compression
  finalCol = finalCol / (1.0 + finalCol * 0.6);
  gl_FragColor = vec4(finalCol, 1.0);
}
