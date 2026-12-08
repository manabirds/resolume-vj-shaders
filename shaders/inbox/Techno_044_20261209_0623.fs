/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "specularPow", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec2 map(vec3 p) {
  float id = 0.0;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Central tunnel clearance safety: length(p.xy) >= 1.0 guaranteed by layout
  vec3 cP = p;
  cP.z = mod(cP.z + 2.0, 4.0) - 2.0;
  
  // Sliding brutalist blast monoliths on X
  float slide = gateSpread + beatPulse * 0.4;
  vec3 mP = cP;
  mP.x = abs(mP.x) - (1.6 + slide);
  float monoliths = box(mP, vec3(0.55, 1.9, 0.9)) - 0.05;
  
  // Horizontal heavy lintel blocks
  vec3 hP = cP;
  hP.y = abs(hP.y) - 1.8;
  float lintel = box(hP, vec3(2.5, 0.35, 0.8)) - 0.03;
  
  // High-tension laser conduits / rim edges
  vec3 rP = cP;
  rP.x = abs(rP.x) - (1.05 + slide * 0.3);
  rP.y = abs(rP.y) - 0.95;
  float conduits = max(box(rP, vec3(0.06, 0.06, 2.0)), -(length(p.xy) - 1.1));

  float d = min(monoliths, lintel);
  if (conduits < d) {
    d = conduits;
    id = 1.0; // Emissive wire / neon conduit
  }
  return vec2(d, id);
}

vec3 calcNormal(vec3 p) {
  vec2 e = vec2(0.002, 0.0);
  return normalize(vec3(
    map(p + e.xyy).x - map(p - e.xyy).x,
    map(p + e.yxy).x - map(p - e.yxy).x,
    map(p + e.yyx).x - map(p - e.yyx).x
  ));
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  float t = TIME * speed * 2.0;
  vec3 ro = vec3(0.0, 0.0, t);
  vec3 rd = normalize(vec3(uv * scale, 1.0));
  rd.xy *= rot(sin(t * 0.15) * 0.1);
  
  float depth = 0.0;
  float hitId = 0.0;
  bool hit = false;
  
  // Safe lightweight 38-step raymarching
  for (int i = 0; i < 38; i++) {
    vec3 p = ro + rd * depth;
    vec2 res = map(p);
    if (res.x < 0.003) {
      hit = true;
      hitId = res.y;
      break;
    }
    depth += res.x;
    if (depth > 26.0) break;
  }
  
  vec3 col = vec3(0.015, 0.018, 0.025);
  vec3 lightPos = vec3(sin(t * 1.5) * 1.2, cos(t * 1.2) * 1.2, ro.z + 3.0);
  
  // Accent tint with hue shift
  vec3 baseAccent = primaryColor.rgb;
  if (hueShift > 0.001) {
    baseAccent = hsv2rgb(vec3(fract(hueShift + 0.52), 0.85, 1.0));
  }
  
  if (hit) {
    vec3 p = ro + rd * depth;
    vec3 N = calcNormal(p);
    vec3 L = normalize(lightPos - p);
    vec3 V = -rd;
    vec3 H = normalize(L + V);
    
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), specularPow);
    float rim = pow(clamp(1.0 - dot(N, V), 0.0, 1.0), 3.0);
    
    // Gunmetal / brushed steel surface
    vec3 matCol = vec3(0.12, 0.14, 0.16) + 0.05 * sin(p.z * 10.0);
    col = matCol * (0.15 + 0.85 * diff) + vec3(0.6, 0.7, 0.85) * spec * 1.4;
    col += baseAccent * rim * 1.2 * glowIntensity;
    
    if (hitId > 0.5) {
      // Saturated glowing laser conduit
      col += baseAccent * (3.0 + 2.0 * audioHigh);
    }
    
    // Depth fog
    col = mix(col, vec3(0.01, 0.015, 0.02), smoothstep(6.0, 25.0, depth));
  } else {
    // Subtle deep tunnel core glow
    float coreGlow = exp(-length(uv) * 3.5) * (0.6 + 0.4 * audioMed);
    col += baseAccent * coreGlow * glowIntensity * 0.8;
  }
  
  // Dynamic contrast compression
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}