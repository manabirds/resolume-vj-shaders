/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Hex Gate Tunnel",
  "CREDIT": "Resolume VJ Specialist",
  "CATEGORIES": ["Tunnel", "Geometry", "Festival"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserFans", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec2 rotate(vec2 p, float a) {
  float s = sin(a), c = cos(a);
  return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  
  // Audio & Phase responsive beat pulse
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;
  float bass = (audioBass * 0.4 + beat) * 0.5;
  
  // 3D Perspective Ray Projection
  vec3 col = vec3(0.0);
  float zTravel = (TIME * speed * 2.2 + phase * 0.5);
  
  // Multi-slice fast tunnel iteration (accumulated volumetric gates)
  for (int i = 1; i <= 24; i++) {
    float fi = float(i);
    float z = fract((fi / 24.0) - zTravel * 0.15);
    float depth = z * 10.0 + 0.25;
    float scale = 1.0 / depth;
    
    // Projected UV per depth gate
    vec2 p = uv * depth;
    float angle = z * 3.14159 * twistAmount + (TIME * 0.2 * speed);
    p = rotate(p, angle);
    
    // Hexagonal gate distance
    float hexRadius = 1.6 + sin(depth * gateDensity * 1.5 + TIME) * 0.2 + bass * 0.4;
    float d = abs(sdHexagon(p, hexRadius)) - 0.035;
    
    // Sharp neon core + atmospheric volumetric bloom
    float beam = 0.012 / (max(d, 0.001) + 0.008);
    float halo = 0.04 / (abs(d) + 0.18);
    float intensity = (beam + halo) * smoothstep(10.0, 1.5, depth) * glowIntensity;
    
    // Alternating neon colors
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(fi * 0.6 + TIME) * 0.5 + 0.5);
    col += gateCol * intensity * (0.45 / float(i) + 0.06);
  }
  
  // V-shaped concert laser fans from the vanishing center
  if (laserFans > 0.01) {
    vec2 luv = uv;
    float ang = atan(luv.y, abs(luv.x));
    for (int k = 0; k < 4; k++) {
      float fAngle = 0.35 + float(k) * 0.22 + sin(TIME * 1.5 + float(k)) * 0.08;
      float laserDist = abs(ang - fAngle) * r;
      float laser = 0.003 / (laserDist + 0.005) * smoothstep(0.08, 0.9, r);
      vec3 laserCol = mix(secondaryColor.rgb, primaryColor.rgb, float(k) * 0.33);
      col += laserCol * laser * laserFans * (0.8 + bass);
    }
  }
  
  // Center vanishing depth fog
  col *= smoothstep(0.02, 0.22, r);
  
  // Global Hue Shift
  if (hueShift > 0.001) {
    col = hsv2rgb(vec3(fract(hueShift + 0.5), 0.85, 1.0)) * max(col.r, max(col.g, col.b));
  }
  
  // High-contrast tonemap to prevent whiteout
  col = col / (1.0 + col * 0.5);
  
  // Layer 3 Add/Screen safe transparent alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}