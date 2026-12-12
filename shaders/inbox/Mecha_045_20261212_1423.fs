/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreEnergy", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.8, 0.85, 0.9, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth, float rot) {
  float a = atan(p.y, p.x) + rot;
  float rad = length(p);
  float toothMod = sin(a * teeth) * 0.035;
  return abs(rad - (r + toothMod)) - 0.03;
}

float sceneSDF(vec2 p, float loopT) {
  float g1 = sdGear(p, 0.55, gearTeeth, loopT);
  float g2 = sdGear(p, 0.38, gearTeeth * 0.75, -loopT * 1.5);
  float g3 = sdGear(p, 0.22, 8.0, loopT * 2.0);
  return min(min(g1, g2), g3);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.6;
  
  float d = sceneSDF(uv, loopT);
  
  // Orbiting point light
  vec3 lightPos = vec3(cos(loopT) * 0.6, sin(loopT) * 0.6, 0.5);
  vec2 eps = vec2(0.003, 0.0);
  vec3 norm = normalize(vec3(
    sceneSDF(uv + eps.xy, loopT) - sceneSDF(uv - eps.xy, loopT),
    sceneSDF(uv + eps.yx, loopT) - sceneSDF(uv - eps.yx, loopT),
    0.03
  ));
  
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfDir), 0.0), 32.0) * specularGlow;
  
  // Metallic body + Neon gear contours
  vec3 gearMat = metalColor.rgb * (diff * 0.5 + spec * 0.8);
  if (d > 0.0) gearMat *= 0.1;
  float rimEdge = (0.005 / (abs(d) + 0.01)) * coreEnergy;
  
  // Plasma reactor center
  float r = length(uv);
  float core = (0.025 / (r + 0.03)) * (1.0 + beat * 1.5) * coreEnergy;
  
  // Targeting reticle crosses
  float reticle = step(0.992, cos(atan(uv.y, uv.x) * 4.0 + loopT * 0.2)) * step(r, 0.7) * step(0.1, r) * 0.25;
  
  vec3 col = gearMat + plasmaColor.rgb * (rimEdge + core + reticle);
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.3), 1.0);
}
