/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelZRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "neonBloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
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
  float beatThrust = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.5;

  // Perspective ray forward motion (Strict loop wrap modulo repeat)
  float zTravel = TIME * speed * 2.0;
  float zWrap = mod(zTravel, tunnelZRepeat);

  vec3 accum = vec3(0.0);
  float rCenter = length(uv);
  if (rCenter > 0.01) {
    for (float i = 1.0; i <= 12.0; i += 1.0) {
      // Depth slice from camera outward
      float z = i * tunnelZRepeat - zWrap;
      if (z <= 0.05) z += 12.0 * tunnelZRepeat;

      // 3D perspective projection to 2D screen
      vec2 gateUV = uv * z;
      float dHex = abs(sdHexagon(gateUV, gateWidth * (1.0 + beatThrust * 0.15))) - 0.03;

      // Thick concert volumetric neon bloom
      float bloom = (0.022 / (abs(dHex) + 0.025)) * neonBloom * (1.0 / (z * 0.25 + 0.8));
      vec3 colGate = mix(primaryNeon.rgb, secondaryNeon.rgb, fract(i * 0.3 + hueShift));
      accum += colGate * bloom;
    }
  }

  // Laser grid floor & ceiling perspective lines
  float pY = abs(uv.y);
  if (pY > 0.1) {
    float fDepth = 0.5 / pY;
    float fGridX = abs(fract(uv.x * fDepth * 2.0) - 0.5);
    float fGridZ = abs(fract(fDepth - zTravel) - 0.5);
    float gridLine = smoothstep(0.46, 0.5, max(fGridX, fGridZ)) * smoothstep(0.0, 0.4, pY);
    accum += secondaryNeon.rgb * gridLine * 0.4 * neonBloom;
  }

  // Anti-whiteout highlight soft ceiling
  accum = accum / (1.0 + accum * 0.35);
  gl_FragColor = vec4(clamp(accum, 0.0, 1.0), 1.0);
}
