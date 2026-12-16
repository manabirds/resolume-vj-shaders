/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed EDM Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelRadius", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.4;
  float loopT = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float tCycle = loopT * 6.2831853;
  
  vec3 finalCol = vec3(0.0);
  float distOrigin = length(uv);
  
  for (float i = 1.0; i <= 16.0; i += 1.0) {
    if (i > gateCount) break;
    float zOffset = fract(i / gateCount + loopT);
    float z = zOffset * 4.0 + 0.15;
    float scale = 1.0 / z;
    vec2 p = uv * scale;
    
    float rot = sin(tCycle + i * 0.4) * 0.25;
    float cr = cos(rot);
    float sr = sin(rot);
    p = mat2(cr, -sr, sr, cr) * p;
    
    float d = abs(sdHexagon(p, tunnelRadius + beatPulse * 0.1)) - 0.02;
    float beam = 0.012 / (abs(d) + 0.012);
    
    float colMix = fract(i * 0.15 + hueShift);
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, colMix);
    gateCol = mix(gateCol, hsv2rgb(vec3(fract(colMix + hueShift), 0.9, 1.0)), 0.3);
    
    float fog = smoothstep(4.0, 0.4, z);
    finalCol += gateCol * beam * fog * (0.8 + beatPulse);
  }
  
  float centralVoid = smoothstep(0.02, 0.18, distOrigin);
  finalCol *= centralVoid * glowIntensity;
  finalCol = clamp(finalCol, 0.0, 1.5);
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.35;
  
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
