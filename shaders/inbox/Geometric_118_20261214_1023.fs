/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Kaleidoscopic Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "zoomScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColorA", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "mandalaColorB", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic polar folding
  float sym = floor(symmetry);
  float segment = 6.2831853 / sym;
  a = mod(a, segment) - segment * 0.5;
  a = abs(a);

  vec2 p = vec2(cos(a), sin(a)) * r;
  p *= zoomScale;

  vec3 finalCol = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    p = abs(p) / clamp(dot(p, p), 0.2, 1.5) - vec2(0.6 + 0.1 * sin(loopRad + fi));
    float ca = cos(loopRad * 0.5 + twist * fi), sa = sin(loopRad * 0.5 + twist * fi);
    p = mat2(ca, -sa, sa, ca) * p;

    float lineDist = abs(p.x * p.y) - 0.005;
    float glow = 0.006 / (lineDist * lineDist + 0.001) * glowIntensity;
    vec3 cLayer = mix(mandalaColorA.rgb, mandalaColorB.rgb, fract(fi * 0.25 + loopProg));
    finalCol += cLayer * glow * (0.8 + 0.4 * beatPulse);
  }

  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.5);
  gl_FragColor = vec4(finalCol, 1.0);
}
