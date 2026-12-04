/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdPoly(vec2 p, float n) {
  float a = atan(p.x, p.y) + PI;
  float r = 2.0 * PI / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  uv *= 1.0 / max(zoom, 0.01);
  
  float t = TIME * speed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Kaleidoscope symmetry
  float n = floor(symmetry);
  float sector = 2.0 * PI / n;
  a = mod(a, sector) - sector * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Tunnel Z perspective
  float z = 0.5 / max(r, 0.02) + t * 1.5;
  p *= rot(z * twist + t * 0.2);
  
  // Sacred geometry repeating pattern
  vec2 grid = fract(p * 2.0 + vec2(0.0, z)) - 0.5;
  float shape1 = abs(sdPoly(grid, 6.0) - 0.25) - wireWidth;
  float shape2 = abs(length(grid) - 0.35) - (wireWidth * 0.5);
  float d = min(shape1, shape2);
  
  // Distance fog & glow
  float edge = smoothstep(0.02, 0.0, d);
  float glow = 0.01 / (abs(d) + 0.015);
  glow = pow(glow, 1.2) * glowIntensity;
  
  // Dynamic coloring
  float hue = fract(hueShift + z * 0.05 + r * 0.3 + sin(t * 0.5) * pulse * 0.2);
  vec3 baseColor = hsv2rgb(vec3(hue, 0.85, 1.0));
  
  // Composite visual
  vec3 col = baseColor * (edge + glow);
  col *= smoothstep(0.0, 0.15, r); // Center vignette depth
  col *= min(r * 1.2, 1.0);        // Edge fade
  
  // Soft peak compression
  col = col / (1.0 + col * 0.3);
  
  gl_FragColor = vec4(col, 1.0);
}