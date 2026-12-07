/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Sacred Geometry Polygonal Kaleidoscope Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Audio & Beat reactive parameters
  float beatPulse = pow(0.5 + 0.5 * cos(phase * TAU), 4.0) * (0.3 + 0.5 * audioBass);
  float t = TIME * speed * 0.8 + beatPulse * 0.2;
  
  // Kaleidoscope folding
  float n = floor(symmetry);
  float sector = TAU / n;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);
  
  // Convert back to folded coordinates
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Perspective tunnel mapping
  float z = 1.0 / max(r, 0.04);
  p = p * z;
  p *= rot(z * twist * 0.3 + t * 0.4);
  
  // Lattice repetition along tunnel depth and perimeter
  vec2 gridUV = vec2(p.x, z * 0.5 - t * 1.5);
  vec2 f = abs(fract(gridUV) - 0.5);
  
  // Polygonal edges & concentric sacred rings
  float d1 = min(f.x, f.y);
  float d2 = abs(f.x - f.y);
  float edge = min(d1, d2);
  
  float ringDist = abs(fract(z * 0.4 - t * 0.8) - 0.5);
  edge = min(edge, ringDist);
  
  // Sharp wire + rich volumetric beam glow
  float wire = smoothstep(wireWidth * 0.4, 0.0, edge);
  float glow = 0.015 / (edge * edge + 0.02) * glowIntensity;
  
  // Dynamic color palette blending
  float colCycle = fract(z * 0.08 + t * 0.15 + hueShift);
  vec3 colA = coreColor.rgb;
  vec3 colB = accentColor.rgb;
  vec3 baseCol = mix(colA, colB, 0.5 + 0.5 * sin(colCycle * TAU + a * 2.0));
  baseCol = hsv2rgb(vec3(colCycle, 0.85, 1.0));
  
  // Compose final beam lighting with deep fog toward center
  float fog = smoothstep(0.04, 0.35, r) * smoothstep(1.5, 0.4, r);
  vec3 col = baseCol * (wire * 2.5 + glow * 1.8) * fog;
  
  // Center energetic core light source
  float centerCore = 0.015 / (r * r + 0.01) * (0.8 + beatPulse * 1.5 + audioHigh * 0.8);
  col += mix(colA, vec3(1.0), 0.7) * centerCore * smoothstep(0.5, 0.0, r);
  
  // Soft tone mapping and dark background preservation
  col = col / (1.0 + col * 0.6);
  
  gl_FragColor = vec4(col, 1.0);
}