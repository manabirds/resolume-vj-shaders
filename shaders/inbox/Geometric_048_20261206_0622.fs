/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Sacred Geometry Polygonal Tunnel",
  "CREDIT": "VJ Shader Artist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "tunnelRadius", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.8, "MAX": 3.0 },
    { "NAME": "wireDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Ray direction / tunnel coordinates
  float z = 1.0 / max(r, 0.001);
  float depth = z + t * 2.0;

  // Camera twist along depth
  a += depth * twist * 0.15 + sin(t * 0.5) * 0.2;

  // N-fold kaleidoscopic sacred symmetry
  float sector = 2.0 * PI / floor(symmetry);
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);

  // Polygonal tunnel boundary projection
  vec2 p = vec2(cos(a), sin(a)) * (1.0 / z);
  float polyDist = abs(dot(p, vec2(cos(sector * 0.5), sin(sector * 0.5)))) - (tunnelRadius * 0.2);
  float tunnelEdge = abs(polyDist * z);

  // Sacred geometric lattice patterns along depth
  float gridZ = fract(depth * wireDensity * 0.5) - 0.5;
  float gridA = fract(a * floor(symmetry) / PI * 2.0) - 0.5;
  
  // Concentric polygon rings and diagonal lattice
  float diag1 = abs(fract(depth * 0.4 + a * floor(symmetry) * 0.318) - 0.5);
  float diag2 = abs(fract(depth * 0.4 - a * floor(symmetry) * 0.318) - 0.5);
  float lattice = min(diag1, diag2);

  // Dynamic pulsing rings
  float pulseWave = sin(depth * 1.5 - t * 3.0) * pulse * 0.5 + 0.5;
  float rings = abs(gridZ) - 0.03 * (1.0 + pulseWave);
  float ribs = abs(gridA) - 0.04;

  // Combine glowing wireframes
  float d = min(abs(rings), abs(ribs));
  d = min(d, lattice * 0.8);
  d = min(d, tunnelEdge * 0.3);

  // Emissive glowing lines with depth fog
  float beam = 0.015 / (abs(d) + 0.008);
  float fog = clamp(1.0 - z * 0.018, 0.0, 1.0);
  fog *= smoothstep(0.02, 0.18, r); // Keep central corridor dark/safe

  // Rich color palette with depth shift
  float hue = fract(hueShift + depth * 0.04 + pulseWave * 0.1);
  vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0)) * beam * glowIntensity * fog;

  // Accent secondary rim highlight
  vec3 rimCol = hsv2rgb(vec3(fract(hue + 0.35), 0.6, 1.0));
  col += rimCol * pow(clamp(beam * 0.5, 0.0, 1.0), 2.5) * fog;

  // Vignette & dark background preservation
  col *= smoothstep(1.3, 0.3, r);
  col = col / (1.0 + col * 0.6); // Highlight compression to prevent whiteout

  gl_FragColor = vec4(col, 1.0);
}