/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "rimPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.9, 0.95, 1.0, 1.0] }
  ]
}*/
vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

float fluidHeight(vec2 p, float t) {
  vec2 tCirc = vec2(cos(t), sin(t));
  float h = sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  vec2 warp = vec2(sin(p.y * 3.0 + tCirc.y), cos(p.x * 3.0 + tCirc.x));
  h += 0.5 * sin((p.x + warp.x) * 4.0 - tCirc.x * 0.7);
  h += 0.25 * cos((p.y + warp.y) * 6.0 + tCirc.y * 0.5);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass;

  vec2 p = uv * flowScale;
  float eps = 0.03;
  float hC = fluidHeight(p, loopAng);
  float hX = fluidHeight(p + vec2(eps, 0.0), loopAng);
  float hY = fluidHeight(p + vec2(0.0, eps), loopAng);

  // Analytical 2.5D Surface Normal
  vec3 norm = normalize(vec3((hC - hX) / eps * viscosity, (hC - hY) / eps * viscosity, 0.6));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, norm);

  // Spherical Chrome Map Reflection
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0) * rimPower;
  vec3 env = vec3(0.3) + 0.7 * pow(max(0.0, ref.y * 0.5 + 0.5), 4.0);
  
  // Thin-film Iridescent Rainbow Sheen
  vec3 iridCol = pal(dot(norm.xy, vec2(0.7, 0.7)) + fresnel + hueShift);
  vec3 col = mix(env * tintColor.rgb, iridCol, iridescence * (0.6 + fresnel * 0.4));
  col += vec3(pow(max(0.0, dot(norm, normalize(vec3(0.5, 0.8, 0.9)))), 32.0));
  col *= (0.9 + beat * 0.2);

  gl_FragColor = vec4(col, 1.0);
}
