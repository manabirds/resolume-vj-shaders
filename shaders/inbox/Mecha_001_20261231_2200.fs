/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy hydraulic titanium pistons compress and release around a glowing blue high-pressure nuclear reactor core.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  // Raymarching simulation for hydraulic pistons
  vec3 ro = vec3(0.0, 0.0, -4.0);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float d = 0.0;
  float dist = 0.0;
  for(int i = 0; i < 35; i++) {
    vec3 p = ro + rd * dist;
    // Piston cylinder SDF representation
    vec2 q = vec2(length(p.xy) - 1.2, abs(p.z) - 1.5);
    d = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - 0.2;
    if(d < 0.001 || dist > 10.0) break;
    dist += d;
  }
  
  vec3 col = vec3(0.0);
  if(dist < 10.0) {
    vec3 p = ro + rd * dist;
    vec3 normal = normalize(p);
    float diff = max(dot(normal, normalize(vec3(1.0, 2.0, -1.0))), 0.0);
    col = vec3(0.15, 0.2, 0.25) * (diff + 0.2);
    
    // Reactor core glow reflection
    float coreGlow = 1.0 / (length(p.xy) + 0.2);
    col += vec3(0.1, 0.6, 1.0) * coreGlow * uGlow;
  } else {
    // Ambient deep background core
    float r = length(uv);
    col = vec3(0.05, 0.15, 0.3) / (r + 0.1) * 0.2;
  }
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
