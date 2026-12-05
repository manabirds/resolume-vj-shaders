/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": -2.0, "MAX": 2.0 }
  ]
}*/

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.15, 0.45, 0.75);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= 2.2 / max(scale, 0.1);

  float t = TIME * speed * 0.5;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Pulsing dynamic wave
  float breath = 1.0 + 0.15 * pulse * sin(t * 3.0 - r * 4.0);
  r /= breath;

  // N-fold rotational symmetry folding
  float seg = 6.2831853 / symmetry;
  a += twist * r - t * 0.4;
  a = mod(a + seg * 0.5, seg) - seg * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);

  // Multi-layered geometric wireframes
  for (float i = 1.0; i <= 10.0; i += 1.0) {
    if (i > ringCount) break;
    float ringR = i * 0.22;
    
    // Regular polygon edge distance
    float polyAngle = 3.14159265 / symmetry;
    float edgeDist = abs(p.x * cos(polyAngle) + abs(p.y) * sin(polyAngle) - ringR);
    
    // Intersecting orbital circles & spokes
    float circleDist = abs(r - ringR);
    float spokeDist = abs(p.y) * (1.0 + r * 1.5);
    
    float shape = min(edgeDist, min(circleDist, spokeDist));
    
    // Sharp high-contrast glow wireframe
    float beam = 0.0035 / (shape + 0.007);
    beam = pow(beam, 1.2);
    
    vec3 c = palette(i * 0.12 + t * 0.2 + hueShift + r * 0.25);
    col += c * beam * (0.8 + 0.2 * sin(i * 1.5 + t * 2.0));
  }

  // Central sacred prism nucleus
  float core = 0.015 / (r + 0.03);
  col += palette(hueShift + t * 0.5) * core * 0.7;

  // Modest glow and contrast compression
  col *= glowIntensity;
  col = col / (1.0 + col * 0.4); // prevent overblown highlights

  // Clean black background preservation
  col = max(col - 0.015, 0.0);

  // Layer 3 overlay alpha calculation
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}