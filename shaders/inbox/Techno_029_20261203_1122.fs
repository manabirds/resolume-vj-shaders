/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Complex multi-layered industrial architecture with mechanical gates and wireframe trusses.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "trussDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonBrightness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "circuitDetail", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

float box(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, max(d.y, d.z)), 0.0);
}

float gGlow = 0.0;
float gCircuit = 0.0;

float map(vec3 p, float t) {
  vec3 id = floor(p / 4.0);
  vec3 q = p;
  
  // Repetition along Z
  float repZ = 4.0;
  q.z = mod(p.z + repZ * 0.5, repZ) - repZ * 0.5;
  
  // Safe central corridor: clear space for camera
  float corridor = -(length(p.xy) - 1.25);
  
  // Octagonal outer perimeter frame
  vec2 pRot = abs(q.xy);
  if (pRot.x < pRot.y) pRot = pRot.yx;
  float frame = max(pRot.x - 2.8, (pRot.x + pRot.y) * 0.7071 - 3.2);
  frame = max(frame, -(length(q.xy) - 2.1));
  frame = max(frame, abs(q.z) - 0.25);
  
  // Mechanical interlocking sliding gates
  float gateAnim = sin(p.z * 0.25 - t * 1.5) * 0.5 + 0.5;
  float gateSlide = (gateAnim * 0.8 + 0.2) * gateOpening + 1.25;
  vec3 gp = q;
  float gateH = box(abs(gp) - vec3(gateSlide, 0.0, 0.0), vec3(0.35, 1.8, 0.08));
  float gateV = box(abs(gp) - vec3(0.0, gateSlide, 0.0), vec3(1.8, 0.35, 0.08));
  float gate = min(gateH, gateV);
  
  // Glowing wireframe truss lattice
  vec3 tp = q;
  tp.xy = rot(0.7854) * tp.xy;
  float trussRing = max(abs(length(tp.xy) - 2.45) - 0.04, abs(q.z) - 0.35 * trussDensity);
  float trussBars = min(abs(tp.x) - 0.03, abs(tp.y) - 0.03);
  trussBars = max(trussBars, abs(length(q.xy) - 2.4) - 0.3);
  trussBars = max(trussBars, abs(q.z) - 0.15);
  float truss = min(trussRing, trussBars);
  
  // Circuit details embedded in outer perimeter
  float circ = sin(p.x * 12.0) * sin(p.y * 12.0) * sin(p.z * 4.0);
  if (abs(frame) < 0.25) {
    gCircuit += max(0.0, circ * circuitDetail);
  }
  
  float d = min(frame, gate);
  d = min(d, truss);
  d = max(d, -corridor); // Absolute camera safety corridor
  
  gGlow += 0.015 / (0.04 + truss * truss + gate * 0.1);
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  // Camera placement: strictly safe forward motion inside clear corridor
  vec3 ro = vec3(0.0, 0.0, t * 3.5);
  vec3 rd = normalize(vec3(uv, 1.15));
  
  // Subtle roll for industrial dynamic movement
  rd.xy = rot(sin(t * 0.2) * 0.15) * rd.xy;
  
  float totalDist = 0.0;
  float hit = 0.0;
  gGlow = 0.0;
  gCircuit = 0.0;
  
  for (int i = 0; i < 64; i++) {
    vec3 p = ro + rd * totalDist;
    float d = map(p, t);
    if (d < 0.003) {
      hit = 1.0;
      break;
    }
    if (totalDist > 25.0) break;
    totalDist += d * 0.7;
  }
  
  vec3 col = vec3(0.0);
  
  // Construct sharp visual neon and metallic accents on pure black void
  vec3 neonBase = palette(totalDist * 0.05 + t * 0.1);
  vec3 beamColor = palette(totalDist * 0.08 + 0.35);
  
  if (hit > 0.5) {
    vec3 p = ro + rd * totalDist;
    float edge = fract(p.z * 1.5 + sin(p.x * 3.0));
    col += neonBase * edge * 0.7;
    col += vec3(0.15, 0.2, 0.25) * max(0.0, 1.0 - totalDist * 0.05);
    col += beamColor * (gCircuit * 0.12);
  }
  
  // Volumetric glowing truss and edge halos
  col += beamColor * (gGlow * 0.022 * neonBrightness);
  
  // Controlled depth fog fading directly to pure pitch-black space
  col *= smoothstep(24.0, 2.0, totalDist);
  
  // Optional subtle rhythmic strobe (default 0.0)
  col *= 1.0 + sin(t * 25.0) * strobe * 0.5;
  
  // Anti-whiteout highlight compression
  col = col / (1.0 + col * 0.6);
  
  // Strict Layer 3 Alpha convention (pure max channel, zero dot product faintness)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}