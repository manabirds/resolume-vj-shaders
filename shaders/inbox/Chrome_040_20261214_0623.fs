/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome and Mercury Slime",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 50.0, "MIN": 16.0, "MAX": 90.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "envRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/
float fluidHeight(vec2 p, float t) {
  vec2 w1 = vec2(sin(p.y * 1.5 + t), cos(p.x * 1.5 - t));
  vec2 w2 = vec2(sin(dot(p + w1, vec2(1.7, 1.1)) - t * 1.2), cos(dot(p - w1, vec2(1.3, 1.9)) + t * 0.8));
  float h = sin(p.x * 2.0 + w2.x * 2.5) * cos(p.y * 2.0 + w2.y * 2.5);
  h += sin(length(p + w2 * 0.5) * 4.0 - t * 2.0) * 0.4;
  return h * 0.5 + 0.5;
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * viscosity;
  vec2 e = vec2(0.01, 0.0);
  float h = fluidHeight(p, t);
  vec3 norm = normalize(vec3(
    fluidHeight(p + e.xy, t) - fluidHeight(p - e.xy, t),
    fluidHeight(p + e.yx, t) - fluidHeight(p - e.yx, t),
    0.03
  ));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, norm);
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), fresnelPower);

  vec3 lPos = vec3(cos(t * 1.5) * 1.5, sin(t * 1.5) * 1.5, 1.0);
  vec3 lDir = normalize(lPos - vec3(uv, 0.0));
  vec3 halfVec = normalize(lDir + viewDir);
  float spec = pow(max(dot(norm, halfVec), 0.0), specularGloss) * (1.2 + beat * 0.8);

  vec3 env = 0.5 + 0.5 * cos(refl.xyx * 3.14159265 * envRoughness + vec3(0.0, 2.0, 4.0));
  vec3 rainbow = 0.5 + 0.5 * cos((fresnel * 3.0 + t * 0.5) * 6.2831853 + vec3(0.0, 0.33, 0.67) * 6.2831853);

  vec3 chrome = mix(vec3(0.2, 0.22, 0.26), env, 0.7) + vec3(spec);
  chrome += rainbow * fresnel * iridescence;

  float mask = smoothstep(0.2, 0.8, h);
  vec3 col = mix(vec3(0.02, 0.02, 0.03), chrome, mask);

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
