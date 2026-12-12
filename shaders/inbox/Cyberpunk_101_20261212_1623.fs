/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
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

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.0001) r = 0.0001;

  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatBoost = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Perspective mapping for rush-forward tunnel
  float depth = 1.0 / r;
  float zTravel = mod(depth - TIME * speed * 2.0, 1.0);
  float gateStep = fract(depth * 0.25 - loopTime / 6.2831853 * gateDensity);

  // 3D Hexagon neon outlines
  vec2 p = uv * depth * 0.45;
  float hexD = abs(sdHexagon(p, 1.0 + beatBoost * 0.15));
  float hexGlow = 0.015 / (hexD + 0.02) * smoothstep(0.0, 0.8, r);

  // Symmetrical EDM Concert Laser Fans (V-shape / X-wings)
  vec2 symUV = vec2(abs(uv.x), uv.y);
  float laserA = 0.003 / (abs(symUV.y - symUV.x * laserSpread + 0.08 * sin(loopTime + uv.x * 4.0)) + 0.006);
  float laserB = 0.0025 / (abs(symUV.y + symUV.x * (laserSpread * 0.6) - 0.15) + 0.006);

  // Neon Palettes with HueShift
  vec3 colA = neonColorA.rgb;
  vec3 colB = neonColorB.rgb;
  if (hueShift > 0.0) {
    vec3 hsvA = rgb2hsv(colA);
    hsvA.x = fract(hsvA.x + hueShift);
    colA = hsv2rgb(hsvA);
    vec3 hsvB = rgb2hsv(colB);
    hsvB.x = fract(hsvB.x + hueShift);
    colB = hsv2rgb(hsvB);
  }

  vec3 col = colA * (hexGlow * 1.2 + laserA * 0.9) + colB * (laserB * 1.1 + beatBoost * 0.25);
  col += mix(colA, colB, sin(loopTime + depth * 0.5) * 0.5 + 0.5) * (0.01 / (r + 0.03)) * glowIntensity;

  col = col / (1.0 + col * 0.45);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
