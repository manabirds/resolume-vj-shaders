/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "beamGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.05, 1.0] }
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float sceneMap(vec2 p, float loopT) {
  p.x = abs(p.x);
  float slide = sin(loopT) * 0.18;
  // Interlocking heavy blast gates
  float d1 = sdBox(p - vec2(0.55 + slide, 0.0), vec2(gateWidth, 0.95));
  float d2 = sdBox(p - vec2(0.7 - slide, 0.0), vec2(0.2, 0.65));
  // Strut teeth
  vec2 rp = p;
  rp.y = mod(rp.y + 0.1, 0.2) - 0.1;
  float teeth = sdBox(rp - vec2(0.3 + slide, 0.0), vec2(0.08, 0.04));
  return min(min(d1, d2), teeth);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.5;
  
  // Orbiting 3D Light
  vec3 lightPos = vec3(cos(loopT) * 0.8, sin(loopT) * 0.5, 0.7);
  
  float d = sceneMap(uv, loopT);
  
  // 2.5D Normal estimation
  vec2 eps = vec2(0.003, 0.0);
  vec3 norm = normalize(vec3(
    sceneMap(uv + eps.xy, loopT) - sceneMap(uv - eps.xy, loopT),
    sceneMap(uv + eps.yx, loopT) - sceneMap(uv - eps.yx, loopT),
    0.04
  ));
  
  vec3 pos = vec3(uv, max(-d, 0.0));
  vec3 lightDir = normalize(lightPos - pos);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfDir), 0.0), 16.0 / metalRoughness);
  float rim = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);
  
  // Gunmetal metallic base
  vec3 metal = vec3(0.08, 0.09, 0.1) * (diff + 0.15) + vec3(0.7, 0.75, 0.8) * spec * 0.6;
  if (d > 0.0) {
    metal *= 0.1;
  }
  
  // Center laser split line & edge glow
  float centerLaser = smoothstep(0.015, 0.0, abs(uv.x)) * (1.2 + beat * 1.5);
  float edgeGlow = (0.004 / (abs(d) + 0.008)) * beamGlow;
  vec3 laser = laserColor.rgb * (centerLaser + edgeGlow);
  
  // Industrial grid lines in the background
  float grid = step(0.97, sin(uv.x * 60.0)) * 0.04 + step(0.97, sin(uv.y * 60.0)) * 0.04;
  
  vec3 col = metal + laser + vec3(grid) + rim * 0.25 * laserColor.rgb;
  col = rgb2hsv(col);
  col.x = fract(col.x + hueShift);
  col = hsv2rgb(col);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.35), 1.0);
}
