/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }
  ]
}*/
float map(vec3 p, float t) {
  vec3 q = p;
  q.z = mod(q.z + t * 4.0, 4.0) - 2.0;
  vec2 id = floor(q.xy * 0.5);
  q.xy = mod(q.xy, 2.0) - 1.0;
  float box = max(abs(q.x) - 0.4, max(abs(q.y) - 0.4, abs(q.z) - 0.8));
  float tunnel = 1.2 - length(p.xy);
  return max(box, tunnel);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  vec3 ro = vec3(0.0, 0.0, -3.0);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float d = 0.0;
  float tDist = 0.0;
  for(int i=0; i<32; i++) {
    vec3 p = ro + rd * tDist;
    d = map(p, t);
    if(d < 0.005 || tDist > 20.0) break;
    tDist += d * 0.7;
  }
  
  vec3 col = vec3(0.02);
  if(tDist < 20.0) {
    vec3 p = ro + rd * tDist;
    vec2 e = vec2(0.01, 0.0);
    vec3 n = normalize(vec3(map(p+e.xyy,t)-map(p-e.xyy,t), map(p+e.yxy,t)-map(p-e.yxy,t), map(p+e.yyx,t)-map(p-e.yyx,t)));
    vec3 lightPos = vec3(cos(t)*2.0, sin(t)*2.0, p.z - 1.0);
    vec3 l = normalize(lightPos - p);
    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(reflect(-l, n), -rd), 0.0), 16.0);
    col = vec3(0.3, 0.35, 0.4) * diff + vec3(0.0, 0.8, 1.0) * spec * uGlowIntensity;
  }
  
  gl_FragColor = vec4(col, 1.0);
}
