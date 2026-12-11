/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specular", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "plasmaIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float gearSDF(vec2 p, float r, float teeth) {
  float a = atan(p.y, p.x);
  float d = length(p);
  float t = sin(a * teeth);
  float tooth = smoothstep(-0.2, 0.2, t) * 0.03;
  return abs(d - r - tooth) - 0.015;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float dist = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Orbiting Light Source
  vec3 lightPos = vec3(tCircle * 0.8, 0.5);
  vec3 norm = normalize(vec3(uv, sqrt(max(0.0, 0.25 - dist * dist))));
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(0.0, dot(norm, lightDir));
  float spec = pow(max(0.0, dot(reflect(-lightDir, norm), vec3(0,0,1))), 16.0) * specular;
  
  // Layered Gears
  vec2 rotUV1 = vec2(cos(t)*uv.x - sin(t)*uv.y, sin(t)*uv.x + cos(t)*uv.y);
  vec2 rotUV2 = vec2(cos(-t*1.5)*uv.x - sin(-t*1.5)*uv.y, sin(-t*1.5)*uv.x + cos(-t*1.5)*uv.y);
  
  float g1 = gearSDF(rotUV1, coreRadius + 0.15, gearCount);
  float g2 = gearSDF(rotUV2, coreRadius + 0.3, gearCount * 1.5);
  
  float gearVal = smoothstep(0.01, 0.0, min(g1, g2));
  
  // Inner Plasma Core
  float core = smoothstep(coreRadius + (audioBass * 0.1), 0.0, dist);
  float pulse = sin(dist * 30.0 - t * 4.0) * 0.5 + 0.5;
  
  vec3 baseColor = hsv2rgb(vec3(hueShift, 0.8, 0.8));
  vec3 accentColor = hsv2rgb(vec3(hueShift + 0.3, 0.9, 1.0));
  
  vec3 metal = (vec3(0.15) + diff * 0.3 + spec) * gearVal;
  vec3 plasma = accentColor * (core * pulse * plasmaIntensity * 2.0);
  vec3 rings = baseColor * smoothstep(0.005, 0.0, abs(dist - coreRadius)) * 1.5;
  
  vec3 finalCol = metal + plasma + rings;
  finalCol += accentColor * spec * gearVal;
  
  gl_FragColor = vec4(finalCol, 1.0);
}
