/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float dist = length(uv);
  float angle = atan(uv.y, uv.x);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.3;
  
  // Inner Gear (clockwise rotation)
  float gear1Ang = angle + t;
  float gear1R = 0.55 + 0.03 * sin(gear1Ang * gearTeeth);
  float dGear1 = abs(dist - gear1R);
  
  // Outer Turbine Blades (counter-clockwise)
  float gear2Ang = angle - t * 0.8;
  float gear2R = 0.78 + 0.04 * cos(gear2Ang * (gearTeeth * 0.75));
  float dGear2 = abs(dist - gear2R);
  
  // 2.5D metallic normals for reactor mechanical chassis
  vec3 n = normalize(vec3(cos(angle) * 0.4, sin(angle) * 0.4, 0.8));
  vec3 l = normalize(vec3(cos(t), sin(t), 0.7));
  float spec = pow(max(dot(reflect(-l, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  
  vec3 metalChassis = vec3(0.12, 0.14, 0.17) * (0.4 + 0.6 * max(dot(n, l), 0.0)) + spec * 0.5;
  
  // Plasma Core Energy Ring
  float coreD = abs(dist - (coreRadius + beat * 0.08));
  float coreGlow = 0.012 / (coreD * coreD + 0.001);
  float innerFill = smoothstep(coreRadius + 0.04, 0.0, dist) * (0.8 + beat * 0.6);
  
  // Reticle crosshair sweeps
  float sweep = 0.002 / (abs(sin(angle * 2.0 + t)) * dist + 0.02);
  
  vec3 pCol = plasmaColor.rgb;
  vec3 lCol = laserColor.rgb;
  if (hueShift > 0.01) {
    pCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift));
    lCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.33, 0.67, 0.0) + hueShift));
  }
  
  vec3 col = vec3(0.01, 0.01, 0.02);
  if (dist > coreRadius && dist < 0.88) {
    col = mix(col, metalChassis, 0.65);
  }
  
  // Emissive laser gears and plasma emission
  col += pCol * (coreGlow * glowPower * 0.04 + innerFill * 0.7);
  col += lCol * (0.008 / (dGear1 + 0.01) * 0.12);
  col += pCol * (0.008 / (dGear2 + 0.01) * 0.12);
  col += lCol * (sweep * 0.06);
  
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
