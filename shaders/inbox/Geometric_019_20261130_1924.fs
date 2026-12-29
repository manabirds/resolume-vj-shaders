/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite sacred geometry mandala tunnel with glowing wireframe aesthetics.",
  "CREDIT": "Resolume ISF Creator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float r, int n) {
  float a = atan(p.x, p.y) + PI;
  float b = 6.28318530718 / float(n);
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  float r = length(st);
  float a = atan(st.y, st.x) + t * rotationSpeed;
  
  // Kaleidoscope fold
  float N = floor(symmetry);
  float sideAngle = 2.0 * PI / N;
  a = mod(a, sideAngle) - sideAngle * 0.5;
  st = vec2(cos(a), sin(a)) * r;
  
  // Tunnel coordinates
  float z = 1.0 / (r + 0.001) * tunnelDepth + t;
  vec2 uv = vec2(a / PI, z);
  
  vec3 color = vec3(0.0);
  float accGlow = 0.0;
  
  // Layered glowing polygonal geometry inside tunnel
  for (int i = 0; i < 8; i++) {
    float stepIndex = float(i);
    float zSlice = floor(z) + stepIndex * 0.25;
    float localZ = fract(z + stepIndex * 0.25) - 0.5;
    
    vec2 p = st * (1.0 + stepIndex * 0.3) * (1.0 / (r + 0.1));
    float polyDist = abs(sdPolygon(p, 0.4 + 0.1 * sin(zSlice + t), int(N)));
    
    // Line rendering with depth fading
    float dist = abs(polyDist) + 0.001;
    float depthFade = smoothstep(6.0, 0.0, zSlice - z);
    float edge = lineThickness / dist;
    
    // Color calculation
    vec3 baseCol = hsv2rgb(vec3(hueShift + zSlice * 0.05 + t * 0.05, 0.8, 1.0));
    accGlow += edge * depthFade * 0.15;
    color += baseCol * edge * depthFade * 0.08;
  }
  
  // Apply glow intensity and compressive soft clamping to prevent whiteout
  color *= glowIntensity;
  color = (1.0 - exp(-color * 1.3));
  
  // Dark vignette background
  color *= smoothstep(1.2, 0.1, r);
  
  gl_FragColor = vec4(color, 1.0);
}