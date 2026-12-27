/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Monolithic brushed-steel gantry arches and hydraulic baffle ribs slam downward along an empty center corridor, flashing sharp neon rim strips under an orbiting directional point light.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlamIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLaserCyan", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float mapCorridor(vec3 p, float slam) {
  // Safe tunnel core: keep length(p.xy) < 1.0 empty
  vec3 q = p;
  float cellZ = 2.0;
  q.z = mod(q.z + 1.0, cellZ) - 1.0;
  
  // Interlocking heavy piston arch boxes
  vec3 bSize = vec3(0.5, 0.4 + 0.25 * slam, 0.35);
  vec3 dL = abs(q - vec3(-1.6, 0.8, 0.0)) - bSize;
  float boxL = length(max(dL, 0.0)) + min(max(dL.x, max(dL.y, dL.z)), 0.0);
  
  vec3 dR = abs(q - vec3(1.6, 0.8, 0.0)) - bSize;
  float boxR = length(max(dR, 0.0)) + min(max(dR.x, max(dR.y, dR.z)), 0.0);
  
  // Floor beam monoliths
  float floorBeam = abs(q.y + 1.1) - 0.2;
  float sideWalls = - (abs(p.x) - 1.25);
  
  return min(min(boxL, boxR), max(floorBeam, sideWalls));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float beatDrop = pow(clamp(audioBass * 1.3, 0.0, 1.0), 3.0);
  float slamMotion = abs(sin(t * 2.0)) * uSlamIntensity + beatDrop * 0.5;
  
  // Relentless straight-ahead low vanishing perspective
  float camZ = mod(TIME * uSpeed * 4.0, 2.0);
  vec3 ro = vec3(0.0, -0.2, camZ);
  vec3 rd = normalize(vec3(uv * uScale, 1.1));
  
  float dist = 0.0;
  float maxD = 18.0;
  float d = 0.0;
  
  for (int i = 0; i < 38; i++) {
    vec3 p = ro + rd * dist;
    d = mapCorridor(p, slamMotion);
    if (d < 0.003 || dist > maxD) break;
    dist += d * 0.85;
  }
  
  vec3 col = vec3(0.01, 0.01, 0.02);
  
  if (dist < maxD) {
    vec3 p = ro + rd * dist;
    vec2 eps = vec2(0.004, 0.0);
    vec3 nor = normalize(vec3(
      mapCorridor(p + eps.xyy, slamMotion) - mapCorridor(p - eps.xyy, slamMotion),
      mapCorridor(p + eps.yxy, slamMotion) - mapCorridor(p - eps.yxy, slamMotion),
      mapCorridor(p + eps.yyx, slamMotion) - mapCorridor(p - eps.yyx, slamMotion)
    ));
    
    vec3 lightPos = vec3(0.8 * cos(t), 0.5, ro.z + 1.5);
    vec3 lDir = normalize(lightPos - p);
    float diff = max(dot(nor, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, nor), -rd), 0.0), 18.0);
    float rim = pow(1.0 - max(dot(-rd, nor), 0.0), 3.0);
    
    vec3 steel = vec3(0.18, 0.2, 0.24) * diff + vec3(0.9, 0.95, 1.0) * spec * 0.7;
    
    // Sharp neon rim strips along gantry edges
    vec3 neon = uLaserCyan.rgb * rim * 1.8 * uGlow;
    
    // Depth fog
    float fog = smoothstep(maxD, 2.0, dist);
    col = (steel + neon) * fog;
  }
  
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
