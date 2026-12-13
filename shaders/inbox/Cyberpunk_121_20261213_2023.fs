/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Festival Neon Hex Gate Tunnel",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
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
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Seamless 8-second time cycle
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopTime * 6.2831853;
  
  vec3 finalColor = vec3(0.0);
  float r = length(uv);
  
  // Perspective Neon Gates looping inward/outward
  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= gateCount) break;
    float zOffset = fract(i / gateCount - loopTime);
    float z = zOffset * 4.0 + 0.08;
    vec2 gateUv = uv * (z * beamSpread * (1.0 - 0.15 * beatPulse));
    
    // Gate twist
    float rot = sin(loopAngle + zOffset * 3.14159) * 0.4;
    float cr = cos(rot), sr = sin(rot);
    gateUv = vec2(gateUv.x * cr - gateUv.y * sr, gateUv.x * sr + gateUv.y * cr);
    
    float d = abs(sdHexagon(gateUv, 0.65)) - 0.02;
    float glow = 0.015 / (abs(d) + 0.005);
    glow *= smoothstep(4.0, 0.5, z) * smoothstep(0.05, 0.2, z);
    
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(i * 0.6 + loopAngle) * 0.5 + 0.5);
    finalColor += gateCol * glow * glowIntensity;
  }
  
  // Symmetric floor & ceiling laser beams
  vec2 suv = abs(uv);
  float laser = 0.004 / (abs(suv.y - suv.x * 0.55 - 0.2 * sin(suv.x * 6.0 + loopAngle)) + 0.01);
  laser *= smoothstep(0.0, 0.8, suv.x);
  finalColor += primaryColor.rgb * laser * 0.45 * (1.0 + beatPulse);
  
  // Central infinite core glow
  finalColor += secondaryColor.rgb * (0.012 / (r + 0.02)) * (0.5 + beatPulse * 0.5);
  
  // Hue shift
  if (hueShift > 0.001) {
    vec3 hsv = vec3(fract(hueShift + 0.5), 0.85, 1.0);
    finalColor = mix(finalColor, hsv2rgb(hsv) * length(finalColor), 0.5);
  }
  
  finalColor = clamp(finalColor, 0.0, 1.2);
  gl_FragColor = vec4(finalColor, 1.0);
}
