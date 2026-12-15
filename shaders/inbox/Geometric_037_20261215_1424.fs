/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "iterations", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringPulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * ringPulse;
  
  // Kaleidoscope folding
  float sym = floor(symmetry);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float an = 6.2831853 / sym;
  a = abs(mod(a, an) - 0.5 * an);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.015, 0.015, 0.03);
  int iterCount = int(clamp(iterations, 2.0, 6.0));
  
  for (int i = 0; i < 6; i++) {
    if (i >= iterCount) break;
    float fi = float(i);
    float scale = pow(1.5, fi);
    vec2 sp = p * scale;
    
    // Rotate counter-directions
    float rot = (i % 2 == 0 ? t : -t) * (0.3 + fi * 0.1);
    mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    sp = rotM * sp;
    
    // Ring and polygon SDF
    float ringD = abs(length(sp) - (0.5 + 0.1 * sin(t * 2.0 + fi) + beat * 0.15));
    float polyD = abs(max(abs(sp.x), abs(sp.y)) - 0.35);
    float d = min(ringD, polyD);
    
    vec3 layerCol = hsv2rgb(vec3(fract(fi * 0.18 + hueShift + t * 0.08), 0.8, 1.0));
    col += layerCol * (0.008 / (d * d + 0.002)) * glowWidth * (1.0 / (fi + 1.0));
  }
  
  // Center core glow
  col += hsv2rgb(vec3(hueShift, 0.7, 1.0)) * (0.015 / (r * r + 0.01)) * (0.8 + beat * 0.5);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
