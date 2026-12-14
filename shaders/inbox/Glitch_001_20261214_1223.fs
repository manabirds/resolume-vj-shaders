/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "lineDensity", "TYPE": "float", "DEFAULT": 45.0, "MIN": 20.0, "MAX": 80.0 },
    { "NAME": "shiftAmount", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "streamGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanMagenta", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);

  float rowId = floor(uv.y * lineDensity);
  float rowRnd = hash1(rowId + floor(sin(loopT * 4.0) * 8.0));
  float slice = step(0.75, rowRnd) * (rowRnd - 0.5) * shiftAmount * (1.0 + beat * 2.0);

  vec2 p = uv;
  p.x += slice;

  float stream = sin((p.x * 12.0 + sin(loopT * 3.0 + p.y * 4.0)) * 6.2831853);
  float bar = step(0.85, stream) * step(abs(p.y), 0.65);

  float box = step(abs(p.x), 0.45) * step(abs(p.y), 0.35);
  float outline = step(0.42, max(abs(p.x), abs(p.y))) * box;

  vec3 col = vec3(0.0);
  float rVal = bar * step(0.5, hash1(rowId + 1.0)) + outline;
  float gVal = bar * step(0.4, hash1(rowId + 2.0));
  float bVal = bar * step(0.6, hash1(rowId + 3.0)) + outline * 0.8;

  vec3 c1 = vec3(0.0, 1.0, 0.95);
  vec3 c2 = vec3(1.0, 0.05, 0.6);
  vec3 tint = mix(c1, c2, cyanMagenta);
  tint = hsv2rgb(vec3(fract(rgb2hsv(tint).x + hueShift), 0.85, 1.0));

  col.r = rVal * (1.1 + beat);
  col.g = gVal * tint.g;
  col.b = bVal * (1.2 + beat);
  col += tint * outline * streamGlow;

  if (strobe > 0.01) col += vec3(sin(TIME * 60.0) * 0.5 + 0.5) * strobe * 0.3;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
