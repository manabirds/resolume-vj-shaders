/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "ringPulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float symSectors = floor(symmetry);
  float sector = 6.2831853 / symSectors;
  float ma = mod(a + loopTheta * 0.25, sector) - sector * 0.5;
  vec2 symP = vec2(cos(ma), sin(ma)) * r;
  
  float d1 = abs(symP.y - 0.02 * sin(symP.x * 30.0 * complexity + loopTheta));
  float d2 = abs(r - 0.35 - 0.04 * sin(a * symSectors + loopTheta * 2.0));
  float d3 = abs(r - 0.65 - 0.03 * cos(a * symSectors * 0.5 - loopTheta));
  
  float starDist = abs(cos(a * symSectors * 0.5) * r - 0.2);
  float pulse = pow(0.5 + 0.5 * cos(loopTheta * 2.0), 4.0) * ringPulse + audioBass * 0.5;
  float d4 = abs(r - 0.12 - pulse * 0.06);
  
  float beam = exp(-d1 * 40.0 / glowWidth) * 0.7;
  float rings = exp(-d2 * 50.0 / glowWidth) * 1.0 + exp(-d3 * 45.0 / glowWidth) * 0.8 + exp(-d4 * 60.0 / glowWidth) * 1.2;
  float starPattern = exp(-starDist * 35.0 / glowWidth) * 0.6;
  
  float totalGlow = (beam + rings + starPattern) * smoothstep(0.9, 0.2, r);
  
  vec3 baseCol = hsv2rgb(vec3(fract(coreColor.r + hueShift + r * 0.3 + loopTime), 0.85, 1.0));
  vec3 col = baseCol * totalGlow * 1.3;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
