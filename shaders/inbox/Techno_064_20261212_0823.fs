/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float sceneMap(vec3 p, float beatSlide) {
  vec3 q = p;
  float zRepeat = 4.0;
  q.z = mod(q.z + zRepeat * 0.5, zRepeat) - zRepeat * 0.5;
  
  float tunnelPillar = max(abs(q.x) - 1.8, abs(q.y) - 1.4);
  tunnelPillar = max(tunnelPillar, -(length(q.xy) - 1.15));
  
  float slide = (0.2 + 0.3 * beatSlide) * sign(q.x);
  vec3 gatePos = q - vec3(slide * 0.9, 0.0, 0.0);
  float gateL = boxSDF(gatePos - vec3(0.9, 0.0, 0.0), vec3(0.5, 1.2, 0.15));
  float gateR = boxSDF(gatePos + vec3(0.9, 0.0, 0.0), vec3(0.5, 1.2, 0.15));
  float gates = min(gateL, gateR);
  
  float pillars = boxSDF(vec3(abs(q.x) - 1.6, abs(q.y) - 1.2, q.z), vec3(0.2, 0.2, 0.4));
  return min(max(tunnelPillar, -gates), min(gates, pillars));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float beatEnv = pow(0.5 + 0.5 * cos(loopTime * 6.2831853 * 4.0), 3.0) + audioBass * 0.4;
  
  float camZ = loopTime * 4.0;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float tDist = 0.2;
  float d = 0.0;
  for(int i = 0; i < 36; i++) {
    vec3 p = ro + rd * tDist;
    d = sceneMap(p, gateOpening + beatEnv * 0.2);
    tDist += d * 0.7;
    if(d < 0.005 || tDist > 16.0) break;
  }
  
  vec3 col = vec3(0.015, 0.02, 0.03);
  if(tDist < 16.0) {
    vec3 p = ro + rd * tDist;
    vec2 e = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(
      sceneMap(p + e.xyy, gateOpening) - sceneMap(p - e.xyy, gateOpening),
      sceneMap(p + e.yxy, gateOpening) - sceneMap(p - e.yxy, gateOpening),
      sceneMap(p + e.yyx, gateOpening) - sceneMap(p - e.yyx, gateOpening)
    ));
    
    vec3 lightPos = vec3(sin(loopTime * 6.2831853) * 0.6, cos(loopTime * 6.2831853) * 0.6, camZ + 1.8);
    vec3 ld = normalize(lightPos - p);
    float diff = max(dot(n, ld), 0.0);
    vec3 halfV = normalize(ld - rd);
    float spec = pow(max(dot(n, halfV), 0.0), 32.0 / roughness) * specularGloss;
    float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
    
    vec3 baseColor = mix(vec3(0.1, 0.12, 0.15), vec3(0.22, 0.25, 0.28), smoothstep(0.0, 0.8, n.y));
    vec3 neon = hsv2rgb(vec3(fract(accentColor.r + hueShift), 0.8, 1.0)) * laserIntensity;
    
    col = baseColor * (diff * 0.7 + 0.15) + spec * vec3(0.9, 0.95, 1.0) + rim * neon * (0.6 + beatEnv * 0.5);
    float fog = clamp(exp(-tDist * 0.18), 0.0, 1.0);
    col = mix(vec3(0.01, 0.012, 0.016), col, fog);
  }
  
  float centerLaser = exp(-abs(uv.y) * 45.0) * smoothstep(0.6, 0.0, abs(uv.x)) * (0.4 + beatEnv * 0.6) * laserIntensity;
  col += hsv2rgb(vec3(fract(accentColor.r + hueShift), 0.9, 1.0)) * centerLaser;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
