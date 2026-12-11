/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "rainbowSheen", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float heightField(vec2 p, float t) {
  vec2 tC = vec2(cos(t), sin(t));
  vec2 q = p + vec2(sin(p.y * 1.5 + tC.x), cos(p.x * 1.5 + tC.y)) * viscosity;
  float h = sin(q.x * fluidScale + t) * cos(q.y * fluidScale - t);
  h += 0.5 * sin((q.x + q.y) * fluidScale * 1.8 + t * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;

  float eps = 0.015;
  float hC = heightField(uv, t);
  float hR = heightField(uv + vec2(eps, 0.0), t);
  float hU = heightField(uv + vec2(0.0, eps), t);

  vec3 N = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.35));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);

  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
  vec3 envMap = sin(R * 4.0 + t + hueShift * 6.28) * 0.5 + 0.5;
  vec3 rainbow = sin(vec3(0.0, 2.0, 4.0) + (dot(N, V) * 8.0 + t)) * 0.5 + 0.5;

  vec3 chrome = mix(envMap, rainbow, rainbowSheen * 0.6);
  chrome += vec3(pow(max(R.y, 0.0), 12.0) * 1.2);
  chrome *= smoothstep(-0.8, 0.4, hC);
  chrome += rainbow * fresnel * glowIntensity;

  chrome = chrome / (1.0 + chrome * 0.4);
  gl_FragColor = vec4(chrome, 1.0);
}
