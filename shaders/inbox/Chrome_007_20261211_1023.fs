/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "liquidScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ambientTint", "TYPE": "color", "DEFAULT": [0.05, 0.1, 0.18, 1.0] }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

float heightField(vec2 p, vec2 tC) {
  float h = sin(p.x * 1.8 + tC.x) * cos(p.y * 1.6 + tC.y);
  vec2 warp = vec2(sin(p.y * 2.1 + tC.y * 1.4), cos(p.x * 2.3 + tC.x * 1.4));
  p += warp * 0.45;
  h += 0.5 * sin(p.x * 3.4 - tC.y * 2.0) * cos(p.y * 3.1 + tC.x * 2.0);
  h += 0.25 * sin(p.x * 6.5 + p.y * 6.2 + tC.x);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  vec2 tC = vec2(cos(tLoop), sin(tLoop)) * viscosity;

  vec2 p = uv * liquidScale;
  float beatDrop = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  p += normalize(uv + 0.0001) * beatDrop * 0.15;

  float eps = 0.005;
  float hc = heightField(p, tC);
  float hx = heightField(p + vec2(eps, 0.0), tC);
  float hy = heightField(p + vec2(0.0, eps), tC);

  vec3 normal = normalize(vec3((hx - hc) / eps, (hy - hc) / eps, 1.2));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-view, normal);

  float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);
  float spec1 = pow(max(dot(refl, normalize(vec3(0.6, 0.8, 1.0))), 0.0), 32.0);
  float spec2 = pow(max(dot(refl, normalize(vec3(-0.7, -0.5, 0.8))), 0.0), 64.0);

  vec3 rainbow = palette(refl.y * 0.5 + refl.x * 0.5 + hueShift + tLoop * 0.15);
  vec3 chrome = mix(vec3(0.7, 0.75, 0.82), rainbow, iridescence * 0.85);

  vec3 col = ambientTint.rgb * (1.0 - fresnel);
  col += chrome * (fresnel * 1.4 + 0.15);
  col += spec1 * vec3(1.0, 1.0, 1.0) * 1.5 * glowIntensity;
  col += spec2 * vec3(0.8, 0.95, 1.0) * 1.8 * glowIntensity;

  float edgeShadow = smoothstep(1.2, 0.2, length(uv));
  col *= edgeShadow;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
