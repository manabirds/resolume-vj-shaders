/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 0.9 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 50.0, "MIN": 10.0, "MAX": 90.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.05, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Orbiting 3D point light
  vec3 lightPos = vec3(cos(loopT) * 0.6, sin(loopT) * 0.6, 0.5);
  vec3 V = vec3(0.0, 0.0, 1.0);
  
  // Outer Gear 1 (Clockwise)
  float a1 = a + loopT * 0.5;
  float gear1 = r - (coreRadius + 0.06 * sin(a1 * gearTeeth));
  float dGear1 = abs(gear1) - 0.025;
  
  // Inner Gear 2 (Counter-clockwise)
  float a2 = a - loopT * 0.75;
  float gear2 = r - (coreRadius * 0.65 + 0.04 * sin(a2 * (gearTeeth * 0.75)));
  float dGear2 = abs(gear2) - 0.02;
  
  // Turbine blades in middle ring
  float blades = abs(sin(a1 * 8.0)) * smoothstep(0.05, 0.0, abs(r - coreRadius * 0.85) - 0.03);
  
  // 2.5D SDF Normals for metallic gear shading
  vec3 N1 = normalize(vec3(uv.x, uv.y, 0.25));
  vec3 L = normalize(lightPos - vec3(uv, 0.0));
  vec3 H = normalize(L + V);
  float spec = pow(max(0.0, dot(N1, H)), specularPower) * (1.1 + audioHigh * 0.7);
  
  vec3 col = vec3(0.0);
  
  // Sharp metallic rims
  float gearEdge = smoothstep(0.015, 0.0, dGear1) + smoothstep(0.012, 0.0, dGear2);
  col += vec3(0.8, 0.85, 0.95) * gearEdge * (0.3 + spec * 1.2);
  col += coreColor.rgb * blades * 1.2;
  
  // Inner Glowing Plasma Core
  float coreBall = smoothstep(coreRadius * 0.45, 0.0, r);
  float plasmaRing = 0.01 / (abs(r - coreRadius * 0.35) + 0.008);
  col += mix(coreColor.rgb, plasmaColor.rgb, 0.5 + 0.5 * sin(loopT + r * 10.0)) * (coreBall * 0.8 + plasmaRing * 0.6) * glowGain * (1.0 + beat * 0.8);
  
  // Center negative space & outer mask
  col *= smoothstep(1.2, 0.35, r);
  
  // Layer 3 Max-channel Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
