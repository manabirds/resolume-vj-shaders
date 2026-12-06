/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightOrbit", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "specularStrength", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p) {
  float z = p.z;
  p.xy *= rot(z * twist * 0.15);
  // Safe central tunnel core: length(p.xy) < 1.0 is kept empty
  float tunnel = -(length(p.xy) - 1.1);
  
  // Repetition along Z
  float cellZ = 3.0 / density;
  vec3 q = p;
  q.z = mod(q.z + cellZ * 0.5, cellZ) - cellZ * 0.5;
  
  // Industrial segmented blast gates & structural columns
  vec3 bq = abs(q) - vec3(gateWidth, gateWidth * 0.6, 0.45);
  float boxes = max(bq.x, max(bq.y, bq.z));
  
  // Monolithic side trusses
  vec2 sq = abs(p.xy) - vec2(1.8, 1.8);
  float trusses = max(sq.x, sq.y) - 0.25;
  
  float d = max(tunnel, min(boxes, trusses));
  return d;
}

vec3 calcNormal(vec3 p) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    map(p + e.xyy) - map(p - e.xyy),
    map(p + e.yxy) - map(p - e.yxy),
    map(p + e.yyx) - map(p - e.yyx)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  // Safe camera setup: ro at origin, looking directly down Z, keeping tunnel radius empty
  vec3 ro = vec3(0.0, 0.0, t * 2.5);
  vec3 rd = normalize(vec3(uv, 1.25));
  
  float dO = 0.0;
  float hit = 0.0;
  vec3 p;
  
  // Max 38 steps for smooth performance
  for (int i = 0; i < 38; i++) {
    p = ro + rd * dO;
    float dS = map(p);
    if (dS < 0.004) {
      hit = 1.0;
      break;
    }
    if (dO > 28.0) break;
    dO += dS * 0.85;
  }
  
  vec3 color = vec3(0.015, 0.018, 0.025); // Deep high-contrast dark space
  
  // Moving dynamic point light along the tunnel
  vec3 lightPos = vec3(cos(t * 1.5 * lightOrbit) * 1.2, sin(t * 1.2 * lightOrbit) * 1.2, ro.z + 2.5 + sin(t) * 1.0);
  
  if (hit > 0.5) {
    vec3 n = calcNormal(p);
    vec3 l = normalize(lightPos - p);
    vec3 v = normalize(ro - p);
    vec3 h = normalize(l + v);
    
    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(n, h), 0.0), 32.0) * specularStrength;
    float rim = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
    
    // Gunmetal / brushed metal structure
    vec3 baseColor = vec3(0.18, 0.20, 0.23);
    
    // Accent laser-red / electric-cyan neon borders
    vec3 accentColor = hsv2rgb(vec3(fract(0.55 + hueShift + p.z * 0.02), 0.9, 1.0));
    
    // Panel ribbing & circuit details via coords
    float panels = step(0.85, fract(p.z * 1.5 + p.x * 2.0));
    
    color = baseColor * (diff * 0.8 + 0.15);
    color += spec * vec3(0.9, 0.95, 1.0);
    color += rim * accentColor * 1.4;
    color += panels * accentColor * laserGlow * 0.6;
    
    // Distance atmospheric depth
    color = mix(color, vec3(0.01, 0.012, 0.02), smoothstep(5.0, 26.0, dO));
  }
  
  // Central high-energy laser beam running through the empty core safe space
  float beamDist = length(uv);
  vec3 laserBeam = hsv2rgb(vec3(fract(0.55 + hueShift), 0.85, 1.0));
  color += laserBeam * (0.012 / (beamDist + 0.035)) * laserGlow;
  
  // Tone-map highlight compression to prevent harsh clipping
  color = color / (1.0 + color * 0.45);
  
  gl_FragColor = vec4(color, 1.0);
}