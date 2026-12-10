/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "reflectionSmooth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

float heightField(vec2 p, vec2 cT) {
  vec2 q = p * warpScale;
  float h = sin(q.x + cT.x * viscosity) * cos(q.y + cT.y * viscosity);
  q += vec2(sin(q.y * 1.5 + cT.x), cos(q.x * 1.5 + cT.y));
  h += 0.5 * sin(q.x * 2.0 - cT.y * 1.3) * cos(q.y * 2.0 + cT.x * 1.3);
  q += vec2(cos(q.y * 2.2 + cT.y), sin(q.x * 2.2 + cT.x));
  h += 0.25 * sin(length(q) * 2.5 - cT.x * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 circleTime = vec2(cos(loopT), sin(loopT));
  float audioReact = (audioBass * 0.4 + audioVolume * 0.2);
  
  float eps = 0.008;
  float hC = heightField(uv, circleTime);
  float hR = heightField(uv + vec2(eps, 0.0), circleTime);
  float hU = heightField(uv + vec2(0.0, eps), circleTime);
  
  vec3 N = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.45));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
  vec3 envLight = 0.5 + 0.5 * sin(R.xy * 3.14159 + vec2(loopT, -loopT));
  float specular = pow(max(dot(R, normalize(vec3(circleTime.x, circleTime.y, 0.8))), 0.0), 28.0);
  
  vec3 chrome = mix(vec3(0.08, 0.09, 0.12), vec3(0.92, 0.95, 1.0), envLight.x * reflectionSmooth);
  vec3 rainbow = pal(dot(N.xy, vec2(0.7, 0.7)) + fresnel * 1.5 + hueShift, 
                     vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  
  vec3 finalColor = chrome + rainbow * iridescence * (fresnel + audioReact);
  finalColor += specular * vec3(1.0, 0.98, 0.95);
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
