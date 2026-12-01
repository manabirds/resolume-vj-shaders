/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Minimalist brutalist hydraulic grid for industrial techno background.",
  "CREDITS": "VJ Shader Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hydraulicPulsation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }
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

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p) {
  vec3 id = floor((p + vec3(gridScale * 0.5)) / gridScale);
  p = mod(p + vec3(gridScale * 0.5), gridScale) - vec3(gridScale * 0.5);
  
  float t = TIME * speed;
  float hyd = sin(id.x * 1.5 + id.z * 1.0 + t * 2.0) * hydraulicPulsation * 0.8;
  
  p.y += hyd;
  
  float d1 = sdBox(p, vec3(0.6, 2.0, 0.6));
  float d2 = sdBox(p, vec3(2.0, 0.4, 0.4));
  float d3 = sdBox(p, vec3(0.4, 0.4, 2.0));
  
  return min(d1, min(d2, d3));
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  vec3 ro = vec3(0.0, 2.5, TIME * speed * 2.0);
  vec3 rd = normalize(vec3(st, 0.8));
  
  rd.yz *= rot(-0.35);
  rd.xz *= rot(sin(TIME * speed * 0.2) * 0.1);
  
  float t = 0.0;
  float maxDist = 30.0;
  float edgeAcc = 0.0;
  
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * t;
    float d = map(p);
    if (d < 0.005 || t > maxDist) break;
    edgeAcc += exp(-d * 4.0);
    t += d * 0.6;
  }
  
  vec3 color = vec3(0.01);
  
  if (t < maxDist) {
    vec3 p = ro + rd * t;
    vec2 eps = vec2(0.01, 0.0);
    vec3 n = normalize(vec3(
      map(p + eps.xyy) - map(p - eps.xyy),
      map(p + eps.yxy) - map(p - eps.yxy),
      map(p + eps.yyx) - map(p - eps.yyx)
    ));
    
    vec3 lightDir = normalize(vec3(0.5, 1.0, -0.5));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
    
    float baseLuma = diff * 0.6 + spec * 0.4 + 0.05;
    color = vec3(baseLuma);
  }
  
  vec3 accentColor = hsv2rgb(vec3(hueShift, 0.6, 1.0));
  color += edgeAcc * 0.025 * glowIntensity * accentColor;
  
  float fog = 1.0 - exp(-t * fogDensity);
  color = mix(color, vec3(0.02), fog);
  
  color = clamp((color - 0.5) * contrast + 0.5, 0.0, 1.0);
  
  gl_FragColor = vec4(color, 1.0);
}