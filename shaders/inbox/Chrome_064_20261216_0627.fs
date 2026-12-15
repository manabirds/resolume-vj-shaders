/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Y2K Liquid Chrome Mercury Flow",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.8 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.4 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 paletteRainbow(float t) {
  return vec3(0.5) + vec3(0.5) * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

float fluidHeight(vec2 p, vec2 tCircle, float bass) {
  vec2 q = p * viscosity;
  vec2 w1 = vec2(sin(q.y + tCircle.x), cos(q.x + tCircle.y));
  vec2 w2 = vec2(cos(q.x * 1.3 - tCircle.y), sin(q.y * 1.3 + tCircle.x));
  vec2 warped = q + warpStrength * (w1 + w2 * 0.6);
  float h = sin(warped.x) * cos(warped.y);
  h += 0.5 * sin(warped.x * 2.1 + warped.y * 1.8 + bass);
  h += 0.25 * cos(length(warped) * 1.7 - tCircle.x * 2.0);
  return h * 0.45;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  vec2 tCircle = vec2(cos(loopTheta), sin(loopTheta));
  float bass = audioBass * 0.5 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.25;

  float eps = 0.006;
  float hCenter = fluidHeight(uv, tCircle, bass);
  float hRight = fluidHeight(uv + vec2(eps, 0.0), tCircle, bass);
  float hUp    = fluidHeight(uv + vec2(0.0, eps), tCircle, bass);

  vec3 normal = normalize(vec3(-(hRight - hCenter) / eps, -(hUp - hCenter) / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, normal);

  float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), fresnelPower);
  vec3 envMap = vec3(0.08, 0.1, 0.14) + vec3(0.85, 0.9, 0.95) * pow(max(ref.z * 0.5 + 0.5, 0.0), 4.0);
  envMap += vec3(0.7) * pow(max(dot(ref, normalize(vec3(0.6, 0.7, 0.5))), 0.0), 28.0);

  vec3 rainbow = paletteRainbow(normal.z * 1.4 + length(ref.xy) * 1.2 + hueShift);
  vec3 chrome = mix(envMap * tintColor.rgb, rainbow, iridescence * (fresnel * 0.75 + 0.25));
  chrome += vec3(1.0) * fresnel * glowIntensity * 0.8;
  chrome = clamp(chrome, 0.0, 1.0);

  gl_FragColor = vec4(chrome, 1.0);
}
