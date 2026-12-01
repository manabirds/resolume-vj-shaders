/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Glowing Sacred Geometry Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float r, int n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / float(n);
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Kaleidoscope symmetry
  float N = floor(symmetry);
  float ma = mod(a, 6.2831853 / N);
  ma = abs(ma - 3.14159265 / N);
  vec2 p = vec2(cos(ma), sin(ma)) * r;
  
  // Tunnel coordinates
  float z = 1.0 / (r * tunnelDepth + 0.05);
  vec2 uv = vec2(z + t, ma * 2.0);
  
  vec3 finalColor = vec3(0.0);
  
  // Iterative layered geometry
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float scale = 0.2 + fi * 0.15;
    vec2 pRot = p;
    float rot = t * (0.2 + fi * 0.1) + fi * 0.5;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    pRot = m * pRot;
    
    float d = sdPolygon(pRot, scale, int(N));
    d = abs(sin(d * ringDensity * complexity + t)) - 0.02;
    d = abs(d);
    
    float glow = 0.008 / (d + 0.005);
    
    vec3 col = hsv2rgb(vec3(hueShift + fi * 0.15 + r * 0.3 + t * 0.1, 0.8, 1.0));
    finalColor += col * glow * exp(-r * 1.5) * (1.0 / (fi + 1.0));
  }
  
  // Center core light
  float core = 0.02 / (r + 0.02);
  finalColor += hsv2rgb(vec3(hueShift, 0.5, 1.0)) * core * 0.5;
  
  finalColor *= glowIntensity;
  
  // Soft highlight compression & dark threshold
  finalColor = finalColor / (1.0 + finalColor);
  finalColor = max(finalColor - vec3(0.02), 0.0);
  
  gl_FragColor = vec4(finalColor, 1.0);
}