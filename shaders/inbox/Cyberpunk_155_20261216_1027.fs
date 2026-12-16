/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexSDF(vec2 p, float r) {
  p = abs(p);
  return max(dot(p, vec2(0.8660254, 0.5)), p.y) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBoost * (0.3 + 0.7 * audioBass);
  float zTravel = mod(TIME * speed * 2.5, 4.0);
  float loopAngle = mod(TIME * speed, 8.0) * 0.78539816;

  vec3 col = vec3(0.0);
  float rNorm = length(uv);
  
  // Guard against division by zero at center
  if (rNorm > 0.005) {
    // Volumetric 3D perspective neon gates loop
    for (int i = 1; i <= 14; i++) {
      float zIdx = float(i) * 0.8 / gateDensity;
      float z = mod(zIdx - zTravel, 11.2) + 0.15;
      float scale = 1.0 / z;
      vec2 p = uv * scale;
      
      // Twist and audio deformation along z-axis
      float ang = twist * sin(loopAngle + z * 0.4) + beat * 0.15;
      float cosA = cos(ang), sinA = sin(ang);
      p = mat2(cosA, -sinA, sinA, cosA) * p;

      float d = abs(hexSDF(p, 1.6 + 0.2 * sin(z * 1.5 + loopAngle))) - 0.04;
      float beamGlow = (0.018 * neonGlow) / (max(d, 0.001) + 0.008);
      beamGlow *= smoothstep(11.2, 2.0, z); // Fog fade in distance

      // Interleaving complementary EDM palette
      float colorMix = 0.5 + 0.5 * sin(z * 0.8 + loopAngle);
      vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
      col += gateCol * beamGlow;
    }
    
    // Speed streaking laser rays along the tunnel edges
    float rayAng = atan(uv.y, uv.x);
    float rays = pow(0.5 + 0.5 * cos(rayAng * 6.0 + loopAngle * 2.0), 8.0);
    col += mix(primaryColor.rgb, secondaryColor.rgb, 0.5) * rays * 0.12 * neonGlow / (rNorm + 0.2);
  }

  // Color grade & tone mapping to avoid overburn
  col = col / (1.0 + col * 0.45);
  col = mix(col, col.gbr, hueShift);

  gl_FragColor = vec4(col, 1.0);
}
