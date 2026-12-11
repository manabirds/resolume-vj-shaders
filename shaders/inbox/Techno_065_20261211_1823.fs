/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserAccent", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  // Sliding Blast Gates
  float slide = sin(t) * gateOpening;
  vec2 leftGate = st + vec2(0.5 + slide, 0.0);
  vec2 rightGate = st - vec2(0.5 + slide, 0.0);
  
  float d1 = boxSDF(leftGate, vec2(0.4, 0.8));
  float d2 = boxSDF(rightGate, vec2(0.4, 0.8));
  float gates = min(d1, d2);
  
  // 2.5D Surface Normal & Lighting
  vec3 norm = normalize(vec3(st, 0.3));
  vec3 lightDir = normalize(vec3(cos(t * 2.0), sin(t * 2.0), 1.0));
  float diff = max(0.0, dot(norm, lightDir));
  float spec = pow(max(0.0, dot(reflect(-lightDir, norm), vec3(0,0,1))), 8.0) * metallic;
  
  // Gunmetal Monolith Material
  vec3 metalCol = vec3(0.08) + vec3(0.25) * diff + vec3(spec);
  metalCol *= smoothstep(0.01, 0.0, gates);
  
  // Laser Rim Edges
  float edge = smoothstep(0.015, 0.0, abs(gates));
  vec3 laserCol = hsv2rgb(vec3(hueShift, 1.0, 1.0)) * edge * laserAccent * (1.0 + audioBass * 1.5);
  
  // Background Industrial Depth Grid
  float bgGrid = smoothstep(0.02, 0.0, abs(fract(st.x * 10.0) - 0.5)) + smoothstep(0.02, 0.0, abs(fract(st.y * 10.0) - 0.5));
  vec3 bgCol = vec3(0.02) + vec3(0.05) * bgGrid;
  
  vec3 finalCol = mix(bgCol, metalCol, smoothstep(0.01, 0.0, gates)) + laserCol;
  gl_FragColor = vec4(finalCol, 1.0);
}
