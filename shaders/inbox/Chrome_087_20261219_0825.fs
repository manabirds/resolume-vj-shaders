/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularPow", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbmHeight(vec2 p, vec2 tCirc) {
  float h = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 warp = vec2(sin(p.y * 2.0 + tCirc.x), cos(p.x * 2.0 + tCirc.y));
    h += a * sin(p.x + warp.x + sin(p.y + warp.y));
    p = rot * p * 1.8;
    a *= 0.5;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCirc = vec2(cos(loopAngle), sin(loopAngle)) * viscosity;

  vec2 p = uv * scale;
  float eps = 0.015;
  float h0 = fbmHeight(p, tCirc);
  float hx = fbmHeight(p + vec2(eps, 0.0), tCirc);
  float hy = fbmHeight(p + vec2(0.0, eps), tCirc);
  vec3 norm = normalize(vec3((h0 - hx) / eps, (h0 - hy) / eps, 1.0));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(cos(loopAngle * 2.0), sin(loopAngle * 2.0), 0.8));
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfV), 0.0), specularPow + beat * 20.0);
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 2.5);

  vec3 refl = reflect(-viewDir, norm);
  vec3 iri = 0.5 + 0.5 * cos(6.2831853 * (iridescence * refl.z + vec3(0.0, 0.33, 0.67) + hueShift));
  vec3 metal = mix(vec3(0.1, 0.12, 0.15), tintColor.rgb, 0.5);
  vec3 col = metal * (diff * 0.4 + 0.2) + iri * (fresnel * 0.8 + 0.15) + vec3(spec * 1.2);
  col *= smoothstep(-1.2, 0.8, h0);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
