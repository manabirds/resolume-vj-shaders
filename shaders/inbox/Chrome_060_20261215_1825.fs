/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "metalShininess", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "contrastGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float height(vec2 p, float t) {
  float h = sin(p.x * 2.0 + cos(t + p.y * 1.5));
  h += cos(p.y * 2.0 + sin(t + p.x * 1.5));
  h += sin(length(p) * 3.0 - t * 2.0) * 0.5;
  return h * 0.333;
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.3;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  vec2 p = uv * viscosity;
  float eps = 0.03;
  float hC = height(p, cycle);
  float hX = height(p + vec2(eps, 0.0), cycle);
  float hY = height(p + vec2(0.0, eps), cycle);
  
  vec3 norm = normalize(vec3((hX - hC) / eps, (hY - hC) / eps, 0.35));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, norm);
  
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);
  
  vec3 envLight = 0.5 + 0.5 * cos(refl * 4.0 + cycle + vec3(0.0, 2.0, 4.0));
  vec3 rainbow = 0.5 + 0.5 * sin(refl.xyx * 6.0 + hueShift * 6.28 + vec3(0.0, 1.0, 2.0));
  
  vec3 chrome = mix(envLight, rainbow, iridescence * 0.6);
  chrome += pow(max(dot(refl, normalize(vec3(0.5, 0.8, 1.0))), 0.0), metalShininess) * 1.5;
  chrome += fresnel * 0.8;
  
  chrome *= contrastGain * (1.0 + beat * 0.3);
  chrome = chrome / (1.0 + chrome * 0.4);

  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
