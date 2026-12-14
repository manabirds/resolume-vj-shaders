/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscope angular folding
  float segment = 6.2831853 / symmetry;
  float foldedA = abs(mod(a + t * 0.5, segment) - segment * 0.5);
  vec2 p = vec2(cos(foldedA), sin(foldedA)) * r;
  
  vec3 col = vec3(0.0);
  
  // Nested polygonal wireframe rings
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float rad = fi * 0.12 * (1.0 + beat * 0.08);
    float rot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * 0.5;
    
    // Polygon edge distance
    float polyAngle = foldedA + rot;
    float polyD = abs(r * cos(mod(polyAngle, segment) - segment * 0.5) - rad);
    
    float glow = (0.003 * glowWidth) / (polyD + 0.004);
    vec3 ringCol = hsv2rgb(fract(vec3(hueShift + fi * 0.12, 0.8, 1.0)));
    col += ringCol * glow;
  }
  
  // Central sacred star seed
  float star = abs(sin(a * symmetry * 0.5 + t * 2.0) * 0.08 + 0.15 - r);
  col += mandalaColor.rgb * (0.004 / (star + 0.005)) * 0.8;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
