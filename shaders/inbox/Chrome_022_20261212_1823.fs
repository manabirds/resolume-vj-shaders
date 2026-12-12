/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid Chrome Slime",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "chromaIrid", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "shininess", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] }
  ]
}*/
float fluidHeight(vec2 p, vec2 c) {
  float h = sin(p.x * 2.0 + c.x * 2.0) * cos(p.y * 2.0 + c.y * 2.0);
  vec2 w = vec2(sin(p.y * 3.0 + c.y), cos(p.x * 3.0 + c.x));
  h += sin((p.x + w.x) * 3.0) * cos((p.y + w.y) * 3.0) * 0.5;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * fluidScale;
  float eps = 0.02;
  float h0 = fluidHeight(p, tCircle);
  float hx = fluidHeight(p + vec2(eps, 0.0), tCircle);
  float hy = fluidHeight(p + vec2(0.0, eps), tCircle);

  vec3 n = normalize(vec3((hx - h0) / eps, (hy - h0) / eps, 0.6));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refVec = reflect(-viewDir, n);

  vec3 lightDir = normalize(vec3(tCircle.x * 0.8, tCircle.y * 0.8, 0.9));
  vec3 hVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(n, hVec), 0.0), shininess) * specularGain;
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);

  vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (refVec.xyy * chromaIrid + vec3(0.0, 0.33, 0.67) + hueShift));
  vec3 chrome = mix(vec3(0.1, 0.12, 0.15), vec3(0.95, 0.97, 1.0), spec);
  chrome += irid * fresnel * 1.5;
  chrome = mix(chrome, chrome * tintColor.rgb, 0.3);

  float mask = smoothstep(-0.8, 0.3, h0 + pulse * 0.2);
  vec3 finalCol = mix(vec3(0.01, 0.01, 0.02), chrome, mask);

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
