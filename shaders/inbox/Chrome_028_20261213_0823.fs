/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

float heightMap(vec2 p, float t) {
  vec2 q = p * flowScale;
  vec2 w = vec2(sin(q.y + t) + cos(q.x * 0.7 - t), cos(q.x + t) - sin(q.y * 0.7 + t));
  q += w * viscosity;
  float h = sin(q.x) * cos(q.y) + sin(q.x * 1.8 + t) * 0.35 + cos(q.y * 2.1 - t) * 0.25;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float eps = 0.01;
  float h0 = heightMap(uv, t);
  float hx = heightMap(uv + vec2(eps, 0.0), t);
  float hy = heightMap(uv + vec2(0.0, eps), t);
  vec3 n = normalize(vec3(-(hx - h0) / eps, -(hy - h0) / eps, 0.4));

  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-view, n);
  float fresnel = pow(1.0 - max(dot(n, view), 0.0), 3.0);

  vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.8));
  float spec = pow(max(dot(ref, lightDir), 0.0), 32.0) * 1.5;

  vec3 rainbow = palette(ref.x * 0.5 + ref.y * 0.5 + t * 0.2 + hueShift);
  vec3 chrome = mix(vec3(0.05, 0.06, 0.08), vec3(0.85, 0.88, 0.95), fresnel);
  chrome += rainbow * iridescence * (0.6 + 0.4 * fresnel);
  chrome += vec3(spec * (1.0 + beat * 0.8));
  chrome *= tintColor.rgb;

  chrome = chrome / (1.0 + chrome * 0.3);
  gl_FragColor = vec4(chrome, 1.0);
}
