/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidDistort", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
float fbm(vec2 p, vec2 loopCirc) {
  float f = 0.0;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  f += 0.5000 * sin(dot(p, vec2(1.2, 1.7)) + loopCirc.x);
  p = rot * p * 2.02;
  f += 0.2500 * sin(dot(p, vec2(2.1, 1.3)) + loopCirc.y);
  p = rot * p * 2.03;
  f += 0.1250 * sin(dot(p, vec2(1.8, 2.4)) - loopCirc.x);
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  vec2 loopCirc = vec2(cos(t), sin(t)) * 1.5;

  vec2 p = uv * viscosity;
  vec2 warp = vec2(fbm(p + vec2(0.0, 1.0), loopCirc), fbm(p + vec2(2.3, 1.7), loopCirc)) * fluidDistort;
  float height = fbm(p + warp, loopCirc);

  // Analytical 2.5D surface normal
  vec2 eps = vec2(0.008, 0.0);
  float hx = fbm(p + warp + eps.xy, loopCirc) - fbm(p + warp - eps.xy, loopCirc);
  float hy = fbm(p + warp + eps.yx, loopCirc) - fbm(p + warp - eps.yx, loopCirc);
  vec3 n = normalize(vec3(hx, hy, 0.04));

  // Spherical environment reflection
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 r = reflect(-v, n);

  // Thin-film iridescent rainbow
  vec3 rainbow = 0.5 + 0.5 * cos(r.xyx * 3.5 + vec3(0.0, 2.0, 4.0) + t);
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), 3.0);

  // Pure liquid silver base with iridescent sheen
  vec3 chrome = vec3(0.85) * (max(r.y, 0.0) * 0.7 + 0.3) + pow(max(r.z, 0.0), 24.0) * 1.3;
  chrome = mix(chrome, chrome * rainbow, iridescence);
  chrome = mix(chrome, tintColor.rgb * chrome, 0.3) + rainbow * fresnel * 0.8;

  gl_FragColor = vec4(chrome, 1.0);
}
