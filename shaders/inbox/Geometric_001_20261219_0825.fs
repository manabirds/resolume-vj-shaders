/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.7, 0.2, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.25);

  float r = length(uv);
  float a = atan(uv.y, uv.x) + loopAngle * 0.2;
  float seg = 6.2831853 / symmetryFold;
  a = abs(mod(a, seg) - 0.5 * seg);
  vec2 p = vec2(cos(a), sin(a)) * r;

  float pattern = 0.0;
  int iters = int(complexity);
  for (int i = 0; i < 5; i++) {
    if (i >= iters) break;
    float fi = float(i + 1);
    p = abs(p * 1.35) - vec2(0.25 / fi, 0.15 / fi);
    float d = abs(length(p) - 0.3 / fi) - 0.005;
    pattern += (0.006 / (max(d, 0.001) + 0.006));
  }

  float centralCore = (0.012 / (max(r - 0.05, 0.002) + 0.012)) * (1.0 + beat * 0.6);
  vec3 col = ringColor.rgb * pattern * 0.3 * glowIntensity + coreColor.rgb * centralCore;

  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + length(col));
  }

  col *= smoothstep(1.3, 0.2, r);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
