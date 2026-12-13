/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "liquidScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
float fbmHeight(vec2 p, vec2 tCirc) {
  float h = 0.0;
  float amp = 0.5;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 q = p + vec2(sin(p.y * 1.5 + tCirc.x * 2.0), cos(p.x * 1.5 + tCirc.y * 2.0)) * 0.4;
    h += amp * sin(q.x * 2.0 + sin(q.y * 2.2 + tCirc.x));
    p = rot * p * 1.8 + tCirc * 0.3;
    amp *= 0.5;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.5 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  vec2 p = uv * (liquidScale + beatPulse * 0.3);
  float eps = 0.015;
  float h0 = fbmHeight(p, tCirc);
  float hx = fbmHeight(p + vec2(eps, 0.0), tCirc);
  float hy = fbmHeight(p + vec2(0.0, eps), tCirc);

  vec3 normal = normalize(vec3((hx - h0) * viscosity / eps, (hy - h0) * viscosity / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 1.2));

  float diff = max(dot(normal, lightDir), 0.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(normal, halfDir), 0.0), 32.0 * specularGloss);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 2.5);

  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (normal.xyy * 0.8 + hueShift + t * 0.1));
  vec3 chrome = vec3(0.12) + diff * vec3(0.5) + spec * vec3(1.4);
  chrome += rainbow * iridescence * (fresnel + 0.35);
  chrome *= tintColor.rgb;

  float threshold = smoothstep(-0.65, 0.45, h0);
  vec3 finalCol = mix(vec3(0.01, 0.015, 0.025), chrome, threshold);

  gl_FragColor = vec4(finalCol, 1.0);
}
