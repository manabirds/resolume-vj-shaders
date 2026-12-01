/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Industrial Hydraulic Grid Raymarcher",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "hydraulicPulsing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "edgeContrast", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t) {
  vec3 c = vec3(4.0 / gridDensity);
  vec3 q = mod(p + 0.5 * c, c) - 0.5 * c;
  vec3 id = floor((p + 0.5 * c) / c);
  
  float hyd = sin(t * 3.0 + id.x * 0.5 + id.z * 0.3) * hydraulicPulsing * 0.4;
  
  float mainBlock = sdBox(q, vec3(0.6, 1.2 + hyd, 0.6));
  float crossBeam = sdBox(q, vec3(2.0, 0.15, 0.15));
  float verticalBeam = sdBox(q, vec3(0.15, 2.0, 0.15));
  
  return min(mainBlock, min(crossBeam, verticalBeam));
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  vec3 ro = vec3(0.0, 0.0, -t * 2.0);
  vec3 rd = normalize(vec3(st, -1.0));
  
  // Subtle camera tilt for industrial brutalist framing
  float rot = 0.2 + sin(t * 0.2) * 0.05;
  mat2 mRot = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  rd.xy *= mRot;
  
  float d = 0.0;
  float accGlow = 0.0;
  float maxDist = 25.0;
  
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * d;
    float dist = map(p, t);
    dist = max(abs(dist), 0.015);
    accGlow += (0.015 / dist);
    d += dist * 0.6;
    if (d > maxDist) break;
  }
  
  float edge = pow(accGlow * 0.04, edgeContrast);
  edge *= glowIntensity;
  
  // Strobe effect strictly controlled (DEFAULT 0.0)
  float strobeMod = mix(1.0, step(0.5, sin(t * 30.0)), strobe);
  edge *= strobeMod;
  
  // Monochrome base with optional sharp accent tint via hueShift
  vec3 baseColor = vec3(1.0);
  if (hueShift > 0.01) {
    vec3 tint = hsv2rgb(vec3(hueShift, 0.7, 1.0));
    baseColor = mix(vec3(1.0), tint, 0.6);
  }
  
  vec3 finalColor = baseColor * edge;
  finalColor = clamp(finalColor, 0.0, 1.0);
  
  // Layer 3 processing: pure black background, alpha equals luma for clean overlay
  float luma = dot(finalColor, vec3(0.299, 0.587, 0.114));
  gl_FragColor = vec4(finalColor, luma);
}