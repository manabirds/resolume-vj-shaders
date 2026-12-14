/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "scaleFactor", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.75, 0.1, 1.0] }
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
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioMed * 0.4;

  uv *= scaleFactor;
  float a = atan(uv.y, uv.x);
  float r = length(uv);

  // Kaleidoscopic fold
  float sector = 6.2831853 / floor(symmetry);
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  int numRings = int(ringCount);
  for (int i = 1; i <= 9; i++) {
    if (i > numRings) break;
    float fi = float(i);
    float radius = fi * 0.11;
    vec2 rotP = mat2(cos(t * 0.5 + fi * 0.4), -sin(t * 0.5 + fi * 0.4), sin(t * 0.5 + fi * 0.4), cos(t * 0.5 + fi * 0.4)) * p;
    float dPoly = abs(abs(rotP.x) + abs(rotP.y) - radius);
    float dCircle = abs(r - radius);
    float d = min(dPoly, dCircle);
    float glow = (0.004 / (d + 0.005)) * glowIntensity;
    vec3 gColor = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(fi * 0.8 + t));
    col += gColor * glow * (1.0 + bPulse);
  }

  // Subtle central gem flare
  col += primaryColor.rgb * (0.015 / (r + 0.03)) * (1.0 + bPulse);

  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
