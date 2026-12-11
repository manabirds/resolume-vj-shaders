/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.4, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "rimPower", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

float fbmHeight(vec2 p, vec2 tCircle) {
  float h = 0.0;
  float a = 0.55;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 q = p + tCircle * 0.45;
    h += a * sin(q.x + sin(q.y * 1.3));
    p = rot * p * 1.85 + vec2(tCircle.y, -tCircle.x) * 0.3;
    a *= 0.5;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float bassKick = 0.2 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.3;
  vec2 p = uv * (viscosity - bassKick * 0.4);
  
  // Domain warp for fluid mercury ribbons
  vec2 warp = vec2(fbmHeight(p + vec2(1.2, 0.5), tCircle), fbmHeight(p + vec2(3.1, 2.7), tCircle.yx));
  p += warp * 0.8;
  
  // Analytical 2.5D normal
  float eps = 0.015;
  float h = fbmHeight(p, tCircle);
  float hx = fbmHeight(p + vec2(eps, 0.0), tCircle) - h;
  float hy = fbmHeight(p + vec2(0.0, eps), tCircle) - h;
  vec3 n = normalize(vec3(-hx / eps, -hy / eps, 1.0));
  
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 l = normalize(vec3(cos(t * 0.5) * 0.8, sin(t * 0.5) * 0.8, 0.9));
  vec3 r = reflect(-v, n);
  
  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(r, l), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), rimPower);
  
  // Iridescent chromatic reflection
  vec3 rainbow = pal(r.z * 1.5 + r.x * 0.8 + hueShift + TIME * 0.05, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 baseChrome = mix(vec3(0.04, 0.05, 0.07), tintColor.rgb, metallic);
  
  // Mask liquid ribbons from deep black negative space
  float mask = smoothstep(-0.25, 0.45, h + length(warp) * 0.3);
  vec3 col = baseChrome * (diff * 0.6 + 0.2) + rainbow * (fresnel * iridescence) + spec * vec3(1.0);
  col = mix(vec3(0.01, 0.01, 0.02), col, mask);
  
  // Soft highlight compression & glow
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
