/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Reactor Core and Interlocking Gears",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularReflect", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.05, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r1, float r2, float teeth, float rotAngle) {
  float a = atan(p.y, p.x) + rotAngle;
  float r = length(p);
  float tooth = smoothstep(-0.3, 0.3, sin(a * teeth)) * (r2 - r1);
  return abs(r - (r1 + tooth)) - 0.02;
}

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
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float g1 = sdGear(uv, 0.55, 0.62, gearTeeth, t);
  float g2 = sdGear(uv, 0.35, 0.40, floor(gearTeeth * 0.6), -t * 1.5);

  float gearMask1 = smoothstep(0.015, -0.015, g1);
  float gearMask2 = smoothstep(0.015, -0.015, g2);

  vec3 norm = normalize(vec3(uv, 0.15));
  vec3 lPos = vec3(cos(t * 2.0) * 0.7, sin(t * 2.0) * 0.7, 0.5);
  vec3 lDir = normalize(lPos - vec3(uv, 0.0));
  vec3 h = normalize(lDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(norm, h), 0.0), 32.0) * specularReflect;

  vec3 metal = (vec3(0.25, 0.28, 0.32) + vec3(spec)) * (gearMask1 + gearMask2);

  float core = 0.018 / (abs(r - 0.18) + 0.015);
  float pulseCore = 0.03 / (r + 0.02) * (1.0 + beat * 1.2);
  float reticle = smoothstep(0.005, 0.0, abs(uv.x * uv.y)) * smoothstep(0.7, 0.2, r);

  vec3 col = metal;
  col += plasmaColor.rgb * (core + reticle * 0.6) * plasmaGlow;
  col += coreColor.rgb * pulseCore * (0.8 + beat * 0.6);

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
