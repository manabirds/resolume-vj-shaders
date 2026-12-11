/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentHue", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float boxSDF(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float tCycle, float beat) {
  float d = 1e5;
  // Sliding heavy brutalist monolith gates on left and right
  float slide = sin(tCycle) * 0.35 + 0.35 + beat * 0.1;
  vec3 pGate = p;
  pGate.x = abs(pGate.x) - (0.8 + slide * gateOpening);
  float gate = boxSDF(pGate, vec3(0.5, 1.6, 0.25));
  
  // Horizontal reinforced structural braces
  vec3 pBeam = p;
  pBeam.y = mod(pBeam.y + 0.25, 0.5) - 0.25;
  float beam = boxSDF(vec3(abs(p.x) - (1.1 + slide), pBeam.y, p.z - 0.2), vec3(0.35, 0.08, 0.15));
  gate = min(gate, beam);

  // Central blast aperture ring
  float ring = max(abs(length(p.xy) - 0.65) - 0.06, abs(p.z) - 0.15);
  // Interlocking teeth inside ring
  float teeth = sin(atan(p.y, p.x) * 12.0 + tCycle) * 0.02;
  ring += teeth;
  d = min(gate, ring);
  return d;
}

vec3 calcNormal(vec3 p, float tCycle, float beat) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    map(p + e.xyy, tCycle, beat) - map(p - e.xyy, tCycle, beat),
    map(p + e.yxy, tCycle, beat) - map(p - e.yxy, tCycle, beat),
    map(p + e.yyx, tCycle, beat) - map(p - e.yyx, tCycle, beat)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + audioBass * 0.6);

  vec3 ro = vec3(0.0, 0.0, 3.2);
  vec3 rd = normalize(vec3(uv, -1.8));

  // Orbiting dynamic industrial point light
  vec3 lightPos = vec3(cos(tCycle * lightOrbitSpeed) * 1.5, sin(tCycle * lightOrbitSpeed * 0.5) * 1.2, 1.4);

  float t = 0.0;
  float hitDist = -1.0;
  for(int i = 0; i < 38; i++) {
    vec3 p = ro + rd * t;
    float d = map(p, tCycle, beat);
    if (d < 0.002) { hitDist = t; break; }
    t += d;
    if (t > 7.0) break;
  }

  vec3 col = vec3(0.0);
  if (hitDist > 0.0) {
    vec3 pos = ro + rd * hitDist;
    vec3 norm = calcNormal(pos, tCycle, beat);
    vec3 lightDir = normalize(lightPos - pos);
    vec3 viewDir = -rd;
    vec3 halfDir = normalize(lightDir + viewDir);

    // Gunmetal diffuse & specular
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(norm, halfDir), 0.0), 32.0 / metallicRoughness);
    float rim = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);

    vec3 baseGunmetal = vec3(0.12, 0.13, 0.15);
    col = baseGunmetal * (diff + 0.08) + vec3(spec * 0.8);
    
    // High-contrast laser accent emission on seams
    float seam = smoothstep(0.04, 0.01, abs(sin(pos.y * 14.0)));
    col += accentColor.rgb * (seam * 1.4 + rim * rimGlow);
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
