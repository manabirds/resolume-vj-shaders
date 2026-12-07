/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "depthScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Polar kaleidoscope coordinate setup
  float r = length(uv);
  r = max(r, 0.001);
  float a = atan(uv.y, uv.x);
  
  // Segment symmetry (Mandala fold)
  float n = floor(symmetry);
  float sector = 6.2831853 / n;
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);

  // Infinite tunnel depth variable
  float t = TIME * speed * 1.5;
  float z = (1.0 / (r * depthScale)) + t;
  
  // Geometry mapping
  float angleMod = a + z * twist * 0.15 + sin(z * 0.5) * 0.2;
  vec2 p = vec2(angleMod * r * 4.0, z);
  
  // Sacred polygon grid lattice
  vec2 grid = fract(p) - 0.5;
  float dHex = max(abs(grid.x) * 0.866025 + abs(grid.y) * 0.5, abs(grid.y));
  float edge = abs(dHex - 0.38);
  
  // Concentric ring ribs
  float ring = abs(fract(z * 0.5) - 0.5);
  edge = min(edge, ring * 0.8);
  
  // Dynamic line thickness & audio expansion
  float width = wireWidth * (1.0 + 0.4 * beatPulse + 0.3 * audioMed);
  float glow = width / (edge + width * 0.4);
  
  // Depth fog & camera safe center falloff
  float depthFog = smoothstep(0.0, 1.2, r) * exp(-r * 0.25);
  float centerFade = smoothstep(0.02, 0.18, r);
  
  // Color palette & harmonics
  float hue = fract(hueShift + z * 0.08 + audioHigh * 0.15);
  vec3 baseCol = hsv(hue, 0.85, 1.0);
  vec3 mixedCol = mix(coreColor.rgb, baseCol, sin(z * 0.3) * 0.5 + 0.5);
  
  // Final color composition with core specular & soft highlight compression
  vec3 col = mixedCol * glow * glowIntensity * depthFog * centerFade;
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(glow * 0.5, 0.0, 1.0), 3.0) * (0.8 + beatPulse * 0.5);
  col = col / (1.0 + col * 0.6);

  gl_FragColor = vec4(col, 1.0);
}