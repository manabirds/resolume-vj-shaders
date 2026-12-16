/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeFresnel", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "detailScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbmHeight(vec2 p, vec2 tCirc) {
  float h = 0.0;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  vec2 shift = tCirc * 0.45;
  for(int i = 0; i < 4; i++) {
    h += sin(p.x * 1.5 + shift.x) * cos(p.y * 1.5 + shift.y) / float(i + 1);
    p = rot * p * 1.7 + shift * 0.7;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float bassKick = (audioBass > 0.001) ? audioBass * 0.35 : (0.2 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
  vec2 p = uv * (3.0 * detailScale) + tCirc * 0.2;
  p += vec2(sin(p.y * 2.0 * viscosity + tCirc.x), cos(p.x * 2.0 * viscosity + tCirc.y)) * 0.45;

  float eps = 0.015;
  float hCenter = fbmHeight(p, tCirc);
  float hX = fbmHeight(p + vec2(eps, 0.0), tCirc);
  float hY = fbmHeight(p + vec2(0.0, eps), tCirc);
  
  vec3 normal = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, 0.65 - bassKick * 0.25));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(tCirc.x * 1.2, tCirc.y * 1.2, 0.9));
  vec3 refl = reflect(-viewDir, normal);
  
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(refl, lightDir), 0.0), 28.0) * specularGlow;
  float fres = pow(1.0 - max(dot(normal, viewDir), 0.0), 2.2) * edgeFresnel;
  
  float mask = smoothstep(-0.6, 0.2, hCenter);
  vec3 rainbow = hsv2rgb(vec3(fract(refl.x * 0.5 + refl.y * 0.5 + hCenter * 0.3 + hueShift), 0.75 * iridescence, 1.0));
  vec3 chrome = mix(vec3(0.12, 0.13, 0.16), vec3(0.9, 0.94, 1.0), diff * 0.7 + spec * 0.9);
  chrome += rainbow * (fres * 1.3 + spec * 0.6);
  chrome += vec3(1.0) * pow(spec, 2.0) * 0.8;

  vec3 col = chrome * mask;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
