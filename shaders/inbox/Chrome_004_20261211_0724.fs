/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury with analytical normals and thin-film iridescence",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "liquidDensity", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "chromeReflectivity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "iridSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "envColorA", "TYPE": "color", "DEFAULT": [0.2, 0.4, 0.9, 1.0] },
    { "NAME": "envColorB", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mercuryHeight(vec2 p, float t) {
  vec2 tC = vec2(cos(t), sin(t));
  float h = sin(p.x * 2.0 + tC.x) * cos(p.y * 2.0 + tC.y);
  h += sin(p.x * 3.5 - tC.y * 1.3 + h) * 0.5;
  h += cos(p.y * 4.0 + tC.x * 1.5 - h) * 0.25;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.35 * audioBass);
  
  vec2 p = uv * liquidDensity;
  float eps = 0.01;
  float hC = mercuryHeight(p, t);
  float hX = mercuryHeight(p + vec2(eps, 0.0), t);
  float hY = mercuryHeight(p + vec2(0.0, eps), t);
  
  vec3 n = normalize(vec3((hC - hX) / eps, (hC - hY) / eps, 0.35));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, n);
  
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);
  
  vec3 env = mix(envColorA.rgb, envColorB.rgb, ref.y * 0.5 + 0.5);
  env += vec3(pow(max(ref.x * 0.5 + 0.5, 0.0), 4.0)) * 0.5;
  
  vec3 irid = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + (n.z + fresnel) * 4.0 * iridSpread);
  
  vec3 col = mix(env, irid, 0.35) * chromeReflectivity + vec3(1.0) * pow(max(dot(ref, normalize(vec3(0.5, 0.8, 1.0))), 0.0), 32.0);
  col += vec3(0.02, 0.03, 0.05) * (1.0 - fresnel);
  col *= 1.0 + beat * 0.3;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
