/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "rainbowSheen", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "reflectionGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
float chromeHeight(vec2 p, vec2 tCirc) {
  float h = sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  h += 0.5 * sin(p.x * 4.0 - tCirc.y + h) * cos(p.y * 4.0 + tCirc.x);
  h += 0.25 * sin(length(p) * 6.0 - tCirc.x * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.3;

  vec2 p = uv * viscosity;
  float h = chromeHeight(p, tCirc);

  // Analytical surface normal
  float eps = 0.01;
  float hx = chromeHeight(p + vec2(eps, 0.0), tCirc);
  float hy = chromeHeight(p + vec2(0.0, eps), tCirc);
  vec3 n = normalize(vec3((h - hx) / eps, (h - hy) / eps, 0.35));

  // Spherical environment reflection
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-v, n);
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), fresnelPower);

  // Y2K studio lighting map simulation
  float envLight = smoothstep(-0.2, 0.8, sin(ref.x * 5.0 + ref.y * 3.0 + tCirc.x * 2.0));
  vec3 chrome = mix(vec3(0.08, 0.09, 0.12), vec3(0.92, 0.94, 0.98), envLight);

  // Thin-film rainbow iridescence
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (n.z * 1.5 + vec3(0.0, 0.33, 0.67)));
  chrome = mix(chrome, chrome * rainbow * 1.5, rainbowSheen * 0.5);

  // Specular neon edge highlights
  vec3 col = chrome + iridColor.rgb * fresnel * reflectionGlow * (1.0 + beat);
  col = col / (1.0 + col * 0.5);

  gl_FragColor = vec4(col, 1.0);
}
