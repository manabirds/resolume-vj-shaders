/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "blobScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 45.0, "MIN": 10.0, "MAX": 90.0 },
    { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
float heightField(vec2 p, vec2 tCirc) {
  float h = sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  h += 0.5 * sin(p.x * 4.0 - tCirc.y * 1.5 + p.y * 3.0);
  h += 0.25 * cos(length(p) * 6.0 - tCirc.x * 2.0);
  return h;
}

vec3 iridescenceSheen(float cosTheta, float shift) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 0.66, 0.33) * cosTheta + shift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  vec2 tCirc = vec2(cos(loopTheta), sin(loopTheta));
  
  vec2 p = uv * blobScale;
  float e = 0.015;
  float hc = heightField(p, tCirc);
  float hx = heightField(p + vec2(e, 0.0), tCirc);
  float hy = heightField(p + vec2(0.0, e), tCirc);
  
  vec3 n = normalize(vec3((hx - hc) / e, (hy - hc) / e, 0.65));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 r = reflect(-v, n);
  
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 1.2));
  float diff = max(dot(n, lightDir), 0.0);
  vec3 halfVec = normalize(lightDir + v);
  float spec = pow(max(dot(n, halfVec), 0.0), specularPower) / roughness;
  
  float fresnel = pow(1.0 - max(dot(v, n), 0.0), 3.0);
  vec3 rainbow = iridescenceSheen(r.z, hueShift) * iridescence;
  
  vec3 envLight = mix(vec3(0.05, 0.08, 0.12), vec3(0.85, 0.9, 0.98), clamp(r.y * 0.5 + 0.5, 0.0, 1.0));
  vec3 chrome = (envLight * tintColor.rgb + rainbow) * (diff * 0.5 + 0.5);
  chrome += spec * vec3(1.0, 1.0, 1.0) * 1.2 + fresnel * rainbow * 1.5;
  
  float mask = smoothstep(-0.8, 0.6, hc) * smoothstep(1.3, 0.2, length(uv));
  vec3 finalColor = chrome * mask;
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
