/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Heavy Industrial Blast Gate Main Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "monolithDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserBrightness", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] }
  ]
}*/
float boxSDF(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float sceneMap(vec3 p, float slide, float beat) {
  // Camera path safe zone: keep length(p.xy) < 0.8 mostly free from blocking geometry
  vec3 q = p;
  q.z = mod(q.z + 2.0, 4.0) - 2.0;
  
  // Brutalist side monoliths
  float leftWall = boxSDF(q - vec3(-1.8, 0.0, 0.0), vec3(0.7, 3.0, 1.6));
  float rightWall = boxSDF(q - vec3(1.8, 0.0, 0.0), vec3(0.7, 3.0, 1.6));
  
  // Sliding hydraulic heavy gates
  float openOffset = slide + beat * 0.15;
  float topGate = boxSDF(q - vec3(0.0, 1.4 + openOffset, 0.0), vec3(1.3, 0.5, 0.3));
  float btmGate = boxSDF(q - vec3(0.0, -1.4 - openOffset, 0.0), vec3(1.3, 0.5, 0.3));
  
  // Structural wireframe truss beams along ceiling and floor
  float trussFloor = boxSDF(vec3(p.x, p.y + 1.8, q.z), vec3(1.6, 0.08, 0.08));
  float trussCeil = boxSDF(vec3(p.x, p.y - 1.8, q.z), vec3(1.6, 0.08, 0.08));
  
  return min(min(min(leftWall, rightWall), min(topGate, btmGate)), min(trussFloor, trussCeil));
}

vec3 calcNormal(vec3 p, float slide, float beat) {
  float h = 0.002;
  return normalize(vec3(
    sceneMap(p + vec3(h, 0.0, 0.0), slide, beat) - sceneMap(p - vec3(h, 0.0, 0.0), slide, beat),
    sceneMap(p + vec3(0.0, h, 0.0), slide, beat) - sceneMap(p - vec3(0.0, h, 0.0), slide, beat),
    sceneMap(p + vec3(0.0, 0.0, h), slide, beat) - sceneMap(p - vec3(0.0, 0.0, h), slide, beat)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.5);
  
  // Seamless camera cycle through tunnel
  float camZ = loop * 8.0;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.25));
  
  float slide = gateOpening * 0.6 + sin(t) * 0.2;
  
  // Safe Raymarching <= 36 steps
  float tDist = 0.5;
  float d = 0.0;
  for(int i = 0; i < 36; i++) {
    vec3 p = ro + rd * tDist;
    d = sceneMap(p, slide, beat);
    if (d < 0.004 || tDist > 18.0) break;
    tDist += d;
  }
  
  vec3 col = vec3(0.015, 0.018, 0.022); // Deep gunmetal background
  
  if (tDist < 18.0) {
    vec3 p = ro + rd * tDist;
    vec3 n = calcNormal(p, slide, beat);
    vec3 lightPos = vec3(0.0, 0.0, ro.z + 3.0);
    vec3 lDir = normalize(lightPos - p);
    
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), -rd), 0.0), 16.0);
    
    // Industrial gunmetal texturing
    vec3 matCol = vec3(0.18, 0.20, 0.23);
    if (abs(p.x) > 1.2) matCol *= 0.8; // darker side columns
    
    col = matCol * (diff * 0.85 + 0.15) + vec3(0.6, 0.7, 0.8) * spec * 0.6;
    col *= exp(-0.12 * tDist); // Depth fog
  }
  
  // Volumetric laser strip accents in the center seam
  float laserCore = smoothstep(0.012, 0.001, abs(uv.x)) * smoothstep(0.8, -0.2, abs(uv.y));
  vec3 laserCol = mix(accentColor.rgb, vec3(0.1, 0.9, 1.0), fract(hueShift));
  col += laserCore * laserCol * laserBrightness * 2.5;
  
  // Industrial warning edge glow
  float edgeGlow = exp(-length(uv) * 2.8) * 0.35;
  col += edgeGlow * laserCol * 0.4;
  
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
