/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryOrder", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 4.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float nS = max(symmetryOrder, 4.0);
  float seg = 6.2831853 / nS;
  a = mod(a + t * 0.2, seg) - 0.5 * seg;
  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 col = vec3(0.0);
  for (float i = 1.0; i <= 5.0; i++) {
    float rad = i * 0.16 * ringScale;
    float circleDist = abs(r - rad);
    float polyDist = abs(dot(p, vec2(cos(i * 0.5), sin(i * 0.5))) - rad * 0.75);
    float d = min(circleDist, polyDist);

    float glow = 0.007 / (max(d, 0.001) + 0.018);
    vec3 cRing = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(i * 1.2 + t + hueShift * 6.283));
    col += cRing * glow * (0.7 + 0.4 * beat);
  }

  float starCenter = 0.015 / (max(abs(p.y) + abs(p.x * 0.5) - 0.05, 0.002) + 0.03);
  col += primaryColor.rgb * starCenter * (0.5 + 0.5 * audioHigh);
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}
