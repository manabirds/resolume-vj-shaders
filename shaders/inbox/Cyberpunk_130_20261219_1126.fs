/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Mainstage Neon Gates",
  "DESCRIPTION": "High-speed 3D perspective neon festival gates loop",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uTunnelFOV", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGateDensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uBloomGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagonPrism(vec2 p, float r) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 ro = vec3(0.0, 0.0, loopProgress * 4.0);
  vec3 rd = normalize(vec3(uv * uTunnelFOV, 1.0));

  vec3 col = vec3(0.0);
  float cellSpacing = 1.0 / uGateDensity;

  for (int i = 1; i <= 24; i++) {
    float stepDist = float(i) * 0.7;
    vec3 p = ro + rd * stepDist;
    float gateZ = floor(p.z / cellSpacing) * cellSpacing;
    float distZ = abs(p.z - (gateZ + cellSpacing * 0.5));
    
    // Gate shape
    float hex = abs(sdHexagonPrism(p.xy, 1.4 + sin(gateZ * 0.5) * 0.3));
    float gateThickness = smoothstep(0.12, 0.0, distZ);
    float edge = (0.02 * uBloomGlow) / (hex + 0.015);

    float gateIndex = floor((gateZ) / cellSpacing);
    vec3 neonColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.05, 0.6), 0.5 + 0.5 * sin(gateIndex * 1.5 + hueShift * 6.283));
    float fog = exp(-stepDist * 0.12);

    col += neonColor * (edge * gateThickness) * fog * (1.0 + kick * 0.8);
  }

  // Stage central horizon light
  col += vec3(0.2, 0.05, 0.4) * exp(-length(uv) * 4.0);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
