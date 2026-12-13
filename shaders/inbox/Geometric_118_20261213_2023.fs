/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Kaleidoscopic Mandala",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "petals", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.75, 0.2, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopTime * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Polar kaleidoscope symmetry
  float sector = 6.2831853 / petals;
  a = mod(a + loopAngle * 0.5, sector) - 0.5 * sector;
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 col = vec3(0.0);
  
  // Multi-layered concentric sacred polygons
  for (float i = 1.0; i <= 6.0; i += 1.0) {
    if (i > complexity) break;
    float rad = 0.12 * i * (1.0 + 0.08 * sin(loopAngle + i) + 0.05 * beatPulse);
    
    // Rotated ring coordinates
    float spin = loopAngle * (mod(i, 2.0) == 0.0 ? -0.4 : 0.4) * i;
    vec2 rp = vec2(p.x * cos(spin) - p.y * sin(spin), p.x * sin(spin) + p.y * cos(spin));
    
    float ringDist = abs(length(rp) - rad);
    float petalDist = abs(rp.x * 0.866 - abs(rp.y) * 0.5 - rad * 0.5);
    float shapeD = min(ringDist, petalDist) - 0.003;
    
    float glow = 0.006 / (abs(shapeD) + 0.0035);
    vec3 c = mix(primaryColor.rgb, accentColor.rgb, sin(i * 1.2 + loopAngle) * 0.5 + 0.5);
    col += c * glow * glowIntensity;
  }
  
  // Interlocking star rays
  float rays = abs(sin(atan(uv.y, uv.x) * petals * 0.5 + loopAngle));
  col += accentColor.rgb * pow(rays, 8.0) * smoothstep(0.8, 0.0, r) * 0.25;
  
  // Center core halo
  col += primaryColor.rgb * (0.01 / (r + 0.02)) * (0.6 + 0.4 * beatPulse);
  
  if (hueShift > 0.001) {
    col = mix(col, col.gbr, hueShift);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.2), 1.0);
}
