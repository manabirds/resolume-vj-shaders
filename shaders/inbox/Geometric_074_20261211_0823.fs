/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + loopT * 0.25;
  
  float sector = 6.2831853 / symmetry;
  a = mod(a, sector) - 0.5 * sector;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  for (int i = 1; i <= 5; i++) {
    float fi = float(i);
    float radius = fi * 0.08 + beat * 0.015;
    float ring = abs(r - radius) - lineWidth;
    float radialLine = abs(p.y) - (lineWidth * 0.75);
    float flower = abs(length(p - vec2(radius, 0.0)) - radius * 0.5) - lineWidth;
    
    float d = min(ring, min(radialLine, flower));
    float glow = (0.003 / (max(d, 0.0005) + 0.008)) * glowPower;
    vec3 beamCol = mix(primaryColor.rgb, vec3(1.0, 0.3, 0.8), fract(fi * 0.2 + hueShift));
    col += beamCol * glow;
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
