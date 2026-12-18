/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel with High Negative Space",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.7, 0.1, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscopic fold
  float sector = 6.2831853 / symmetry;
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 accum = vec3(0.0);
  
  for (int i = 1; i <= 6; i++) {
    if (float(i) > rings) break;
    float fi = float(i);
    float rad = fi * 0.12 * (1.0 + beat * 0.08);
    
    // Intersecting rotated polygons
    float angleOffset = t * (mod(fi, 2.0) == 0.0 ? 0.4 : -0.4);
    vec2 rotP = mat2(cos(angleOffset), -sin(angleOffset), sin(angleOffset), cos(angleOffset)) * p;
    
    float poly = abs(abs(rotP.x) + abs(rotP.y) - rad) - 0.003;
    float circle = abs(r - rad) - 0.002;
    
    float d = min(poly, circle);
    float line = (0.004 * glowWidth) / (abs(d) + 0.003);
    
    vec3 c = mix(primaryColor.rgb, accentColor.rgb, sin(fi * 0.8 + t + hueShift * 6.28) * 0.5 + 0.5);
    accum += c * line;
  }
  
  // Outer edge soft vignette
  accum *= smoothstep(0.9, 0.3, r);
  
  float luma = max(accum.r, max(accum.g, accum.b));
  accum *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(accum, alpha);
}
