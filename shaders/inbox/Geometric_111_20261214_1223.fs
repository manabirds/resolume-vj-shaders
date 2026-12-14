/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamColor", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.5 + 0.5 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float N = floor(symmetry);
  float sector = 6.2831853 / N;
  a = mod(a + loopT * 0.25, sector) - sector * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;

  float accum = 0.0;
  float scale = 1.0;
  for (int i = 0; i < 6; i++) {
    if (float(i) >= complexity) break;
    p = abs(p) - vec2(0.12 * sin(loopT + float(i)), 0.08 * cos(loopT * 1.5));
    float rot = 0.45 + beat * 0.1;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = m * p * 1.35;
    scale *= 1.35;
    float dPoly = abs(max(abs(p.x), abs(p.y)) - 0.22) / scale;
    accum += 0.0035 / (dPoly + 0.0035);
  }

  float ring = abs(sin(r * 22.0 - loopT * 2.0)) * 0.015;
  float ringGlow = 0.0025 / (abs(r - 0.45 - ring) + 0.003);
  accum += ringGlow * 1.2;

  vec3 baseCol = hsv2rgb(vec3(fract(r * 0.8 + hueShift + loopT * 0.08), 0.85, 1.0));
  vec3 col = mix(beamColor.rgb, baseCol, 0.4) * accum * lineGlow * (1.0 + beat * 0.6);

  if (strobe > 0.01) col += vec3(sin(TIME * 50.0) * 0.5 + 0.5) * strobe * 0.3;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
