/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }
  ]
}*/
float getHeight(vec2 p, vec2 c) {
  float h = sin(p.x * 2.0 + c.x * 2.0) * cos(p.y * 2.0 + c.y * 2.0);
  vec2 warp = vec2(sin(p.y * 1.5 + c.y), cos(p.x * 1.5 + c.x));
  p += warp * 0.8;
  h += 0.5 * sin(p.x * 3.5 - c.y * 2.0) * cos(p.y * 3.5 + c.x * 2.0);
  h += 0.25 * sin(p.x * 7.0 + p.y * 5.0 + c.x * 3.0);
  return h;
}

void main() {
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  vec2 c = vec2(cos(loopAngle), sin(loopAngle)) * viscosity;
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv * scale;
  
  float eps = 0.008;
  float hCenter = getHeight(p, c);
  float hR = getHeight(p + vec2(eps, 0.0), c);
  float hU = getHeight(p + vec2(0.0, eps), c);
  vec3 normal = normalize(vec3((hCenter - hR) / eps, (hCenter - hU) / eps, 1.2));
  
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-view, normal);
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  vec3 lightDir = normalize(vec3(cos(loopAngle * 2.0), sin(loopAngle * 2.0), 0.9 + beat * 0.4));
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(ref, lightDir), 0.0), mix(40.0, 10.0, roughness)) * specularBoost;
  
  float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);
  
  vec3 iri = 0.5 + 0.5 * cos(6.2831853 * (normal.z * 1.5 + vec3(0.0, 0.33, 0.67) + hueShift + normal.y * 0.5));
  vec3 baseChrome = mix(vec3(0.12, 0.14, 0.18), vec3(0.9, 0.93, 0.97), normal.z * 0.5 + 0.5);
  
  vec3 col = mix(baseChrome, iri, iridescence * fresnel);
  col = col * (diff * 0.4 + 0.6) + vec3(spec);
  col += fresnel * 0.45 * vec3(0.8, 0.9, 1.0);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
