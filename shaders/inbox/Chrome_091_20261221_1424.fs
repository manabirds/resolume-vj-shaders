/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime with iridescent Fresnel sheen.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec2 fbmWarp(vec2 p, float t) {
  vec2 q = vec2(sin(p.x + t * 0.5) + cos(p.y + t * 0.3), cos(p.x - t * 0.4) + sin(p.y + t * 0.6));
  vec2 r = vec2(cos(q.x * 2.0 + t), sin(q.y * 2.0 - t));
  return p + 0.35 * r;
}

float chromeHeight(vec2 p, float t) {
  vec2 wp = fbmWarp(p, t);
  float h = 0.5 + 0.5 * (sin(wp.x * 3.0) * cos(wp.y * 3.0));
  h += 0.25 * sin(length(wp) * 5.0 - t * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;

  float eps = 0.005;
  float h0 = chromeHeight(uv, t);
  float hx = chromeHeight(uv + vec2(eps, 0.0), t);
  float hy = chromeHeight(uv + vec2(0.0, eps), t);

  vec3 n = normalize(vec3(-(hx - h0) / eps, -(hy - h0) / eps, 0.45));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 l = normalize(vec3(cos(t), sin(t), 0.8));
  vec3 r = reflect(-l, n);

  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(r, v), 0.0), 32.0) * specularGlow;
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), 3.0);

  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (n.y * 1.5 + hueShift + vec3(0.0, 0.33, 0.67)));
  vec3 baseChrome = primaryColor.rgb * (diff * 0.4 + 0.25);
  vec3 col = mix(baseChrome, rainbow, fresnel * iridescence) + spec * vec3(1.0, 1.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
