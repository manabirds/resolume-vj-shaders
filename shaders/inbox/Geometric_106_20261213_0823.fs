/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "foldCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowColor", "TYPE": "color", "DEFAULT": [0.2, 0.9, 0.7, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float a = atan(uv.y, uv.x);
  float r = length(uv);
  float seg = 6.2831853 / foldCount;
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;

  float d = 1e5;
  for (float i = 0.0; i < 6.0; i += 1.0) {
    if (i >= complexity) break;
    p = abs(p * 1.3) - vec2(0.25, 0.25) * (1.0 + 0.1 * beat);
    float rot = t * 0.2 + i * 0.5;
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = m * p;
    d = min(d, abs(p.x) + abs(p.y) - 0.08);
  }

  float bloom = (0.02 / (abs(d) + 0.015)) * lineGlow * (0.8 + 0.4 * beat);
  vec3 c = glowColor.rgb;
  if (hueShift > 0.01) {
    c = mix(c, vec3(0.9, 0.3, 1.0), hueShift);
  }

  vec3 col = c * bloom;
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
