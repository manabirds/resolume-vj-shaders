/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reticleScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= reticleScale;
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.5;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float teeth1 = sin(a * gearTeeth + tLoop * 2.0) * 0.02;
  float dRing1 = abs(r - 0.45 - teeth1);
  float g1 = 0.008 / (dRing1 + 0.006);
  
  float teeth2 = sin(a * (gearTeeth * 0.5) - tLoop * 1.5) * 0.025;
  float dRing2 = abs(r - 0.3 - teeth2);
  float g2 = 0.008 / (dRing2 + 0.006);
  
  float crosshair = min(abs(uv.x), abs(uv.y));
  float reticle = 0.003 / (crosshair + 0.005) * step(0.15, r) * step(r, 0.55);
  
  float core = 0.025 / (r + 0.02) * (1.0 + beat * 2.0);
  
  vec3 col = plasmaColor.rgb * (g1 + g2 + reticle * 0.8 + core) * coreGlow;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, alpha);
}
