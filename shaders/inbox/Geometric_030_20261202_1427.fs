/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "SUMMARY": "Sacred geometry kaleidoscopic mandala overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.05 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.3;
  
  st *= zoom;
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Kaleidoscope symmetry
  float sides = floor(complexity);
  float tau = 6.28318530718;
  a = mod(a, tau / sides);
  a = abs(a - tau / (sides * 2.0));
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float finalShape = 0.0;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(0.25 * fi - t);
    float fade = smoothstep(0.0, 0.3, z) * smoothstep(1.0, 0.6, z);
    
    // Geometric polygon rings
    float scale = exp(z * 2.5);
    vec2 sp = p * scale;
    float dist = abs(max(abs(sp.x) * 0.866025 + sp.y * 0.5, abs(sp.y)) - 0.5);
    
    float line = lineWidth / (dist + 0.001);
    line = pow(line, 1.2) * fade;
    
    vec3 ringColor = hsv2rgb(vec3(hueShift + fi * 0.15 + t * 0.1, 0.8, 1.0));
    col += ringColor * line * glowIntensity;
  }
  
  // Center glowing mandala core
  float core = 0.003 / (abs(r - 0.1 * sin(t * 2.0 + a * sides)) + 0.002);
  col += hsv2rgb(vec3(hueShift, 0.6, 1.0)) * core * glowIntensity * 0.5;
  
  // Soft highlight compression and dark background enforcement
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  
  gl_FragColor = vec4(col, clamp(luma * 1.5, 0.0, 1.0));
}