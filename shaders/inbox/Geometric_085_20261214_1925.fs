/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryGlow", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "coreGlow", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float bass = (audioBass * 0.5) + pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * 0.4;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscopic polar folding
  float sector = 6.2831853 / symmetry;
  a = mod(a + t * 0.2, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Sacred geometric overlapping nested rings
  float rings = 0.0;
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float rad = fi * (0.08 + bass * 0.02);
    float dCirc = abs(r - rad);
    rings += 0.002 / (dCirc + 0.003);
    
    // Overlapping intersecting satellite circles
    vec2 satPos = vec2(cos(t + fi * 0.8), sin(t + fi * 0.8)) * rad;
    float dSat = abs(length(p - satPos) - rad * 0.5);
    rings += 0.0015 / (dSat + 0.003);
  }
  
  // Polygon spokes
  float spoke = smoothstep(0.015, 0.0, abs(p.y - p.x * tan(t * 0.1)));
  
  vec3 col = rings * primaryGlow.rgb * wireGlow * 0.4;
  col += spoke * coreGlow.rgb * (0.8 + bass * 0.8);
  
  // Center core energy
  float core = 0.02 / (r + 0.02);
  col += core * coreGlow.rgb * (1.0 + bass * 0.5);
  
  // Layer 3 Additive Alpha specification
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
