/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "symmetryCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "depthLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 0.75, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (audioBass * 0.8 + 0.2);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = floor(symmetryCount);
  float sector = 6.2831853 / sym;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  int layers = int(floor(depthLayers));
  for (int i = 0; i < 6; i++) {
    if (i >= layers) break;
    float fi = float(i);
    float rad = 0.25 + fi * 0.14 + sin(tLoop + fi) * 0.03;
    float ringD = abs(r - rad) - 0.002;
    float polyD = abs(p.x * cos(fi * 0.5) + p.y * sin(fi * 0.5) - (0.15 + fi * 0.1)) - 0.002;
    float combined = min(ringD, polyD);

    float glow = (0.0035 * lineGlow) / (combined + 0.004);
    float colRatio = fract(fi * 0.25 + hueShift + tLoop * 0.15);
    vec3 c = mix(mandalaColor.rgb, secondaryColor.rgb, colRatio);
    col += c * glow * (1.0 + beat * 0.5);
  }

  float centerSpark = (0.01 * lineGlow) / (r + 0.015);
  col += mandalaColor.rgb * centerSpark * 0.4;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
