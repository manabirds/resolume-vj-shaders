/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Speed Tunnel of Hexagon Neon Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "bloomGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.866025 + p.y * 0.5);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) + audioBass * 0.5;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float speedZ = mod(TIME * speed * 2.0, 1.0);
  
  for (int i = 1; i <= 14; i++) {
    float fi = float(i);
    float z = mod(fi / gateDensity - speedZ, 1.0);
    float scale = 0.08 / (z + 0.05);
    
    vec2 p = uv * scale;
    float rot = fi * 0.15 + sin(cycle) * 0.3;
    float c = cos(rot); float s = sin(rot);
    p = vec2(c * p.x - s * p.y, s * p.x + c * p.y);
    
    float d = abs(hexDist(p) - 1.0);
    float glow = gateWidth / (d + 0.015);
    
    vec3 gateCol = (mod(fi, 2.0) < 1.0) ? laserColor.rgb : accentColor.rgb;
    col += gateCol * glow * (1.0 - z) * 0.35;
  }
  
  float centerLaser = 0.005 / (abs(uv.x * uv.y) + 0.003);
  col += laserColor.rgb * centerLaser * (0.3 + beat * 0.5);
  col *= bloomGain * (1.0 + beat * 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
