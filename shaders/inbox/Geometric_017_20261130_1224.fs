/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "fractalFold", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.4 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 pal(float t) {
  vec3 a = vec3(0.50, 0.45, 0.58);
  vec3 b = vec3(0.45, 0.40, 0.42);
  vec3 c = vec3(1.00, 1.00, 1.00);
  vec3 d = vec3(0.05, 0.32, 0.62);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  uv *= 1.0 - 0.12 * pulse;
  uv = rot(t * 0.12) * uv;

  float r = length(uv);
  float segs = floor(symmetry + 0.5);
  float sector = 6.2831853 / segs;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 8; i++) {
    float fi = float(i) / 8.0;
    float z = fract(fi + t * 0.22);
    float s = exp((1.0 - z) * 2.2 * tunnelDepth) * 0.32;
    float fade = smoothstep(0.0, 0.22, z) * smoothstep(1.0, 0.76, z);

    vec2 p = rot(t * 0.15 + fi * 1.5707963) * uv * s;
    float pr = length(p);
    float pa = pr > 0.0001 ? atan(p.y, p.x) : 0.0;
    pa = abs(mod(pa, sector) - 0.5 * sector);
    vec2 fp = vec2(cos(pa), sin(pa)) * pr;

    for (int j = 0; j < 3; j++) {
      fp = abs(fp) - vec2(0.52 * fractalFold, 0.34 * fractalFold);
      fp = rot(0.5235987 + 0.14 * sin(t * 0.35 + fi * 3.1415926)) * fp;
    }

    float dPoly = abs(fp.x - 0.42);
    float dDiag = abs(fp.x + fp.y - 0.48) * 0.7071067;
    float dRing = abs(pr - 0.85);
    float dNode = length(fp - vec2(0.32, 0.0));

    float wire = 0.011 / (min(dPoly, dDiag) + 0.011);
    float ring = 0.013 / (dRing + 0.013);
    float node = 0.016 / (dNode * dNode + 0.016);

    vec3 layerCol = pal(fi * 0.65 + hueShift + t * 0.05);
    col += layerCol * (wire * 0.55 + ring * 0.45 + node * 0.30) * fade;
  }

  vec3 bg = pal(hueShift + 0.55 + r * 0.25) * (0.07 + 0.05 * pulse) / (r + 0.35);
  col = bg + col * glowIntensity * (0.65 + 0.55 * pulse);
  col = 1.0 - exp(-col * 1.15);
  col = pow(clamp(col, 0.0, 1.0), vec3(0.95));

  gl_FragColor = vec4(col, 1.0);
}
