/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.05, "MAX": 0.4 }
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

float map(vec3 p, float t) {
  // Sacred geometry tunnel SDF
  p.xy *= rot(p.z * 0.15 * twist + t * 0.2);
  float r = length(p.xy);
  float a = atan(p.y, p.x);
  
  // Kaleidoscope fold
  float n = floor(symmetry);
  float sector = 2.0 * PI / n;
  a = mod(a + 0.5 * sector, sector) - 0.5 * sector;
  vec2 kp = vec2(cos(a), sin(a)) * r;
  
  // Tunnel surface distance with concentric polygonal rings
  float tunnelRadius = 2.4 + 0.3 * sin(p.z * 0.8 - t * 1.5 * speed);
  float d = -(r - tunnelRadius);
  
  // Wireframe structural ribs
  float zMod = mod(p.z - t * 2.0 * speed, 1.0) - 0.5;
  float ribs = length(vec2(zMod, kp.y * 0.4)) - 0.08;
  
  // Sacred geometric internal fractal spokes
  vec2 sp = kp;
  sp.x -= tunnelRadius * 0.65;
  sp *= rot(PI * 0.25);
  float spoke = max(abs(sp.x), abs(sp.y)) - 0.06 * complexity;
  
  // Pulse breathing scale
  float beat = 0.5 + 0.5 * sin(t * 3.0) * pulse;
  spoke -= beat * 0.03;
  
  float geom = min(ribs, spoke);
  return min(max(d, geom), r - 0.4); // Keep camera ray center clear
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  // Camera setup along tunnel axis
  vec3 ro = vec3(0.0, 0.0, t * 2.0);
  vec3 rd = normalize(vec3(uv, 1.25));
  rd.xy *= rot(sin(t * 0.3) * 0.2);
  
  // Raymarching
  float dist = 0.0;
  float totalDist = 0.5;
  float glow = 0.0;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 36; i++) {
    vec3 p = ro + rd * totalDist;
    dist = map(p, t);
    
    // Accumulate glowing sacred geometry lines
    glow += exp(-abs(dist) * 8.0) * (0.04 * glowIntensity);
    
    if (dist < 0.005 || totalDist > 20.0) break;
    totalDist += max(dist * 0.55, 0.04);
  }
  
  if (totalDist < 20.0) {
    vec3 p = ro + rd * totalDist;
    // Quick normal estimate
    vec2 e = vec2(0.015, 0.0);
    vec3 n = normalize(vec3(
      map(p + e.xyy, t) - map(p - e.xyy, t),
      map(p + e.yxy, t) - map(p - e.yxy, t),
      map(p + e.yyx, t) - map(p - e.yyx, t)
    ));
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), -0.8));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
    
    float hue = fract(hueShift + p.z * 0.04 + length(p.xy) * 0.1);
    vec3 baseCol = hsv2rgb(vec3(hue, 0.85, 0.9));
    col = baseCol * (diff * 0.7 + 0.3) + vec3(1.0, 0.95, 0.8) * spec * 0.7;
  }
  
  // Add vibrant spectral glow
  vec3 glowCol = hsv2rgb(vec3(fract(hueShift + totalDist * 0.06), 0.75, 1.0));
  col += glowCol * glow;
  
  // Atmospheric depth fog (fade to deep black)
  float fog = 1.0 - exp(-totalDist * fogDensity);
  col = mix(col, vec3(0.008, 0.005, 0.02), clamp(fog, 0.0, 1.0));
  
  // Highlight tone mapping to prevent harsh blowout
  col = col / (1.0 + col * 0.55);
  col = pow(col, vec3(0.95));
  
  gl_FragColor = vec4(col, 1.0);
}