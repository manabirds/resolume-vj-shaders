/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Perspective Brutalist Pillars
  vec2 p = uv;
  float xGrid = abs(fract(p.x * pillarCount * 0.5) - 0.5);
  float pillarWidth = 0.35 + 0.05 * sin(loopTime + p.y * 3.0);
  float pillarMask = smoothstep(pillarWidth + 0.02, pillarWidth, xGrid);

  // 2.5D metallic normals
  vec3 normal = vec3((fract(p.x * pillarCount * 0.5) - 0.5) * 2.0, 0.0, 0.6);
  normal = normalize(normal);

  vec3 lightPos = vec3(sin(loopTime) * 0.8, cos(loopTime * 0.5) * 0.4, 0.6);
  vec3 lDir = normalize(lightPos - vec3(p, 0.0));
  float diff = max(dot(normal, lDir), 0.0);
  float spec = pow(max(dot(normal, normalize(lDir + vec3(0.0, 0.0, 1.0))), 0.0), 32.0);

  vec3 metalCol = vec3(0.12, 0.14, 0.17) + vec3(0.35, 0.38, 0.45) * diff + vec3(0.9) * spec * metalReflect;
  vec3 col = metalCol * pillarMask;

  // High-tension Industrial Red Lasers
  float laserY = sin(loopTime * 2.0) * 0.35;
  float laser = 0.003 / (abs(p.y - laserY) + 0.004);
  float laserVert = 0.002 / (abs(abs(p.x) - 0.35 - beat * 0.05) + 0.005);

  vec3 lCol = laserColor.rgb;
  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(lCol);
    hsv.x = fract(hsv.x + hueShift);
    lCol = hsv2rgb(hsv);
  }

  col += lCol * (laser * 1.5 + laserVert * 0.8 + beat * 0.3) * glowIntensity;
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
