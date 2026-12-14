/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float fluidHeight(vec2 p, vec2 tCirc) {
  float h = sin(p.x + tCirc.x) * cos(p.y + tCirc.y);
  h += 0.5 * sin(p.x * 2.1 - tCirc.y * 1.5 + p.y * 1.7);
  h += 0.25 * cos(length(p) * 3.0 + tCirc.x * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  vec2 p = uv * fluidScale;
  float eps = 0.015;
  float h = fluidHeight(p, tCirc);
  float hx = fluidHeight(p + vec2(eps, 0.0), tCirc);
  float hy = fluidHeight(p + vec2(0.0, eps), tCirc);
  
  vec3 norm = normalize(vec3((h - hx) / eps, (h - hy) / eps, 1.0));
  vec3 eye = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-eye, norm);
  
  float fresnel = pow(1.0 - max(dot(norm, eye), 0.0), 3.0);
  vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 0.7));
  float spec = pow(max(dot(ref, lightDir), 0.0), 1.0 / metallicRoughness);
  spec += pow(max(dot(ref, lightDir), 0.0), 8.0) * 0.4;
  spec *= (1.0 + 0.8 * audioBass);

  vec3 rainbow = 0.5 + 0.5 * cos(ref.y * 4.0 + vec3(0.0, 2.0, 4.0) + hueShift * 6.2831853);
  vec3 chrome = vec3(0.75, 0.8, 0.88) * (0.3 + 0.7 * fresnel);
  chrome += mix(chrome, rainbow, iridescence * fresnel);
  chrome += vec3(1.0) * spec;

  vec3 col = chrome * glowIntensity;
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
