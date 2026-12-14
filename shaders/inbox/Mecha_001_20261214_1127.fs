/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.4 + 0.6 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float g1Rot = a + loopAngle;
  float tooth1 = sin(g1Rot * gearTeeth);
  float rGear1 = 0.48 + 0.035 * clamp(tooth1 * 4.0, -1.0, 1.0);
  float ring1 = smoothstep(0.015, 0.0, abs(r - rGear1) - 0.02);
  
  float g2Rot = a - loopAngle * 1.5;
  float tooth2 = sin(g2Rot * (gearTeeth * 1.5));
  float rGear2 = 0.37 + 0.025 * clamp(tooth2 * 4.0, -1.0, 1.0);
  float ring2 = smoothstep(0.015, 0.0, abs(r - rGear2) - 0.015);
  
  float coreDist = abs(r - coreRadius * (1.0 + beat * 0.15));
  float corePlasma = (0.015 / (coreDist + 0.01)) * (1.0 + beat * 1.2);
  
  float crosshair = smoothstep(0.003, 0.0, min(abs(uv.x), abs(uv.y))) * step(0.12, r) * step(r, 0.55);
  
  vec3 pCol = primaryColor.rgb;
  vec3 aCol = accentColor.rgb;
  if (hueShift > 0.001) {
    pCol = mix(pCol, pCol.gbr, hueShift);
    aCol = mix(aCol, aCol.brg, hueShift);
  }
  
  vec3 col = vec3(0.0);
  col += (ring1 + ring2) * vec3(0.5, 0.65, 0.8) * 0.9;
  col += ring1 * pCol * 0.8;
  col += ring2 * aCol * 0.7;
  col += corePlasma * pCol * 1.2;
  col += crosshair * aCol * 0.9;
  
  float innerSun = smoothstep(coreRadius * 0.6, 0.0, r) * (1.0 + beat * 1.5);
  col += innerSun * mix(pCol, vec3(1.0), 0.7);
  
  col *= glowIntensity;
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
