/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "latticeDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseDepth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.15, 0.45, 0.75);
  return a + b * cos(6.28318 * (c * t + d + hueShift));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float map(vec3 p) {
  float z = p.z;
  p.xy *= rot(z * tunnelTwist * 0.4);
  float r = length(p.xy);
  float a = atan(p.y, p.x);
  float sym = floor(symmetry);
  float sector = 6.283185 / sym;
  a = mod(a + 0.5 * sector, sector) - 0.5 * sector;
  p.xy = vec2(cos(a), sin(a)) * r;

  // Maintain a safe corridor around camera ray origin
  float tunnelWall = abs(r - (2.2 + sin(z * 1.5 + TIME * speed * 2.0) * 0.3 * pulseDepth));
  
  // Wireframe lattice grid along the perimeter
  vec2 grid = abs(fract(vec2(a * sym * 0.5, z * latticeDensity)) - 0.5);
  float wire = min(grid.x, grid.y);
  
  return max(tunnelWall - 0.15, wire - wireWidth);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  // Camera moving down the tunnel, safe centered origin
  vec3 ro = vec3(0.0, 0.0, t * 2.0);
  vec3 rd = normalize(vec3(uv * rot(sin(t * 0.5) * 0.2), 1.0));

  float travel = 0.5;
  float glow = 0.0;
  vec3 col = vec3(0.01, 0.01, 0.02);

  for (int i = 0; i < 38; i++) {
    vec3 p = ro + rd * travel;
    float d = map(p);
    glow += exp(-d * 8.0) * (0.04 + 0.02 * sin(p.z * 2.0));
    if (d < 0.02 || travel > 18.0) break;
    travel += max(d * 0.6, 0.05);
  }

  vec3 hitPos = ro + rd * travel;
  if (travel < 18.0) {
    vec3 baseCol = palette(hitPos.z * 0.08 + t * 0.1);
    float fog = exp(-travel * 0.12);
    col = baseCol * fog * 1.4;
  }

  vec3 glowCol = palette(hitPos.z * 0.05 + 0.3) * glow * glowIntensity;
  col += glowCol;

  // Dynamic central sacred star
  float centerDist = length(uv);
  float star = max(0.0, 1.0 - centerDist * 3.5);
  col += palette(0.8) * pow(star, 4.0) * 0.45;

  // High-contrast compression without blowing out to pure white
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}