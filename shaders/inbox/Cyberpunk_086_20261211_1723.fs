/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelFOV", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gridSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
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
  float progress = fract(TIME * speed * 0.25 + phase);
  float beatDrop = 1.0 + (audioBass * 0.35 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2);
  vec3 finalCol = vec3(0.0);

  for (float i = 0.0; i < 8.0; i += 1.0) {
    float z = fract((i / 8.0) - progress);
    if (z <= 0.01) continue;
    float distScale = 1.0 / (z * tunnelFOV + 0.05);
    vec2 p = uv * distScale * (1.0 / beatDrop);
    float hex = abs(sdHexagon(p, 1.1));
    float beam = 0.012 * distScale / (hex + 0.012 * distScale);
    vec3 c = mix(neonA.rgb, neonB.rgb, fract(i * 0.18 + hueShift));
    finalCol += c * beam * z * z * glowIntensity;
  }

  vec2 floorUV = uv;
  if (abs(floorUV.y) > 0.08) {
    float depth = 1.0 / abs(floorUV.y);
    float xCoord = floorUV.x * depth * gridSpread;
    float zCoord = depth + progress * 8.0;
    float gridLines = smoothstep(0.06, 0.0, abs(fract(xCoord) - 0.5)) + smoothstep(0.06, 0.0, abs(fract(zCoord) - 0.5));
    vec3 floorCol = mix(neonB.rgb * 0.5, neonA.rgb, sin(zCoord * 0.5) * 0.5 + 0.5);
    finalCol += floorCol * gridLines * clamp(1.8 - abs(floorUV.y) * 2.0, 0.0, 1.0) * (0.35 + audioBass * 0.3);
  }

  finalCol += neonA.rgb * (0.015 / (length(uv) + 0.03)) * glowIntensity;
  finalCol = finalCol / (1.0 + finalCol * 0.45);
  gl_FragColor = vec4(finalCol, 1.0);
}
