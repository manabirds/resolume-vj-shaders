/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReact", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heightMap(vec2 p, float t, vec2 tCircle) {
  p *= 1.2;
  for(int i = 0; i < 3; i++) {
    p += vec2(sin(p.y * 1.5 + tCircle.x), cos(p.x * 1.5 + tCircle.y));
  }
  return 0.5 + 0.5 * sin(p.x * 2.0 + sin(p.y * 2.0 + t));
}

vec3 rainbow(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 0.66, 0.33) + t));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioReact * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  vec2 p = uv * fluidScale;
  float eps = 0.03 / viscosity;
  float h  = heightMap(p, tLoop, tCircle);
  float hx = heightMap(p + vec2(eps, 0.0), tLoop, tCircle);
  float hy = heightMap(p + vec2(0.0, eps), tLoop, tCircle);

  // Analytical surface normal
  vec3 nml = normalize(vec3(-(hx - h) / eps, -(hy - h) / eps, 0.65));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(tCircle.x * 1.2, tCircle.y * 1.2, 0.9));
  
  // Spherical environment chrome reflections
  vec3 ref = reflect(-viewDir, nml);
  float fresnel = pow(1.0 - max(dot(viewDir, nml), 0.0), 3.0);
  float spec = pow(max(dot(ref, lightDir), 0.0), 40.0) * (1.0 + beat * 0.5);

  // Thin-film iridescence reflection
  vec3 chrome = vec3(0.1, 0.12, 0.15) + vec3(0.85, 0.88, 0.92) * max(ref.y * 0.5 + 0.5, 0.0);
  vec3 irisCol = rainbow(dot(ref, vec3(0.5, 0.5, 0.7)) + hueShift);
  
  vec3 col = mix(chrome, irisCol, fresnel * iridescence);
  col += spec * specularGlow * vec3(1.0, 0.98, 0.95);
  col *= smoothstep(1.35, 0.2, length(uv)); // Dark outer rim

  gl_FragColor = vec4(col, 1.0);
}
