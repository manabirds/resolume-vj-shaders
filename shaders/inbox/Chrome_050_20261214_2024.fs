/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Iridescent Liquid Chrome Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "shininess", "TYPE": "float", "DEFAULT": 32.0, "MIN": 12.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float chromeHeight(vec2 p, vec2 cT, float bass) {
  float h = 0.0;
  vec2 q = p * 1.5;
  h += 0.50 * sin(q.x + cT.x + sin(q.y * 1.2 + cT.y));
  q *= 2.1;
  h += 0.25 * cos(q.y - cT.y * 1.3 + sin(q.x * 1.5 - cT.x));
  q *= 1.8;
  h += 0.12 * sin(dot(q, vec2(0.7, 0.7)) + cT.x * 2.0 + bass * 0.4);
  return h;
}

vec3 rainbowSheen(float fresnel, float hue) {
  return 0.5 + 0.5 * cos(6.2831853 * (fresnel * 1.5 + vec3(0.0, 0.33, 0.67) + hue));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  vec2 p = uv * flowScale;
  float eps = 0.015 / viscosity;
  float h0 = chromeHeight(p, cLoop, audioBass);
  float hX = chromeHeight(p + vec2(eps, 0.0), cLoop, audioBass);
  float hY = chromeHeight(p + vec2(0.0, eps), cLoop, audioBass);

  vec3 normal = normalize(vec3(-(hX - h0) / eps, -(hY - h0) / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);

  // Spherical metallic studio reflection
  vec3 envLight = 0.5 + 0.5 * sin(refl * 3.5 + vec3(cLoop.x, cLoop.y, 1.2));
  float spec = pow(max(dot(refl, normalize(vec3(cLoop.x * 0.8, cLoop.y * 0.8, 1.0))), 0.0), shininess);
  float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);

  vec3 sheen = rainbowSheen(fresnel, hueShift) * iridescence;
  vec3 chrome = mix(vec3(0.12, 0.14, 0.18), vec3(0.85, 0.9, 0.98), envLight.r * 0.6 + envLight.g * 0.4);
  chrome += sheen * 0.8 + vec3(spec * (1.2 + 0.5 * audioHigh));
  chrome += vec3(0.05, 0.1, 0.2) * (1.0 - smoothstep(0.0, 0.8, length(uv)));

  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
