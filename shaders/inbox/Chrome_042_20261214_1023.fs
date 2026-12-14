/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome & Mercury Flow",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] }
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

float chromeHeight(vec2 p, float loopRad) {
  vec2 tCircle = vec2(cos(loopRad), sin(loopRad)) * 0.8;
  vec2 q = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    q += vec2(
      sin(q.y * 1.5 + tCircle.x * fi + p.x * 0.5),
      cos(q.x * 1.5 + tCircle.y * fi + p.y * 0.5)
    ) * (0.4 / fi);
  }
  return sin(q.x * 2.0 + tCircle.x) * cos(q.y * 2.0 + tCircle.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * flowScale;
  float eps = 0.015;
  float h = chromeHeight(p, loopRad);
  float hx = chromeHeight(p + vec2(eps, 0.0), loopRad) - chromeHeight(p - vec2(eps, 0.0), loopRad);
  float hy = chromeHeight(p + vec2(0.0, eps), loopRad) - chromeHeight(p - vec2(0.0, eps), loopRad);

  vec3 normal = normalize(vec3(-hx / (2.0 * eps), -hy / (2.0 * eps), 1.0));
  vec3 lightDir = normalize(vec3(cos(loopRad), sin(loopRad), 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);

  // Specular high gloss
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);

  // Thin film rainbow iridescence
  vec3 rainbow = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + refl.y * 5.0 + loopRad + refl.x * 3.0);
  vec3 chromeCol = mix(tintColor.rgb, rainbow, iridescence * (0.4 + fresnel * 0.6));
  chromeCol += vec3(1.0) * spec * (1.2 + beatPulse * 0.5);

  float liquidEdge = smoothstep(-0.4, 0.2, h);
  vec3 finalCol = chromeCol * liquidEdge * glowIntensity;

  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.4);
  gl_FragColor = vec4(finalCol, 1.0);
}
