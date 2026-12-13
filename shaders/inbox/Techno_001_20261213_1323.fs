/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
float boxSDF(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float sceneSDF(vec3 p, float tLoop) {
  vec3 q = p;
  float zRepeat = 4.0;
  q.z = mod(q.z, zRepeat) - 0.5 * zRepeat;
  
  float open = 0.4 + 0.3 * sin(tLoop) + gateOpening * 0.5;
  vec3 pL = q - vec3(-1.4 - open, 0.0, 0.0);
  vec3 pR = q - vec3(1.4 + open, 0.0, 0.0);
  float b1 = boxSDF(pL, vec3(0.9, 2.2, 0.4));
  float b2 = boxSDF(pR, vec3(0.9, 2.2, 0.4));
  float pillar = min(b1, b2);
  
  float floorCeil = min(p.y + 1.8, 1.8 - p.y);
  float d = min(pillar, floorCeil);
  return max(d, -(length(p.xy) - 0.7));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float camZ = mod(TIME * speed * 4.0, 4.0);
  
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.2));
  
  float t = 0.0;
  float d = 0.0;
  for (int i = 0; i < 38; i++) {
    vec3 pos = ro + rd * t;
    d = sceneSDF(pos, tLoop);
    if (d < 0.005 || t > 18.0) break;
    t += d * 0.85;
  }
  
  vec3 col = vec3(0.01, 0.015, 0.02);
  if (t < 18.0) {
    vec3 p = ro + rd * t;
    vec2 eps = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(
      sceneSDF(p + eps.xyy, tLoop) - sceneSDF(p - eps.xyy, tLoop),
      sceneSDF(p + eps.yxy, tLoop) - sceneSDF(p - eps.yxy, tLoop),
      sceneSDF(p + eps.yyx, tLoop) - sceneSDF(p - eps.yyx, tLoop)
    ));
    
    vec3 lightPos = vec3(0.0, 0.5, camZ + 2.0);
    vec3 lDir = normalize(lightPos - p);
    float diff = max(dot(n, lDir), 0.0);
    vec3 ref = reflect(-lDir, n);
    float spec = pow(max(dot(ref, -rd), 0.0), 16.0) * metallic;
    
    vec3 metalCol = vec3(0.2, 0.22, 0.26) * diff + vec3(spec);
    float fog = smoothstep(18.0, 2.0, t);
    col = mix(col, metalCol, fog);
  }
  
  float laserBeam = 0.008 / (abs(uv.x) + 0.005) * step(abs(uv.y), 0.9);
  col += laserColor.rgb * laserBeam * laserGlow * (0.8 + 0.5 * sin(tLoop * 2.0 + audioBass * 4.0));
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
