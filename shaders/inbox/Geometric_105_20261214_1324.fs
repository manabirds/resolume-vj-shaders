/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "fractalIter", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.95, 0.2, 0.85, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Kaleidoscopic polar folding
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / symmetry;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Iterative fractal folding with seamless time circle
  vec2 cT = vec2(cos(loopT), sin(loopT));
  vec3 col = vec3(0.0);
  float scale = 1.0;
  
  for (int i = 0; i < 5; i++) {
    if (float(i) >= fractalIter) break;
    p = abs(p * 1.5) - vec2(0.35 + cT.x * 0.08, 0.25 + cT.y * 0.08);
    float rot = 0.5 + beat * 0.15;
    float cr = cos(rot), sr = sin(rot);
    p = vec2(p.x * cr - p.y * sr, p.x * sr + p.y * cr);
    scale *= 1.5;
    
    float dPoly = abs(max(abs(p.x), abs(p.y)) - 0.25);
    float line = 0.006 / (dPoly + 0.005);
    
    vec3 cGrad = mix(colorA.rgb, colorB.rgb, clamp(float(i) / fractalIter + hueShift, 0.0, 1.0));
    col += cGrad * (line / scale) * glowPower * (1.0 + audioHigh * 0.8);
  }
  
  // Center and edge balancing
  col *= smoothstep(0.02, 0.2, r) * smoothstep(1.3, 0.4, r);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
